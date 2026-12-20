// Black hole sun, won't you come, and swallow every Filth in 0-1.
using static Straymode.MainCode;
using UnityEngine;
using System.Collections.Generic;
using Interop.std;

namespace Straymode.InGameCode.CustomProjectiles
{
    // A class act.
    public class BlackHole : MonoBehaviour
    {
        public GameObject sourceWeapon;
        public GameObject projectileToShoot, superProjectile, zap, explosionEffect, superExplosionEffect, superDuperExplosionEffect;
        public GameObject suckEffect, smallSuckEffect;

        public AnimationCurve curve;

        int environmentMask, hitMask;

        float lastProjDamage = 0;

        // Once upon a time...
        void Start()
        {
            this.environmentMask = LayerMaskDefaults.Get(LMD.Environment);
            this.hitMask = LayerMaskDefaults.Get(LMD.EnemiesAndEnvironment);
            curHoles.Add(this);
            if (!TryGetComponent<StraymodeTargetable>(out StraymodeTargetable st))
            {
                st = this.GetOrAddComponent<StraymodeTargetable>();
                st.onlyCertainWeapons = true;
                st.targetableWeapons = new List<string>()
                {
                    "stray lasergun",
                    "stray pistol",
                    "stray pistol marksman",
                    "shotgunweapon",
                    "shotgunweapon green",
                };
                st.hole = this;
            }
        }

        // F in the chat.
        void OnDestroy()
        {
            curHoles.Remove(this);
        }
        public int bounces = 0;
        public Vector3 lastBouncePos;
        // A black hole that bounces. Physicists are crying somewhere.
        public void Bounce()
        {
            gameObject.layer = LayerMask.NameToLayer("Invincible");
            cd = 0; plinked = false;
            if (lastProjDamage < 5f)
                lastProjDamage += 1f;
            enemies.Clear();
            Vector3 pos = MakeProjectile(CameraController.Instance.transform.forward);
            enemies.Clear();
            if (pos != Vector3.zero)
            {
                transform.position = pos;
            }
            lastBouncePos = transform.position;
            bounces++;

            Rigidbody rb = transform.GetOrAddComponent<Rigidbody>();
            rb.velocity = Vector3.up * 20f;
            rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        }

        // The black hole spits things out now. Hawking radiation, but violent.
        public Vector3 MakeProjectile(Vector3 fallback = default(Vector3))
        {
            GameObject proj = null;
            if(lastProjDamage < 8)
                proj = Instantiate(projectileToShoot, transform.position, transform.rotation);
            else
                proj = Instantiate(superProjectile, transform.position, transform.rotation);
            if (proj == null) return Vector3.zero;
            EnemyIdentifier eid = null;
            int ret = 5;
            if (CoinTracker.Instance.revolverCoinsList.Count > 0)
            {
                proj.transform.forward = (CoinTracker.Instance.revolverCoinsList[0].transform.position - transform.position).normalized;
                return (CoinTracker.Instance.revolverCoinsList[0].transform.position-transform.position).normalized;
            }
            FindEnemy:
            if (eid == null && ret > 0)
            {
                ret--;
                GetEnemy(transform.position, out eid);
                if (eid == null) goto FindEnemy;
            }
            if (eid != null)
            {
                enemies.Add(eid);
                if (eid.weakPoint == null)
                    proj.transform.LookAt(eid.GetCenter());
                else 
                { 
                    if (eid.weakPoint.TryGetComponent<Collider>(out Collider col))
                        proj.transform.LookAt(col.bounds.center); 
                    else proj.transform.LookAt(eid.GetCenter());
                }
            }
            else
            {
                if (Vector3.Distance(Vector3.zero, fallback) < 0.5f)
                {
                    proj.transform.rotation = Quaternion.Euler(new Vector3(Random.Range(-360f, 360f), Random.Range(-360f, 360f), Random.Range(-360f, 360f)));
                }
                else
                {
                    proj.transform.forward = fallback;
                }
            }
            if (proj.TryGetComponent<RevolverBeam>(out RevolverBeam rb))
            {
                rb.sourceWeapon = GunControl.Instance.currentWeapon;
                rb.maxHitsPerTarget = 1;
                rb.damage = lastProjDamage;
                if(eid != null)
                if (eid.drone != null && eid.enemyType == EnemyType.Drone) rb.damage *= 2;
            }
            if (eid != null)
            {
                if (eid.weakPoint != null)
                {
                    if (eid.weakPoint.TryGetComponent<Collider>(out Collider col1))
                        return col1.bounds.center;
                    else return eid.GetCenter().position;
                }
                else return eid.GetCenter().position;
            }
            else
            {
                return Vector3.zero;
            }
        }

