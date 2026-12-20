// The Displacement Cannon's ball of chaos. Gets faster the longer you ignore it, like laundry.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ULTRAKILL.Portal;
using UnityEngine;
using static Straymode.MainCode;

namespace Straymode.InGameCode.CustomProjectiles
{
    // Behold, a class.
    public class VDCProjectile : MonoBehaviour
    {
        [HideInInspector] public int variant;
        public List<EnemyIdentifier> hitEnemies = new List<EnemyIdentifier>();
        public float damage;
        public int hitAmount;
        public GameObject hitEffect, explodeEffect;
        public GameObject sourceWeapon;
        public float maxSpeed, speed, speedIncrease;
        public bool alwaysExplodeOnContact;
        Rigidbody rb;
        AudioSource aud;

        // Ready, set, go.
        public void Start()
        {
            rb = GetComponent<Rigidbody>();
            InvokeRepeating("SpeedIncrease", 0, 0.1f);
            aud = GetComponent<AudioSource>();
            SimplePortalTraveler trav = this.GetOrAddComponent<SimplePortalTraveler>();
            trav.SetType(PortalTravellerType.PLAYER_PROJECTILE);
            trav.onTravel += OnPortalTraversal;
        }

        // Whoosh.
        public void OnPortalTraversal(in PortalTravelDetails details)
        {

        }

        // Contact!
        public void OnTriggerEnter(Collider other)
        {
            EnemyIdentifier eid = null;
            EnemyIdentifierIdentifier eidid = null;
            if (other.transform.TryGetComponent<Glass>(out Glass glass) && !glass.broken)
            {
                glass.Shatter();
            }
            if (other.transform.TryGetComponent<Flammable>(out Flammable flm) && variant != 2)
            {
                flm.Burn(10, false);
            }
            if (other.transform.TryGetComponent<Breakable>(out Breakable brk))
            {
                if (!brk.unbreakable) brk.Break();
            }
            if (other.transform.TryGetComponent<EnemyIdentifierIdentifier>(out EnemyIdentifierIdentifier eii))
            {
                eid = eii.eid;
                eidid = eii;
            }
            if (other.transform.TryGetComponent<EnemyIdentifier>(out EnemyIdentifier e))
            {
                eidid = e.GetComponentInChildren<EnemyIdentifierIdentifier>();
                eid = e;
            }
            if (eid == null || eidid == null)
                return;
            if (hitEnemies.Contains(eid))
                return;
            if(!alwaysExplodeOnContact)
                Instantiate(hitEffect, transform.position, transform.rotation);
            hitEnemies.Add(eid);
            hitAmount--;
            eid.hitter = "railcannon";
            if (!eid.hitterWeapons.Contains("railcannon1"))
            {
                eid.hitterWeapons.Add("railcannon1");
            }
            eid.DeliverDamage(eidid.gameObject, CameraController.instance.transform.forward * 1000, eidid.transform.position, damage, false, 0, this.sourceWeapon, false, false);
            if (eid.enemyType == EnemyType.Turret && eid.TryGetComponent<Turret>(out Turret turret))
            {
                turret.Interrupt();
            }
            if (eid.enemyType == EnemyType.Sisyphus && eid.TryGetComponent<Sisyphus>(out Sisyphus sisy))
            {
                sisy.Knockdown(transform.position);
            }
            if (hitAmount <= 0 || alwaysExplodeOnContact)
            {
                CancelInvoke("SpeedIncrease");
                Destroy(this.gameObject);
            }
        }

        // Physics o'clock.
        public void FixedUpdate()
        {
            rb.velocity = transform.forward * speed;
            if (PortalPhysicsV2.Raycast(transform.position, transform.forward, out PhysicsCastResult hit, rb.velocity.magnitude * Time.fixedDeltaTime, LayerMaskDefaults.Get(LMD.Environment)))
            {
                transform.position = hit.point;
                CancelInvoke("SpeedIncrease");
                Destroy(this.gameObject);
            }
        }

        // The heartbeat. Ba-dum.
        public void Update()
        {
            if (variant == 3)
            {
                aud.pitch += Time.deltaTime * 0.33f;
            }
        }

        // Gotta go fast.
        public void SpeedIncrease()
        {
            if (speed < maxSpeed)
                speed *= 1 + speedIncrease;
            else speed = maxSpeed;
        }

        // Goodbye, cruel world.
        public void OnDestroy()
        {
            GameObject exp = Instantiate(explodeEffect, transform.position, transform.rotation);
            foreach(Explosion explo in exp.GetComponentsInChildren<Explosion>())
            {
                explo.sourceWeapon = this.sourceWeapon;
            }
        }
    }
}
