// A hand-rolled physics engine for one (1) anchor. Isaac Newton is watching and he is nervous.
using UnityEngine;
using Straymode.WeaponCode;
using static Straymode.MainCode;
using ULTRAKILL.Portal;
using ULTRAKILL.Cheats;

namespace Straymode.InGameCode
{
    // Class is in session.
    [ExecuteAlways]
    public class Anchor_PhysicsSim : MonoBehaviour
    {
        public int variant = 1;
        [HideInInspector] public Vector3 velocity = new Vector3();
        public float gravity = 10, drag = 1;
        public Vector3 initialVel = new Vector3(50, 0, 0);
        public bool relative = true;
        public bool AlwaysDrawGizmo = false;
        [HideInInspector] public bool enablePhysics = false;
        public LayerMask lm;
        public float damage;
        // Big Bang, but anchor-sized.
        public void StartPhysics() {
            if (!relative)
            {
                velocity = initialVel;
            }
            else
            {
                velocity = transform.forward * initialVel.x + transform.up * initialVel.y + transform.right * initialVel.z;
            }
            lastPos = transform.position;
            enablePhysics = true;
        }

        bool stuck = false;

        public AudioSource src, ringsrc;
        public AudioClip hitGround, hitFlesh, pull;

        public bool pulling = false;

        public Anchor sourceWeapon;

        EnemyIdentifier curEnemy;
        GameObject curEnemyLimb;

        LineRenderer lr;

        public GameObject grHitParticle, pullParticle;

        int pulled = 0;

        HookPoint point;

        public void Wind() => NewMovement.Instance.windState = Mathf.Max(NewMovement.Instance.windState, 0.5f);

        // Start is called before the first frame update
        // Ready, set, go.
        void Start()
        {
            if (!relative)
            {
                velocity = initialVel;
            }
            else
            {
                velocity = transform.forward * initialVel.x + transform.up * initialVel.y + transform.right * initialVel.z;
            }
            lastPos = transform.position;
            lr = GetComponentInChildren<LineRenderer>();
            curAnchProj = this;
            SimplePortalTraveler trav = this.GetOrAddComponent<SimplePortalTraveler>();
            trav.SetType(PortalTravellerType.PLAYER_PROJECTILE);
            trav.onTravel += OnPortalTraversal;
            if (GetComponentInChildren<HookPoint>(false))
            {
                point = GetComponentInChildren<HookPoint>(false);
                point.transform.parent = null;
                CopyPositionAndRotation f = point.GetOrAddComponent<CopyPositionAndRotation>();
                f.target = this.transform;
                f.copyPosition = true;
                f.copyRotation = false;
                DestroyObjects obj = point.GetOrAddComponent<DestroyObjects>();
                obj.destroyOnEnable = false;
                obj.dontDestroyOnTrigger = true;
                obj.targets = new GameObject[] { point.gameObject };
                point.slingShotForce /= Mathf.Max(1, NewMovement.Instance.rocketRides);
                point.onHook.onActivate.AddListener(() => { NewMovement.Instance.rocketRides++; SuperDash.Instance?.RefreshJump(); });
                point.onUnhook.onActivate.AddListener(() => { obj.Destroy(); this.Wind(); });
                point.onReach.onActivate.AddListener(() => { obj.Destroy(); this.Wind(); });
                if (NewMovement.Instance.rocketRides >= 3 && !NoWeaponCooldown.NoCooldown)
                {
                    Destroy(point.gameObject);
                    point = null;
                }
            }
        }

        // Now you're thinking with portals (and anchors).
        public void OnPortalTraversal(in PortalTravelDetails details)
        {
            Vector3 vec = transform.position;
            //vec = details.enterToExit.MultiplyPoint3x4(vec);
            lastPos = vec;
        }

        Vector3 lastPos = new Vector3();