        public bool relayed = false;
        public bool railcannon = false;

        // Passes the hit along. Hot potato, but it's damage.
        public void HitRelay()
        {
            relayed = true;
            Log("[StrayMode] Black Hole:" + this.gameObject + " " + lastProjDamage);
            if (!GetNearBH(transform.position, out BlackHole abcdefg))
            {
                MakeProjectile();
            }
            if (charged && !railcannon) MakeProjectile();
            if (GetNearBH(transform.position, out BlackHole bh))
            {
                GameObject z = Instantiate(zap, Vector3.zero, Quaternion.identity);
                z.GetComponent<LineRenderer>().SetPositions(new Vector3[2] { transform.position, bh.transform.position });
                bh.lastProjDamage = lastProjDamage + 1f;
                bh.enemies = enemies;
                if (railcannon) bh.railcannon = true;
                if (charged && !railcannon) bh.ResetCharge();
                bh.Invoke("HitRelay", 0.1f);
            }
            Explode();
        }

        // 150 lines of deciding what happens when you touch a black hole. Real answer: you die.
        public void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<StrayProjectile>(out StrayProjectile proj) && proj.canReflect)
            {
                if (!proj.transform.name.Contains("BH"))
                {
                    if (proj.hitter.ToLower().Contains("revolver"))
                    {
                        lastProjDamage = ((float)proj.damage / 4f) + 1.5f;
                        Log("[StrayMode] Black Hole:" + this.gameObject + " " + lastProjDamage);
                        if (!GetNearBH(transform.position, out BlackHole abcdefg))
                        {
                            MakeProjectile();
                        }
                        if (charged && !railcannon) MakeProjectile();
                        if (GetNearBH(transform.position, out BlackHole bh))
                        {
                            relayed = true;
                            GameObject z = Instantiate(zap, Vector3.zero, Quaternion.identity);
                            z.GetComponent<LineRenderer>().SetPositions(new Vector3[2] { transform.position, bh.transform.position });
                            bh.lastProjDamage = lastProjDamage + 1.25f;
                            bh.enemies = enemies;
                            if (charged && !railcannon) bh.ResetCharge();
                            bh.Invoke("HitRelay", 0.1f);
                        }
                        if (proj != null)
                            Destroy(proj.gameObject);
                        Explode();
                    }
                    if (proj.hitter.ToLower().Contains("sickle"))
                    {
                        Log("[StrayMode] Black Hole:" + this.gameObject + " " + lastProjDamage);
                        GameObject newProj = FetchFromBundle<GameObject>("Projectiles/SickleProjectile Supercharged Variant.prefab", true);
                        StrayProjectile proj2 = Instantiate(newProj, transform.position, transform.rotation).GetComponent<StrayProjectile>();
                        StrayProjectile proj3 = Instantiate(newProj, transform.position, transform.rotation).GetComponent<StrayProjectile>();
                        proj2.speed *= 2;
                        proj3.speed *= 2;
                        proj2.sourceWeapon = proj.sourceWeapon;
                        proj3.sourceWeapon = proj.sourceWeapon;
                        proj2.canReflect = false;
                        proj3.canReflect = false;
                        proj2.damage += 1;
                        proj3.damage += 1;
                        Destroy(proj.gameObject);
                        EnemyIdentifier eid = null;
                        if (eid == null)
                            GetEnemy(transform.position, out eid);
                        if (eid != null)
                        { proj2.transform.LookAt(eid.GetCenter()); enemies.Add(eid); }
                        else
                            proj2.transform.Rotate(new Vector3(UnityEngine.Random.Range(-180f, 180f), UnityEngine.Random.Range(-180f, 180f), UnityEngine.Random.Range(-180f, 180f)));
                        EnemyIdentifier eid2 = null;
                        if (eid2 == null)
                            GetEnemy(transform.position, out eid2);
                        if (eid2 != null)
                        { proj3.transform.LookAt(eid2.GetCenter()); enemies.Add(eid2); }
                        else
                            proj3.transform.Rotate(new Vector3(UnityEngine.Random.Range(-180f, 180f), UnityEngine.Random.Range(-180f, 180f), UnityEngine.Random.Range(-180f, 180f)));
                        
                        Explode();
                    }
                }
            }
            if (other.TryGetComponent<VDCProjectile>(out VDCProjectile p) && p.variant != 2)
            {
                if (p.alwaysExplodeOnContact) { Explode(); Destroy(p.gameObject); Instantiate(superDuperExplosionEffect, transform.position,transform.rotation); return;  }
                railcannon = true;
                lastProjDamage = (float)p.damage + 1f;
                if (!GetNearBH(transform.position, out BlackHole abcdefg))
                {
                    MakeProjectile();
                }
                if (GetNearBH(transform.position, out BlackHole bh)) 
                { 
                    relayed = true;
                    GameObject z = Instantiate(zap, Vector3.zero, Quaternion.identity);
                    z.GetComponent<LineRenderer>().SetPositions(new Vector3[2] { transform.position, bh.transform.position });
                    bh.lastProjDamage = lastProjDamage + 1.5f;
                    bh.enemies = enemies;
                    bh.railcannon = true;
                    bh.Invoke("HitRelay", 0.1f);
                }
                Destroy(p.gameObject);
                Explode();
            }
            if (other.TryGetComponent<Grenade>(out Grenade gren))
            {
                if (!gren.enemy)
                {
                    Destroy(gren.gameObject);
                    GameObject exp = Instantiate(superExplosionEffect, transform.position, Quaternion.identity);
                    foreach (Explosion e in exp.GetComponentsInChildren<Explosion>())
                    {
                        e.sourceWeapon = this.sourceWeapon;
                    }
                    Explode();
                }
            }
            if (other.TryGetComponent<HeatCutter>(out HeatCutter cutter))
            {
                List<EnemyIdentifier> toRemove = new List<EnemyIdentifier>();
                List<EnemyIdentifier> activeEnemies = EnemyTracker.Instance.GetCurrentEnemies();
                if (activeEnemies != null && activeEnemies.Count > 0)
                {
                    foreach (EnemyIdentifier enemy in activeEnemies) if (enemy.dead || enemies.Contains(enemy) || enemy.blessed) toRemove.Add(enemy);
                    foreach (EnemyIdentifier enemy in toRemove) activeEnemies.Remove(enemy);
                    EnemyIdentifier eid = activeEnemies[0];
                    float prevDist = 99999999;
                    List<EnemyType> classBlacklist = new List<EnemyType>()
                    {
                        EnemyType.Idol,
                        EnemyType.Wicked,
                        EnemyType.Deathcatcher,
                    };
                    foreach (EnemyIdentifier enemy in activeEnemies)
                    {
                        if (!classBlacklist.Contains(enemy.enemyType))
                        {
                            if (enemy.TryGetComponent<Collider>(out Collider col))
                            {
                                if (Vector3.Distance(transform.position, col.ClosestPointOnBounds(transform.position)) < 20)
                                {
                                    enemy.hitter = "fire";
                                    enemy.DeliverDamage(enemy.gameObject, Vector3.zero, col.ClosestPointOnBounds(transform.position), 5f, false, 0, cutter.sourceWeapon);
                                    HeatCutter.BurnEnemy(eid, 10f, 4f);
                                }
                            }
                            else
                            {
                                if (Vector3.Distance(transform.position, enemy.GetCenter().position) < 20)
                                {
                                    enemy.hitter = "fire";
                                    enemy.DeliverDamage(enemy.gameObject, Vector3.zero, enemy.GetCenter().position, 5f, false, 0, cutter.sourceWeapon);
                                    foreach (Flammable f in enemy.GetComponentsInChildren<Flammable>())
                                    {
                                        f.Burn(10, true);
                                    }
                                }
                            }
                        }
                    }
                }
                Instantiate(DefaultReferenceManager.Instance.explosion, transform.position, Quaternion.identity, transform.parent);
                Destroy(other.gameObject);
                Explode();
            }
        }
        float cd = 0;
        bool plinked = false, charged = false;
        public GameObject plinkObject;

        // Every frame. Forever. No breaks. Worker's rights for Update() when?
        public void Update()
        {
            cd += Time.deltaTime;
            if (cd >= (bounces>1?1.25f:4f)) Explode();
            if (cd > 0.5f && !plinked)
            {
                gameObject.layer = LayerMask.NameToLayer("Projectile");
                Instantiate(plinkObject, transform.position, transform.rotation, transform);
                plinked = true;
                charged = true;
            }
            if (cd >= 1.25f)
            {
                charged = false;
            }
        }
        // Charge reset. The black hole needs a nap.
        public void ResetCharge()
        {
            cd = 0.5f;
            plinked = true;
            charged = true;
        }
        private List<EnemyIdentifier> enemies = new List<EnemyIdentifier>();
        // Black holes don't explode. This one does. Science is a suggestion.
        public void Explode()
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }

        // Who's the closest snack?
        public bool GetEnemy(Vector3 pos, out EnemyIdentifier ret)
        {
            List<EnemyIdentifier> toRemove = new List<EnemyIdentifier>();
            List<EnemyIdentifier> activeEnemies = EnemyTracker.Instance.GetCurrentEnemies();
            if (activeEnemies != null && activeEnemies.Count > 0) 
            {
                if (activeEnemies.Count <= enemies.Count) { ret = null; return false; }
                foreach (EnemyIdentifier enemy in activeEnemies) if (enemy.dead || enemies.Contains(enemy) || enemy.blessed) toRemove.Add(enemy);
                foreach (EnemyIdentifier enemy in toRemove) activeEnemies.Remove(enemy);
                int index = 0;
                EnemyIdentifier eid = activeEnemies[index];
                if(eid == null)
                    while (eid == null && index < activeEnemies.Count) { index++; eid = activeEnemies[index]; }
                float prevDist = 99999999;
                List<EnemyType> classBlacklist = new List<EnemyType>()
                {
                    EnemyType.Idol,
                    EnemyType.Wicked,
                    EnemyType.Deathcatcher,
                };
                bool choseBoss = false;
                foreach (EnemyIdentifier enemy in activeEnemies)
                {
                    if (enemy.isBoss)
                    {
                        if (!classBlacklist.Contains(enemy.enemyType))
                            if (Vector3.Distance(enemy.transform.position, transform.position) < prevDist)
                            {
                                prevDist = Vector3.Distance(enemy.transform.position, transform.position);
                                eid = enemy;
                                choseBoss = true;
                            }
                    }
                }
                bool choseNonPuppet = false;
                if (!choseBoss)
                {
                    foreach (EnemyIdentifier enemy in activeEnemies)
                    {
                        if (!enemy.puppet)
                        {
                            if (!classBlacklist.Contains(enemy.enemyType))
                                if (Vector3.Distance(enemy.transform.position, transform.position) < prevDist)
                                {
                                    prevDist = Vector3.Distance(enemy.transform.position, transform.position);
                                    eid = enemy;
                                    choseNonPuppet = true;
                                }
                        }
                    }
                }
                if (!choseNonPuppet && !choseBoss)
                {
                    foreach (EnemyIdentifier enemy in activeEnemies)
                    {
                        if (!classBlacklist.Contains(enemy.enemyType))
                            if (Vector3.Distance(enemy.transform.position, transform.position) < prevDist)
                            {
                                prevDist = Vector3.Distance(enemy.transform.position, transform.position);
                                eid = enemy;
                            }
                    }
                }
                ret = eid;
                return true;
            }
            ret = null;
            return false;
        }

        // Black holes looking for other black holes. Dating app for the void.
        public bool GetNearBH(Vector3 pos, out BlackHole bh)
        {
            foreach (BlackHole hole in curHoles)
            {
                if (!hole.relayed && hole != this)
                {
                    bh = hole;
                    return true;
                }
            }
            bh = null;
            return false;
        }
    }
}
