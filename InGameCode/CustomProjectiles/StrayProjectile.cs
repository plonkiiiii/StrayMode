// The humble bullet. Goes forward, hits thing, has no further ambitions.
using Straymode.InGameCode.CustomProjectiles;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ULTRAKILL.Portal;
using UnityEngine;

namespace Straymode.InGameCode.CustomProjectiles
{
    // Class is in session.
    [RequireComponent(typeof(ParryReceiver))]
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CustomParryProjectile))]
    public class StrayProjectile : MonoBehaviour
    {
        public float speed = 75f;
        float initialSpeed;
        public float damage = 1.5f;
        public string hitter = "revolver";
        public GameObject breakObject;
        [HideInInspector] public List<EnemyIdentifier> hitEnemies = new List<EnemyIdentifier>();
        [HideInInspector] public GameObject sourceWeapon;
        Rigidbody rb;
        int tick = 0;

        [HideInInspector] public bool canReflect = true;

        public bool isMagnetable = false;

        // We're live!
        void Start()
        {
            initialSpeed = speed;
            rb = GetComponent<Rigidbody>();
            gameObject.GetOrAddComponent<SimplePortalTraveler>().SetType(PortalTravellerType.PLAYER_PROJECTILE);
            gameObject.GetOrAddComponent<DestroyOnCheckpointRestart>();
        }

        // Fixed. Not broken. Fixed.
        void FixedUpdate()
        {
            tick++;
            if(tick > 5)
                rb.velocity = transform.forward * speed;
            if (PortalPhysicsV2.Raycast(transform.position, transform.forward, out PhysicsCastResult hitInfo, 1, LayerMaskDefaults.Get(LMD.Environment), QueryTriggerInteraction.Ignore))
            {
                if (!isMagnetable)
                    Destroy(gameObject);
                else
                {
                    rb.velocity = Vector3.Reflect(rb.velocity, hitInfo.normal);
                    transform.forward = rb.velocity.normalized;
                }
            }
        }

        // Rest in pieces.
        public void OnDestroy()
        {
            Instantiate(breakObject, transform.position, transform.rotation);
        }

        // Knock knock. Who's there? A collider.
        public void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<Breakable>(out Breakable brk) && !brk.unbreakable && brk.weak && !brk.precisionOnly && !brk.specialCaseOnly) brk.ForceBreak();
            //if (other.TryGetComponent<Glass>(out Glass gla)) gla.Shatter();
            EnemyIdentifier eid = null;
            EnemyIdentifierIdentifier eidid = null;
            if (!other.TryGetComponent<EnemyIdentifierIdentifier>(out eidid))
                if (!other.TryGetComponent<EnemyIdentifier>(out eid))
                {
                    return;
                }
            if (eidid) eid = eidid.eid;
            if (hitEnemies.Contains(eid)) return;
            eid.hitter = hitter;
            if (!eid.hitterWeapons.Contains(hitter)) eid.hitterWeapons.Add(hitter);
            if (eidid)
            {
                eid.DeliverDamage(eidid.gameObject, transform.forward * speed * 100, transform.position, damage, false, 0, sourceWeapon, false, false);
            }
            else
            {
                eid.DeliverDamage(eid.gameObject, transform.forward * speed * 100, transform.position, damage, false, 0, sourceWeapon, false, false);
            }
            if (!hitter.ToLower().Contains("sickle"))
            {
                damage *= 0.67f;
                speed += initialSpeed * 0.2f;
            }
            if (damage < 0.5f)
            {
                Destroy(gameObject);
                return;
            }
            GameObject obj = Instantiate(breakObject, transform.position, transform.rotation);
            if (obj.GetComponentsInChildren<Explosion>(true) != null)
            {
                foreach (Explosion exp in obj.GetComponentsInChildren<Explosion>(true))
                {
                    exp.sourceWeapon = this.sourceWeapon;
                }
            }
            hitEnemies.Add(eid);
        }
    }
}
