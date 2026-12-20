// Your drill is the drill that will pierce the heavens. Also Hideous Masses.
using System.Collections.Generic;
using UnityEngine;
using static Straymode.MainCode;
using Straymode.WeaponCode;
using ULTRAKILL.Portal;

namespace Straymode.InGameCode.CustomProjectiles
{
    // A class act.
    public class SwordDrill : MonoBehaviour
    {
        public GameObject sourceWeapon, attachedSound, attachedParticle;
        public EnemyIdentifier curEnemy;
        public EnemyIdentifierIdentifier curEIDID;
        public float hitDamage = 5, embedDamage = 10;
        public List<EnemyIdentifier> hitEnemies;

        int environmentMask, hitMask;

        List<EnemyType> lightEnemies = new List<EnemyType>();

        public bool attached = false;

        FixedJoint fj;

        public StraySword sourceSwd;

        // And so it begins.
        public void Start()
        {
            Invoke("HitAttached", 0f);
            this.environmentMask = LayerMaskDefaults.Get(LMD.Environment);
            this.hitMask = LayerMaskDefaults.Get(LMD.EnemiesAndEnvironment);
            rb = GetComponent<Rigidbody>();
            this.lightEnemies.Add(EnemyType.Drone);
            this.lightEnemies.Add(EnemyType.Filth);
            this.lightEnemies.Add(EnemyType.Schism);
            this.lightEnemies.Add(EnemyType.Soldier);
            this.lightEnemies.Add(EnemyType.Stray);
            this.lightEnemies.Add(EnemyType.Streetcleaner);
            SimplePortalTraveler trav = this.GetOrAddComponent<SimplePortalTraveler>();
            trav.SetType(PortalTravellerType.PLAYER_PROJECTILE);
            trav.onTravel += OnPortalTraversal;
        }

        // Now you're thinking with portals.
        public void OnPortalTraversal(in PortalTravelDetails details)
        {

        }

        // Drill goes brrr while attached.
        public void HitAttached()
        {
            if (embedDamage <= 0) return;
            if (curEnemy != null)
            {
                curEnemy.hitter = "straydrill";
                if (!curEnemy.hitterWeapons.Contains("straysword1"))
                {
                    curEnemy.hitterWeapons.Add("straysword1");
                }
                curEnemy.DeliverDamage(curEIDID.gameObject, CameraController.instance.transform.forward * 1000, transform.position, Mathf.Min(0.1f, embedDamage), false, 0, this.sourceWeapon, false, false);
                HeatCutter.OilEnemy(curEnemy, 1f);
                embedDamage -= 0.01f;
                if (embedDamage <= 0) Break();
            }
            Invoke("HitAttached", 0.1f);
        }

        // Sparkles! For the drill. The drill deserves sparkles.
        public void AttachedParticle()
        {
            if (embedDamage <= 0) return;
            if (!attached) return;
            Instantiate(attachedParticle, transform.position, transform.rotation, transform.parent);
            Invoke("AttachedParticle", 1f);
        }

        Rigidbody rb;
        Harpoon harp;
        // Newton's homework.
        public void FixedUpdate()
        {
            if (attached) 
            {
                if (curEnemy && curEnemy.TryGetComponent<Mindflayer>(out Mindflayer mf))
                {
                    mf.dontTeleport = true;
                }
                return; 
            }
            transform.LookAt(transform.position + rb.velocity);
            if (Physics.SphereCast(transform.position, 0.5f, rb.velocity, out RaycastHit hit, 2.5f, hitMask))
            {
                EnemyIdentifier eid = null;
                EnemyIdentifierIdentifier eidid = null;
                if (hit.transform.TryGetComponent<EnemyIdentifier>(out eid))
                {
                    if (hitEnemies.Contains(eid)) return;
                    hitEnemies.Add(eid);
                    eidid = eid.GetComponentInChildren<EnemyIdentifierIdentifier>();
                }
                if (hit.transform.TryGetComponent<EnemyIdentifierIdentifier>(out eidid))
                {
                    if (hitEnemies.Contains(eidid.eid)) return;
                    eid = eidid.eid;
                    hitEnemies.Add(eid);
                }
                if (eid != null)
                {
                    if (harp == null)
                    {
                        harp = new GameObject("", new System.Type[]{typeof(Harpoon)}).GetComponent<Harpoon>();
                        harp.gameObject.SetActive(false);
                    }
                    if (!lightEnemies.Contains(eid.enemyType))
                    {
                        curEnemy = eid;
                        eid.drillers.Add(harp);
                        curEIDID = eidid;
                        attached = true;
                        transform.position = hit.point;
                        this.fj = base.gameObject.AddComponent<FixedJoint>();
                        this.fj.connectedBody = hit.transform.GetComponentInParent<Rigidbody>();
                        if (hit.transform.GetComponentInParent<GoreZone>())
                        {
                            this.transform.parent = hit.transform.GetComponentInParent<GoreZone>().transform;
                        }
                        attachedSound.SetActive(true);
                        Invoke("AttachedParticle", 0f);
                        return;
                    }
                    else
                    {
                        eid.hitter = "straydrillpierce";
                        if (!eid.hitterWeapons.Contains("straysword1"))
                        {
                            eid.hitterWeapons.Add("straysword1");
                        }
                        eid.DeliverDamage(eidid.gameObject, CameraController.instance.transform.forward * 1000, transform.position, hitDamage, false, 0, this.sourceWeapon, false, false);
                        return;
                    }
                }
                Break();
            }
        }
        public GameObject breakParticle;
        // Yank it back out. Dentist simulator.
        public void Pull()
        {
            if (curEnemy != null)
            {
                curEnemy.hitter = "straydrillpull";
                if (!curEnemy.hitterWeapons.Contains("straysword1"))
                {
                    curEnemy.hitterWeapons.Add("straysword1");
                }
                curEnemy.DeliverDamage(curEIDID.gameObject, CameraController.instance.transform.forward * 1000, transform.position, hitDamage, false, 0, this.sourceWeapon, false, false);
                curEnemy.drillers.Remove(harp);
            }
            CancelInvoke("HitAttached");
            CancelInvoke("AttachedParticle");
            GameObject part = Instantiate(breakParticle, transform.position, transform.rotation);
            part.transform.GetChild(0).GetComponent<LineRenderer>().SetPositions(new Vector3[2] { part.transform.position, NewMovement.Instance.playerCollider.bounds.center });
            Destroy(this.gameObject);
        }

        // And then it broke. Like my heart.
        public void Break()
        {
            CancelInvoke("HitAttached");
            CancelInvoke("AttachedParticle");
            GameObject part = Instantiate(breakParticle, transform.position, transform.rotation);
            part.transform.GetChild(0).GetComponent<LineRenderer>().SetPositions(new Vector3[2] { part.transform.position, NewMovement.Instance.playerCollider.bounds.center });
            Destroy(this.gameObject);
        }
    }
}
