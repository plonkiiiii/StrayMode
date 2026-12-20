// A projectile that exists purely to be punched back. Relatable.
using static Straymode.MainCode;
using UnityEngine;

namespace Straymode.InGameCode.CustomProjectiles
{
    // Behold, a class.
    public class CustomParryProjectile : MonoBehaviour
    {
        public GameObject spawnOnParry, explosion;
        public bool destroyOnParry;
        // Ow. Rude. (Gets punched back at its owner.)
        public void GetParried()
        {
            if (TryGetComponent<Projectile>(out Projectile p))
            {
                if (explosion != null)
                    p.explosionEffect = explosion;
                if (spawnOnParry != null)
                {
                    GameObject Spawned = Instantiate(spawnOnParry, p.transform.position, Quaternion.identity);
                    if (CameraFrustumTargeter.Instance.CurrentTarget != null && CameraFrustumTargeter.Instance.IsAutoAimed)
                    {
                        Spawned.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                    }
                    else
                    {
                        Spawned.transform.LookAt(bgbeam.hitPosition);
                    }
                    Spawned.transform.position += Spawned.transform.forward;
                    if (Spawned.TryGetComponent<RevolverBeam>(out RevolverBeam beam)) beam.sourceWeapon = p.sourceWeapon;
                    if (Spawned.TryGetComponent<ProjectileSpread>(out ProjectileSpread Spread)) Spread.GetComponentInChildren<Projectile>().sourceWeapon = p.sourceWeapon;
                }
                if (destroyOnParry)
                    p.Explode();
            }
            if (TryGetComponent<StrayProjectile>(out StrayProjectile p1))
            {
                if (explosion != null)
                    p1.breakObject = explosion;
                if (spawnOnParry != null)
                {
                    GameObject Spawned = Instantiate(spawnOnParry, p1.transform.position, Quaternion.identity);
                    if (CameraFrustumTargeter.Instance.CurrentTarget != null && CameraFrustumTargeter.Instance.IsAutoAimed)
                    {
                        Spawned.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                    }
                    else
                    {
                        Spawned.transform.LookAt(bgbeam.hitPosition);
                    }
                    Spawned.transform.position += Spawned.transform.forward;
                    if (Spawned.TryGetComponent<RevolverBeam>(out RevolverBeam beam)) beam.sourceWeapon = p1.sourceWeapon;
                    if (Spawned.TryGetComponent<ProjectileSpread>(out ProjectileSpread Spread)) Spread.GetComponentInChildren<Projectile>().sourceWeapon = p1.sourceWeapon;
                    if (Spawned.TryGetComponent<StrayProjectile>(out StrayProjectile sproj)) sproj.sourceWeapon = p1.sourceWeapon;
                }
                if (destroyOnParry)
                    Destroy(p1.gameObject);
            }
        }
    }
}
