// Utilities. The junk drawer of every codebase, now in miniature.
using static Straymode.MainCode;

namespace Straymode
{
    // A class act.
    public class SMUtils
    {
        public static void GiveArm1() => GiveWeapon("ArmPierce");
        // Turns on the gun setter. The gun setter sets guns.
        public static void EnableGunSetter()
        {
            if (GunSetter.Instance != null && !GunSetter.Instance.enabled) GunSetter.Instance.enabled = true;
        }
    }
}
