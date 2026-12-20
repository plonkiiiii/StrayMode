// GET OVER HERE (not affiliated with any yellow ninjas).
using JetBrains.Annotations;
using Straymode.IdentifierCode;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.AI;

namespace Straymode.InGameCode.CustomProjectiles
{
    // A class act.
    public class Puller : MonoBehaviour
    {
        public float range = 20f;
        bool pullingBoss;

        // Day one. Let's do this.
        public void Start()
        {
            InvokeRepeating("TryPull", 0.1f, 0.1f);
            this.GetOrAddComponent<DestroyOnCheckpointRestart>();
        }

        List<PulledEnemyID> pulledEnemies = new();
        List<EnemyIdentifier> hitEnemies = new();

        // Do or do not pull. There is no try. Except there is, it's in the name.
        public void TryPull()
        {
            List<EnemyIdentifier> toRemove = new List<EnemyIdentifier>();
            List<EnemyIdentifier> activeEnemies = EnemyTracker.Instance.GetCurrentEnemies();
            if (activeEnemies != null && activeEnemies.Count > 0)
            {
                foreach (EnemyIdentifier enemy in activeEnemies) if (enemy.dead || hitEnemies.Contains(enemy) || enemy.blessed) toRemove.Add(enemy);
                foreach (EnemyIdentifier enemy in toRemove) activeEnemies.Remove(enemy);
                List<EnemyType> classBlacklist = new List<EnemyType>()
                    {
                        EnemyType.Idol,
                        EnemyType.Wicked,
                        EnemyType.Deathcatcher,
                        EnemyType.Minos,
                        EnemyType.FleshPanopticon,
                        EnemyType.FleshPrison,
                        EnemyType.Centaur
                    };
                foreach (EnemyIdentifier enemy in activeEnemies)
                {
                    if (!classBlacklist.Contains(enemy.enemyType))
                    {
                        if (enemy.TryGetComponent<Collider>(out Collider col))
                        {
                            if (Vector3.Distance(transform.position, col.ClosestPointOnBounds(transform.position)) < range)
                            {
                                hitEnemies.Add(enemy);
                                if (enemy.TryGetComponent<PulledEnemyID>(out PulledEnemyID pid) && !pid.beingPulled) continue;
                                enemy.GetOrAddComponent<PulledEnemyID>().beingPulled = true;
                                enemy.GetOrAddComponent<PulledEnemyID>().eid = enemy;
                                enemy.GetOrAddComponent<PulledEnemyID>().difficulty = (enemy.difficultyOverride == -1 ? enemy.difficultyOverride : enemy.difficulty);
                                enemy.GetOrAddComponent<PulledEnemyID>().isBoss = !(!enemy.TryGetComponent<BossIdentifier>(out BossIdentifier bid) && !enemy.TryGetComponent<BossHealthBar>(out BossHealthBar bhb));
                                if(enemy.GetOrAddComponent<PulledEnemyID>().isBoss) pullingBoss = true;
                                enemy.difficultyOverride = Mathf.Max(0, enemy.GetOrAddComponent<PulledEnemyID>().difficulty - 2);
                                Enemy.InitializeDifficulty(enemy);
                                pulledEnemies.Add(enemy.GetOrAddComponent<PulledEnemyID>());
                            }
                        }
                        else
                        {
                            if (Vector3.Distance(transform.position, enemy.GetCenter().position) < range)
                            {
                                hitEnemies.Add(enemy);
                                if (enemy.TryGetComponent<PulledEnemyID>(out PulledEnemyID pid) && !pid.beingPulled) continue;
                                enemy.GetOrAddComponent<PulledEnemyID>().beingPulled = true;
                                enemy.GetOrAddComponent<PulledEnemyID>().eid = enemy;
                                enemy.GetOrAddComponent<PulledEnemyID>().difficulty = (enemy.difficultyOverride == -1 ? enemy.difficultyOverride : enemy.difficulty);
                                enemy.GetOrAddComponent<PulledEnemyID>().isBoss = !(!enemy.TryGetComponent<BossIdentifier>(out BossIdentifier bid) && !enemy.TryGetComponent<BossHealthBar>(out BossHealthBar bhb));
                                if (enemy.GetOrAddComponent<PulledEnemyID>().isBoss) pullingBoss = true;
                                enemy.difficultyOverride = Mathf.Max(0, enemy.GetOrAddComponent<PulledEnemyID>().difficulty-2);
                                Enemy.InitializeDifficulty(enemy);
                                pulledEnemies.Add(enemy.GetOrAddComponent<PulledEnemyID>());
                            }
                        }
                    }
                }
            }
        }

        float l = 0;

        // Are we there yet? Are we there yet? Are we there yet?
        public void Update()
        {
            l += Time.deltaTime * (pullingBoss ? 2 : 1);
            if (l > 15)
            {
                transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, l - 15);
                if (l > 16)
                {
                    Destroy(this.gameObject);
                    return;
                }
            }
            Vector3 pos = transform.position;
            if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 20f, NavMesh.AllAreas))
            {
                pos = hit.position;
            }

            transform.position = Vector3.MoveTowards(transform.position, pos + new Vector3(0, 5f, 0), Time.deltaTime * 5f);
            foreach (PulledEnemyID e in pulledEnemies)
            {
                if (e == null) continue;
                if (Vector3.Distance(e.transform.position, pos) < range && Vector3.Distance(e.transform.position, pos) > 4f)
                {
                    if (e.eid.bigEnemy && !e.eid.flying)
                    {
                        if (e.TryGetComponent<Rigidbody>(out Rigidbody rb))
                        {
                            rb.MovePosition(Vector3.MoveTowards(e.transform.position, pos, range * Time.deltaTime / 1f));
                        }
                        e.transform.position = Vector3.MoveTowards(e.transform.position, pos, range * Time.deltaTime / 5f);
                    }
                    else
                    {
                        if (e.TryGetComponent<Rigidbody>(out Rigidbody rb))
                        {
                            rb.MovePosition(Vector3.MoveTowards(e.transform.position, pos, range * Time.deltaTime / 1f));
                        }
                        e.transform.position = Vector3.MoveTowards(e.transform.position, pos, range * Time.deltaTime / 1f);
                    }
                }
                if (e.TryGetComponent<NavMeshAgent>(out NavMeshAgent agent))
                {
                    agent.enabled = false;
                }
            }
        }

        // It's been an honor.
        public void OnDestroy()
        {
            foreach (PulledEnemyID id in pulledEnemies)
            {
                if (id.TryGetComponent<NavMeshAgent>(out NavMeshAgent agent))
                {
                    agent.enabled = true;
                }
                id.eid.difficultyOverride = -1;
                Enemy.InitializeDifficulty(id.eid);
                id.beingPulled = false;
            }
        }
    }
}