        // CLANG.
        public void Collide(RaycastHit hit, EnemyIdentifier enemy, EnemyIdentifierIdentifier limb)
        {
            if (enemy == null)
            {
                src.clip = hitGround;
                if (!superCharged)
                {
                    Instantiate(Fetch<GameObject>("Assets/Prefabs/Attacks and Projectiles/Explosions/Explosion Rocket Harmless.prefab"), transform.position, Quaternion.identity);
                }
                if (superCharged)
                {
                    GameObject explosion = Instantiate(FetchFromBundle<GameObject>("Projectiles/Explosion Anchor Supercharged Small.prefab", true), transform.position, Quaternion.identity);
                    foreach (Explosion exp in explosion.GetComponentsInChildren<Explosion>(true)) { exp.sourceWeapon = this.sourceWeapon.gameObject; }
                }
                if (variant == 2)
                {
                    Instantiate(Fetch<GameObject>("Assets/Prefabs/Attacks and Projectiles/Explosions/Explosion Rocket Harmless.prefab"), transform.position, Quaternion.identity);
                    Destroy(this.gameObject);
                }
            }
            else
            {
                src.clip = hitFlesh;
                Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Head.prefab"), transform.position, transform.rotation).SetActive(true);
                GameObject blood2 = Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Spray.prefab"), transform.position, Quaternion.identity);
                blood2.transform.forward = -transform.forward;
                blood2.transform.parent = transform.parent;
                if (!superCharged)
                {
                    enemy.hitter = "strayanch";
                    if (!enemy.hitterWeapons.Contains("strayanch" + sourceWeapon.variant))
                    {
                        enemy.hitterWeapons.Add("strayanch" + sourceWeapon.variant);
                    }
                    enemy.DeliverDamage(limb.gameObject != null ? limb.gameObject : enemy.overrideCenter.gameObject, transform.forward * 1000f, transform.position, damage, false, 0, sourceWeapon.gameObject, false, false);
                    Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Head.prefab"),
                            transform.position + new Vector3(Random.Range(-1f, 1f), Random.Range(-1f,  1f),
                            Random.Range(-1f, 1f)),
                            transform.rotation,
                            enemy.GetGoreZone() ? enemy.GetGoreZone().transform : null).SetActive(true);
                }
                if (variant == 1)
                {
                    if (!enemy.flying && enemy.gce != null && !enemy.gce.onGround && !enemy.gce.touchingGround && !superCharged)
                    {
                        GameObject explosion = Instantiate(FetchFromBundle<GameObject>("Projectiles/Explosion Anchor.prefab", true), limb.gameObject != null ? limb.transform.position : enemy.overrideCenter.position, Quaternion.identity);
                        foreach (Explosion exp in explosion.GetComponentsInChildren<Explosion>(true)) { exp.sourceWeapon = this.sourceWeapon.gameObject; }
                        Pull();
                    }
                    else
                    {
                        if (superCharged)
                        {
                            GameObject explosion = Instantiate(FetchFromBundle<GameObject>("Projectiles/Explosion Anchor.prefab", true), limb.gameObject != null ? limb.transform.position : enemy.overrideCenter.position, Quaternion.identity);
                            foreach (Explosion exp in explosion.GetComponentsInChildren<Explosion>(true)) { exp.sourceWeapon = this.sourceWeapon.gameObject; }
                        }
                    }
                }
                if (variant == 2)
                {
                    velocity = (NewMovement.Instance.cc.transform.position - transform.position).normalized;
                }
                curEnemy = enemy;
                curEnemyLimb = limb.gameObject != null ? limb.gameObject : enemy.overrideCenter.gameObject;
            }
            src.Play();
            if (curAnchProj != this)
            {
                Destroy(this.gameObject);
            }
            else
            {
                Pull();
            }
        }

        // The point where things stop being alive.
        public void KillPoint()
        {
            if (point)
            {
                if (!point.hooked)
                {
                    Destroy(point.gameObject); return;
                }
                Wind();
                Destroy(point.GetComponent<CopyPositionAndRotation>());
                point.Deactivate();
                Destroy(point.gameObject);
                //point.transform.position = CameraController.Instance.transform.position + (transform.position - CameraController.Instance.transform.position).normalized * 3f;
            }
        }

        // Pull! (Not a clay pigeon, it's an anchor. Bigger.)
        public void Pull()
        {
            pulled++;
            if (pulled > 2) { Destroy(gameObject); return; }
            KillPoint();
            ringsrc.pitch = 1;
            if (stuck)
            {
                src.clip = pull;
                src.Play();
                //GameObject part = Instantiate(pullParticle, transform.position, Quaternion.identity);
                //part.transform.up = (transform.position - NewMovement.Instance.playerCollider.bounds.center).normalized;
            }
            pulling = true;
            if (curEnemy != null)
            {
                EnemyIdentifier enemy = curEnemy;
                Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Body.prefab"), transform.position, transform.rotation, transform.parent);
                GameObject blood2 = Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Spray.prefab"), transform.position, Quaternion.identity);
                blood2.transform.parent = transform.parent;
                blood2.transform.forward = -transform.forward;
                /*enemy.hitter = "strayanch";
                if (!enemy.hitterWeapons.Contains("strayanch" + sourceWeapon.variant))
                {
                    enemy.hitterWeapons.Add("strayanch" + sourceWeapon.variant);
                }
                enemy.DeliverDamage(curEnemyLimb, transform.forward * 1000f, transform.position, damage[1], false, 0, sourceWeapon.gameObject, false, false);
            */}
            if (sourceWeapon != null)
            {
                sourceWeapon.anim.SetTrigger("Pull");
            }
            transform.parent = null;
        }
        float tp = 0;
        // Update is called once per frame

