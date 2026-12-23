using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using Rewired;
using UnityEngine;

namespace Patty5.AircraftIgnition
{
    [BepInPlugin("patty5.aircraft.ignition", "Aircraft Ignition Switch", "0.2.1")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Id = "patty5.aircraft.ignition";
        private static Plugin instance;
        private ConfigEntry<KeyboardShortcut> toggleKey;
        private Harmony harmony;
        private Aircraft pendingAircraft;
        private bool pendingIgnition;
        private float pendingUntil;
        private int lastHandledFrame = -1;

        private void Awake()
        {
            instance = this;
            toggleKey = Config.Bind("Controls", "ToggleKey", new KeyboardShortcut(KeyCode.End),
                "Keyboard shortcut to toggle aircraft ignition. Shutdown only when the game reports landed with gear extended. Restart is allowed when piloting. Default: End.");
            try
            {
                harmony = new Harmony(Id);
                var controls = AccessTools.Method(typeof(PilotPlayerState), "PlayerControls");
                if (controls == null) throw new MissingMethodException("PilotPlayerState.PlayerControls");
                harmony.Patch(controls, transpiler: new HarmonyMethod(typeof(Plugin), nameof(InjectKey)));
                Logger.LogInfo("Aircraft Ignition Switch ready. Custom key: " + toggleKey.Value);
            }
            catch (Exception ex)
            {
                if (harmony != null) harmony.UnpatchSelf();
                Logger.LogError("Custom ignition key unavailable; native controls unchanged: " + ex);
            }
        }

        private void OnDestroy()
        {
            if (harmony != null) harmony.UnpatchSelf();
            if (instance == this) instance = null;
        }

        // Only augment the existing Toggle Engine action in the native player's
        // control handler. Let the original game send the command and manage
        // first-throttle-use / cockpit boot events.
        private static IEnumerable<CodeInstruction> InjectKey(IEnumerable<CodeInstruction> code)
        {
            var instructions = new List<CodeInstruction>(code);
            var replacement = AccessTools.Method(typeof(Plugin), nameof(HandleEngineButton));
            int matches = 0;
            for (int i = 1; i < instructions.Count; i++)
            {
                var m = instructions[i].operand as MethodInfo;
                if (instructions[i - 1].opcode == OpCodes.Ldstr &&
                    (string)instructions[i - 1].operand == "Toggle Engine" &&
                    m != null && m.DeclaringType == typeof(Player) &&
                    m.Name == "GetButtonDown" && m.GetParameters().Length == 1 &&
                    m.GetParameters()[0].ParameterType == typeof(string))
                {
                    // Preserve the original instruction object (labels and exception blocks).
                    instructions[i].opcode = OpCodes.Call;
                    instructions[i].operand = replacement;
                    matches++;
                }
            }
            if (matches != 1)
                throw new InvalidOperationException("Expected exactly one native Toggle Engine input; found " + matches);
            return instructions;
        }

        private static bool HandleEngineButton(Player player, string nativeAction)
        {
            bool nativePressed = player.GetButtonDown(nativeAction);
            var p = instance;
            if (p == null) return nativePressed;
            try
            {
                // Existing game's separate Toggle Engine binding remains available.
                // If the custom key itself is pressed, its parked-only guard wins.
                if (!p.toggleKey.Value.IsDown()) return nativePressed;
                if (p.lastHandledFrame == Time.frameCount) return false;
                p.lastHandledFrame = Time.frameCount;
                return p.AllowCustomPress();
            }
            catch (Exception ex)
            {
                p.Logger.LogError("Custom ignition key failed safely: " + ex);
                return false;
            }
        }

        private bool AllowCustomPress()
        {
            Aircraft a;
            PilotDismounted dismounted;
            if (!Application.isFocused || Time.timeScale <= 0f ||
                !GameManager.flightControlsEnabled ||
                !GameManager.GetLocalAircraft(out a) || !a || a.disabled ||
                GameManager.GetLocalPilotDismounted(out dismounted))
            {
                Logger.LogInfo("Custom ignition press ignored: flight controls unavailable.");
                return false;
            }

            if (pendingAircraft == a && a.Ignition != pendingIgnition &&
                Time.unscaledTime < pendingUntil)
            {
                Logger.LogInfo("Custom ignition press ignored: previous toggle awaiting confirmation.");
                return false;
            }

            // Player landing gear components are not always available under
            // the Aircraft root. Use the vanilla startup/landing check, plus
            // the gear and speed guard.
            bool landed = a.IsLanded();
            bool gearExtended = a.gearState == LandingGear.GearState.LockedExtended;
            float speedSquared = a.rb ? a.rb.linearVelocity.sqrMagnitude : float.PositiveInfinity;
            if (!SwitchPolicy.CanToggle(a.Ignition, landed, gearExtended, speedSquared))
            {
                Logger.LogInfo("Shutdown blocked: aircraft must be landed and stopped. " +
                    "NativeLanded=" + landed + ", radar altitude=" + a.radarAlt.ToString("F2") +
                    " m; ground speed=" + Mathf.Sqrt(speedSquared).ToString("F2") +
                    " m/s; gear=" + a.gearState);
                return false;
            }

            pendingAircraft = a;
            pendingIgnition = !a.Ignition;
            pendingUntil = Time.unscaledTime + 5f;
            Logger.LogInfo(pendingIgnition ? "Engine restart requested." : "Engine shutdown requested.");
            return true;
        }
    }
}

