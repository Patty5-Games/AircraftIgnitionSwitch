# Aircraft Ignition Switch

![Aircraft Ignition Switch — cockpit concept art](Artwork/Poster.png)

**Press End. End the flight.** A simple manual ignition toggle for Nuclear Option by Patty5 Games.

## Features

- Press **End** to shut down your aircraft after landing when stopped or moving very slowly.
- Press **End** again to request an engine restart, including when airborne.
- Change the keyboard shortcut in the BepInEx configuration.
- No throttle-axis detection, timers, automatic shutdowns, or HOTAS required.
- The shortcut uses the game's existing engine-toggle action. Native controls remain available.

## Install

Tested on Nuclear Option **0.35** with BepInEx **5.4.23.4**. Install the compatible BepInEx loader first if you do not already have it.

**NOMNOM:** Once the listing is approved, search for Aircraft Ignition Switch in your Nuclear Option mod manager.

**Manual:** Download the latest release's `AircraftIgnitionHold.dll` and place it at:

```text
Nuclear Option/BepInEx/plugins/AircraftIgnitionHold/AircraftIgnitionHold.dll
```

Alternatively, extract the install ZIP into the Nuclear Option game folder, merging its BepInEx folder. Keep your existing mods intact. Remove older duplicate copies of AircraftIgnitionHold.dll; do not remove unrelated mods. No source build is required.

## Change your keybind

Launch the game once to generate the config, then exit. In `BepInEx/config/patty5.aircraft.ignition.cfg`, edit:

```ini
[Controls]
ToggleKey = End
```

Use a valid BepInEx keyboard shortcut (for example, Home). Restart the game to apply changes.

## Shutdown protection

The mod's added keyboard shortcut only allows shutdown when the game reports the aircraft landed, the landing gear is locked extended, and its speed is at most 2.5 m/s. Restarts are not restricted by this landing check. These checks use the game's native landed detection, which may also recognize very low, slow hovering with extended gear. They do not override a separately bound native engine control.

The v0.2.1 release was verified in local gameplay with repeated shutdown/restart requests and ten standalone policy tests. Not every aircraft or multiplayer scenario has been independently tested. On future game versions, changes to the native control method may require an update; failed patching leaves native controls intact.

## Build from source (optional, developers only)

Requires a local game installation with BepInEx and a Unity Editor installation with its bundled .NET SDK/Roslyn compiler. No game assemblies are distributed here.

```powershell
cd Source
.\build.ps1 -GamePath "C:\Path\To\Nuclear Option"
```

Supply `-UnityPath` pointing to the Unity Editor's Data directory if automatic detection fails. The script writes AircraftIgnitionHold.dll in Source.

## Credits

Patty5 Games. Developed with substantial AI assistance. Cover art is original AI-generated cockpit concept art inspired by the KR-67 Ifrit, not a game screenshot. Unofficial fan mod; not affiliated with the game's developers.

Source code: MIT license.
