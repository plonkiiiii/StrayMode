using Straymode.InGameCode.CustomProjectiles;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ULTRAKILL.Portal;
using UnityEngine;

namespace Straymode.InGameCode.CustomProjectiles
{
    [RequireComponent(typeof(ParryReceiver))]
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CustomParryProjectile))]
    public class StrayProjectile : MonoBehaviour
    {
        public float speed = 75f;
        float initialSpeed;
        public float damage = 1.5f;
        public string hitter = "revolver";
        public GameObject breakObject, boingObject;
        [HideInInspector] public List<EnemyIdentifier> hitEnemies = new List<EnemyIdentifier>();
        [HideInInspector] public GameObject sourceWeapon;
        Rigidbody rb;
        int tick = 0;

        [HideInInspector] public bool canReflect = true;
        [HideInInspector] public bool isMagneted = false;

        public bool isMagnetable = false;

        int boings = 0;

        public static List<StrayProjectile> magnetables = new();

        void Start()
        {
            initialSpeed = speed;
            rb = GetComponent<Rigidbody>();
            gameObject.GetOrAddComponent<SimplePortalTraveler>().SetType(PortalTravellerType.PLAYER_PROJECTILE);
            gameObject.GetOrAddComponent<DestroyOnCheckpointRestart>();
            if (isMagnetable) magnetables.Add(this);
            InvokeRepeating("ClearHits", 0, 0.5f);
        }

        void ClearHits()
        {
            if (!isMagneted) return;
            hitEnemies.Clear();
        }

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
                    Instantiate(boingObject, transform.position, transform.rotation);
                    if (Vector3.Dot(transform.forward, hitInfo.point) < 0.85f)
                    {
                        boings++;
                        if (boings > 20)
                        {
                            Destroy(gameObject);
                        }
                    }
                }
            }
        }

        public void OnDestroy()
        {
            if (isMagnetable) magnetables.Remove(this);
            Instantiate(breakObject, transform.position, transform.rotation);
        }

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
            else
            {
                boings++;
                if (boings > 20)
                {
                    Destroy(gameObject);
                }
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
