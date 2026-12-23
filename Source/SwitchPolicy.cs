namespace Patty5.AircraftIgnition
{
    internal static class SwitchPolicy
    {
        public const float MaxGroundSpeed = 2.5f;
        public static bool CanToggle(bool ignitionOn, bool nativeLanded, bool gearExtended, float speedSquared)
        {
            if (!ignitionOn) return true;
            return nativeLanded && gearExtended && speedSquared >= 0f &&
                speedSquared <= MaxGroundSpeed * MaxGroundSpeed;
        }
    }
}