        public bool frozen;

        public bool superCharged;

        float froztime = 0;

        // Freeze! Everybody clap your hands.
        public void Freeze()
        {
            frozen = true;
            if (curAnchProj == this)
            {
                curAnchProj = null;
            }
            if (this.sourceWeapon.curProj == this)
            {
                this.sourceWeapon.curProj = null;
                this.sourceWeapon.pt2 = 2;
                this.sourceWeapon.didPullFinishAnim = true;
            }
            transform.Find("anchor").gameObject.SetActive(false);
            transform.Find("anchorFrozen").gameObject.SetActive(true);
        }

        // Let it go, let it go...
        public void Unfreeze()
        {
            frozen = false;
            transform.Find("FreezeEffect").gameObject.SetActive(false);
        }

        // ~170 lines of homemade physics. Newton, Galileo and plonk.
        void FixedUpdate()
        {
            if (!enablePhysics) return;
            if (point && point.hooked)
            {
                Wind();
            }
            transform.Find("FreezeEffect").gameObject.SetActive(frozen);
            switch (variant)
            {
                case 1:
                    if (freezeAnchors && !frozen) Freeze();
                    if (frozen)
                    {
                        froztime += Time.deltaTime;
                        if (!superCharged && froztime >= 1)
                        {
                            superCharged = true;
                            transform.Find("SuperChargeEffect").gameObject.SetActive(true);
                            transform.Find("anchorFrozen").gameObject.SetActive(false);
                            transform.Find("anchorCharged").gameObject.SetActive(true);
                            velocity *= 2;
                        }
                        if (!freezeAnchors)
                        {
                            Unfreeze();
                        }
                        if (stuck || pulling)
                        {
                            GameObject explosion = Instantiate(Fetch<GameObject>("Assets/Prefabs/Attacks and Projectiles/Explosions/Explosion Rocket Harmless.prefab"), transform.position, Quaternion.identity);
                            foreach (Explosion exp in explosion.GetComponentsInChildren<Explosion>(true)) { exp.sourceWeapon = this.sourceWeapon.gameObject; exp.enemyDamageMultiplier *= 0.75f; }
                            Destroy(this.gameObject);
                        }
                        return;
                    }
                break;
                case 2:


                break;
            }
            if (sourceWeapon == null) Destroy(gameObject);

            if (!sourceWeapon.gameObject.activeSelf)
            {
                PortalPhysicsV2.ProjectThroughPortals(NewMovement.Instance.transform.position, transform.position, out Vector3 end, out Quaternion endR);
                lr.SetPositions(new Vector3[] { transform.position, end });
            }
            else
            {
                lr.SetPositions(new Vector3[] { Vector3.zero, Vector3.zero });
            }

            if (!stuck && !pulling)
            {
                if (NewMovement.Instance.cc.gravityVec == Vector3.zero)
                {
                    velocity += Vector3.down * gravity * Time.deltaTime;
                }
                {
                    velocity += NewMovement.Instance.cc.gravityVec * gravity * Time.deltaTime;
                }

                velocity = Vector3.MoveTowards(velocity, new Vector3(0, Mathf.Clamp(velocity.y, float.NegativeInfinity, 0), 0), Time.deltaTime * drag);

                transform.position += velocity * Time.deltaTime;

                transform.forward = velocity;

                if (Physics.SphereCast(lastPos, 1.5f, transform.position - lastPos, out RaycastHit hit, Vector3.Distance(lastPos, transform.position), LayerMaskDefaults.Get(LMD.Enemies)))
                {
                    if (!(hit.transform.TryGetComponent<EnemyIdentifier>(out EnemyIdentifier eid2)))
                    {
                        EnemyIdentifier eid = null;
                        EnemyIdentifierIdentifier eii = null;

                        bool deflect = false;
                        if (variant != 2)
                        {
                            if (hit.transform.TryGetComponent<EnemyIdentifierIdentifier>(out eii))
                            {
                                eid = eii.eid;
                                if (eii.eid.FullName == "Soldier" && eii.eid.overrideFullName == "")
                                {
                                    if (eii.eid.gce != null && (eii.eid.gce.onGround || eii.eid.gce.touchingGround))
                                    {
                                        eii.eid.GetComponent<ZombieProjectiles>().Block((eii.eid.GetCenter().position - NewMovement.Instance.playerCollider.center).normalized);
                                        deflect = true;
                                    }
                                }
                            }
                            if (!deflect)
                            {
                                stuck = true;
                                velocity = new Vector3();
                                gravity = 0;
                                transform.position = hit.point;
                                transform.parent = hit.transform;
                                Collide(hit, eid, eii);
                            }
                            else
                            {
                                Collide(hit, null, null);
                            }
                        }
                        else
                        {
                            if (hit.transform.TryGetComponent<EnemyIdentifierIdentifier>(out eii))
                            {
                                eid = eii.eid;
                            }
                            Collide(hit, eid, eii);
                        }
                    }
                    lastPos = transform.position;
                }
                if (Physics.Raycast(lastPos, transform.position - lastPos, out RaycastHit hit1, Vector3.Distance(lastPos, transform.position), LayerMaskDefaults.Get(LMD.Environment)))
                {
                    bool flag = false;
                    if (hit1.transform.TryGetComponent<Breakable>(out Breakable brk))
                    {
                        if ((!brk.unbreakable & brk.weak & !brk.precisionOnly) || brk.forceSawbladeable)
                        {
                            brk.ForceBreak();
                            flag = true;
                        }
                    }
                    if (hit1.transform.TryGetComponent<Glass>(out Glass glass) && !glass.broken)
                    {
                        glass.Shatter();
                        flag = true;
                    }
                    if (!flag)
                    {
                        stuck = true;
                        velocity = new Vector3();
                        gravity = 0;
                        transform.position = hit1.point;
                        transform.parent = hit1.transform;

                        lastPos = transform.position;

                        Collide(hit1, null, null);

                        GameObject part = Instantiate(grHitParticle, hit1.point + hit1.normal * 0.1f, Quaternion.identity);
                        part.transform.up = -hit1.normal;

                        if (variant == 2)
                        {
                            Destroy(this.gameObject);
                        }
                    }
                }
            }
            if (pulling && variant != 2)
            {
                tp += Time.deltaTime*2;

                transform.position = Vector3.MoveTowards(transform.position, NewMovement.Instance.playerCollider.bounds.center, Time.deltaTime * 100f * tp);

                transform.forward = (transform.position-NewMovement.Instance.playerCollider.bounds.center).normalized;

                if (Vector3.Distance(transform.position, NewMovement.Instance.playerCollider.bounds.center) < 2)
                {
                    pulling = false;
                    Destroy(gameObject);
                }
            }
        }


