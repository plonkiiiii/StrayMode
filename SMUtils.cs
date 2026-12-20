using static Straymode.MainCode;

namespace Straymode
{
    public class SMUtils
    {
        public static void GiveArm1() => GiveWeapon("ArmPierce");
        public static void EnableGunSetter()
        {
            if (GunSetter.Instance != null && !GunSetter.Instance.enabled) GunSetter.Instance.enabled = true;
        }
    }
}
