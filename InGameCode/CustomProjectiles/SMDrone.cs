// A friendly drone. For once a drone in this game is on your side. Cherish it.
using System.Collections.Generic;
using ULTRAKILL.Cheats;
using UnityEngine;
using UnityEngine.UI;
using static Straymode.MainCode;

namespace Straymode.InGameCode.CustomProjectiles
{
    // Behold, a class.
    public class SMDrone : MonoBehaviour
    {
        public GameObject sourceWeapon;

        private Transform nmov, droneOrigin, drone;

        private float num, droneRadius = 0.5f, droneMaxDist = 7f;

        private LayerMask environmentMask, hitMask;

        private float curFirerate;
        public float charge = 10;

        private bool shooting;

        private Slider chargeSlider;

        // Boot sequence engaged.
        public void Start()
        {
            nmov = NewMovement.Instance.transform;

            droneOrigin = transform.GetChild(0);
            drone = droneOrigin.GetChild(0);

            this.environmentMask |= 256;
            this.environmentMask |= 2048;
            this.environmentMask |= 16777216;
            this.hitMask |= this.environmentMask;
            this.hitMask |= 1024;
            this.hitMask |= 4;

            chargeSlider = drone.GetComponentInChildren<Slider>();
        }

        // Called once per frame. Unity said so (it's in the template).
        public void Update()
        {
            num = Mathf.MoveTowards(num, Mathf.Infinity, Time.deltaTime * 90f) % 360f;
            charge = NoWeaponCooldown.NoCooldown ? 20 : Mathf.MoveTowards(charge, 0, Time.deltaTime);
            curFirerate = Mathf.MoveTowards(curFirerate, 0, Time.deltaTime);

            if (charge <= 0)
            {
                Instantiate(Fetch<GameObject>("Assets/Particles/SparksNail.prefab"), drone.position, transform.rotation);
                Destroy(this.gameObject);
            }

            transform.position = Vector3.Lerp(transform.position, nmov.position, Vector3.Distance(transform.position, nmov.position) / 4f);

            transform.rotation = Quaternion.Euler(0, num, 0);
            RaycastHit hit;
            if (Physics.Raycast(droneOrigin.position, droneOrigin.forward, out hit, droneMaxDist + droneRadius, environmentMask))
            {
                drone.position = droneOrigin.position + droneOrigin.forward * (Vector3.Distance(droneOrigin.position, hit.point) - droneRadius);
            }
            else
            {
                drone.position = droneOrigin.position + droneOrigin.forward * 7;
            }

            drone.LookAt(bgbeam.hitPosition);

            if (shooting & curFirerate <= 0)
            {
                GameObject projectile = Instantiate(FetchFromBundle<GameObject>("Projectiles/GasolineProjectileRed.prefab", true), CameraController.Instance.transform.position, CameraController.Instance.transform.rotation);
                projectile.GetComponent<RevolverBeam>().alternateStartPoint = drone.position;
                projectile.GetComponent<RevolverBeam>().sourceWeapon = this.gameObject;
                curFirerate = 0.7f / (charge > 10f ? 2f : 1f);
            }

            chargeSlider.value = charge;
        }

        // 50 times a second, like clockwork.
        public void FixedUpdate()
        {
            bool canHit = false;
            RaycastHit[] hit = Physics.SphereCastAll(bgbeam.hitPosition, 7.5f, drone.forward, 1f, this.hitMask);
            if (hit != null & hit.Length != 0)
            {
                foreach (RaycastHit hit1 in hit)
                {
                    if (hit1.transform.TryGetComponent<EnemyIdentifierIdentifier>(out EnemyIdentifierIdentifier component))
                    {
                        if (component && component.eid && !component.eid.dead)
                        {
                            canHit = true;
                        }
                    }
                    if (hit1.transform.TryGetComponent<Breakable>(out Breakable brk))
                    {
                        if (!brk.unbreakable & brk.weak & !brk.precisionOnly)
                        {
                            canHit = true;
                        }
                    }
                    if (hit1.transform.TryGetComponent<Glass>(out Glass glass) && !glass.broken)
                    {
                        canHit = true;
                    }
                }
            }
            shooting = canHit;
        }
    }
}