        // Interpretive physics. Like interpretive dance, but with vectors.
        public void PhysInterpret()
        {
            if (stuck) return;
            if (!enablePhysics)
            {
                if (!relative)
                {
                    velocity = initialVel;
                }
                else
                {
                    velocity = transform.forward * initialVel.x + transform.up * initialVel.y + transform.right * initialVel.z;
                }
            }
            Vector3 vel = velocity;
            Vector3 lastPos = transform.position;
            Vector3 curPos = transform.position;
            for (int i = 0; i < 999; i++)
            {
                float physTick = 0.05f;
                vel += Vector3.down * gravity * physTick;
                vel = Vector3.MoveTowards(vel, new Vector3(0, Mathf.Clamp(vel.y, float.NegativeInfinity, 0), 0), physTick * drag);
                Gizmos.DrawLine(lastPos, lastPos + vel * physTick);
                Gizmos.DrawSphere(lastPos, (vel * physTick).magnitude);
                lastPos += vel * physTick;
                if (Physics.Raycast(curPos, lastPos - curPos, out RaycastHit hit, Vector3.Distance(curPos, lastPos), lm))
                {
                    Gizmos.color = Color.red;
                    Gizmos.DrawSphere(hit.point, 2);
                    Gizmos.DrawSphere(hit.point + hit.normal * 5, 1.5f);
                    break;
                }
                curPos = lastPos;
            }
        }

        // Goodbye, cruel world.
        public void OnDestroy()
        {
            KillPoint();
            if (curAnchProj == this && this.sourceWeapon.curProj == this)
            {
                sourceWeapon.didPullFinishAnim = false;
                sourceWeapon.pt2 = 0.5f;
            }
        }

        // Pretty debug lines when selected. Editor eye candy.
        private void OnDrawGizmosSelected()
        {
            if (AlwaysDrawGizmo) return;
            PhysInterpret();
        }

        // Pretty debug lines always. Even more eye candy.
        private void OnDrawGizmos()
        {
            if (!AlwaysDrawGizmo) return;
            PhysInterpret();
        }
    }
}