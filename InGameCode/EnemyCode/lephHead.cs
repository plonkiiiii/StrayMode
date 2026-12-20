// A floating head that pukes on you. Peak game design, no notes.
using System.Collections.Generic;
using System.Linq;
using ULTRAKILL.Cheats;
using UnityEngine;

namespace Straymode.InGameCode.EnemyCode
{
    // Class is in session.
    public class lephHead : MonoBehaviour
    {
        public lephBoss boss;
        public List<lephHead> neighbors;

        public EnemyIdentifier eid;

        public float speed, rotSpeed, distanceToKeep, height;
        public Vector2 maxRotations = new Vector2(-90, 90);
        public Transform ikTarget, center, headFollower;

        public int variant = 1;

        public GameObject projectileToFire;

        public GameObject[] projectiles;
        public ParticleSystem[] fireParticles, prepFireParticles;
        public AudioClip[] fireSounds, prepFireSounds;

        public Animator anim;

        [HideInInspector] public Vector3 currentDirection = new Vector3(1, 0, 0);
        [HideInInspector] public Transform director;

        [HideInInspector] public bool avoiding;

        Vector3 targeterPosition;

        float r;
        public bool boinged;

        float at, at2;
        public Vector2 attackTime;
        [HideInInspector] public bool attacking;
        public bool canOverlapAttacks, dontBlockAttacks;

        public int difficulty;

        [HideInInspector] public bool puking = false;

        public AudioSource src;

        public AudioClip attackSnd;

        int n = 0;

        public GameObject explodeParticle;

        public GameObject rigRoot;

        List<EnemyIdentifierIdentifier> eidids;

        int exploded = 0;

        // Day one. Let's do this.
        void Start()
        {
            director = new GameObject("lephHeadDirector").transform;
            director.parent = center;
            director.localPosition = Vector3.zero;
            director.localRotation = Quaternion.identity;
            director.gameObject.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideAndDontSave | HideFlags.HideInInspector | HideFlags.DontSaveInEditor;
            targeterPosition = center.position - Vector3.up * height;
            at = 3f;
            at2 = 3f;
            if (eid != null)
            {
                difficulty = eid.difficulty;
            }
            switch (difficulty)
            {
                case 0:
                    anim.speed = 0.5f;
                    break;
                case 1:
                    anim.speed = 0.75f;
                    break;
                case 2:
                    anim.speed = 1f;
                    break;
                case 3:
                    anim.speed = 1.25f;
                    break;
                case 4:
                    anim.speed = 1.5f;
                    canOverlapAttacks = true;
                    dontBlockAttacks = true;
                    break;
            }
            currentDirection = -Vector3.forward;
            transform.position = center.position + Vector3.up * height + currentDirection * distanceToKeep;
            headFollower.transform.position = transform.position;
            rigRoot.transform.localPosition = Vector3.zero;
            rigRoot.SetActive(true);
        }
        bool dying = false;
        // Tick tock.
        void Update()
        {
            if (eid.health <= 0)
            {
                if (!dying) { anim.SetFloat("DieSpeed", UnityEngine.Random.Range(0.85f, 1.15f)); anim.SetTrigger("Die"); dying = true; }
                return;
            }
            if (BlindEnemies.Blind) return;
            if (difficulty != eid.difficulty)
            {
                switch (difficulty)
                {
                    case 0:
                        anim.speed = 0.5f;
                        break;
                    case 1:
                        anim.speed = 0.75f;
                        break;
                    case 2:
                        anim.speed = 0.9f;
                        break;
                    case 3:
                        anim.speed = 1.1f;
                        break;
                    case 4:
                        anim.speed = 1.25f;
                        canOverlapAttacks = true;
                        dontBlockAttacks = true;
                        break;
                }
                difficulty = eid.difficulty;
            }
            currentDirection = director.forward;
            float dist = distanceToKeep;
            bool flag = false;
            bool canAttack = true;
            foreach (lephHead neighbor in neighbors)
            {
                if (neighbor.attacking && !canOverlapAttacks && !neighbor.dontBlockAttacks) canAttack = false;
                if (neighbor.avoiding) continue;
                if (Vector3.Distance(neighbor.transform.position, transform.position) < 5)
                {
                    avoiding = true;
                    flag = true;
                    dist += 5;
                }
            }
            if (!flag)
            {
                avoiding = false;
            }
            if (!attacking)
            {
                transform.position = Vector3.MoveTowards(transform.position, center.position + Vector3.up * height + currentDirection * dist, Time.deltaTime * speed);
                headFollower.transform.position = transform.position;
                headFollower.transform.rotation = Quaternion.Lerp(headFollower.transform.rotation, Quaternion.LookRotation((NewMovement.Instance.cc.transform.position - transform.position + new Vector3(Mathf.Sin(Time.deltaTime * 0.9f) * 3f, Mathf.Sin(Time.deltaTime * 1.1f) * 3f, Mathf.Sin(Time.deltaTime) * 3f)), transform.up) * Quaternion.Euler(-90f, 0, 0), 0.1f);
                ikTarget.transform.position = targeterPosition;
                targeterPosition = Vector3.MoveTowards(targeterPosition, transform.position - Vector3.up * height * 2, Time.deltaTime * speed / 2);
            }

            if (!boinged)
            {
                r += Time.deltaTime * rotSpeed;
                if (r > maxRotations.y) boinged = true;
            }
            else
            {
                r -= Time.deltaTime * rotSpeed;
                if (r < maxRotations.x) boinged = false;

            }

            director.transform.localRotation = Quaternion.Euler(0, r, 0);
            at -= Time.deltaTime;
            if (at <= 0 && canAttack && !attacking)
            {
                attacking = true;
                at = Random.Range(attackTime.x, attackTime.y) / anim.speed;
                src.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
                src.PlayOneShot(attackSnd);
                switch (variant)
                {
                    case 1:
                        anim.SetTrigger("Puke");// + Mathf.RoundToInt(UnityEngine.Random.Range(1f, 2f)));
                        break;
                    case 2:
                        anim.SetTrigger("Throw" + Mathf.RoundToInt(Random.Range(1f, (float)projectiles.Length)));
                        break;
                }
            }

            at2 -= Time.deltaTime;
            if (puking && at2 <= 0)
            {
                switch (difficulty)
                {
                    case 0: at2 = 0.33f; break;
                    case 1: at2 = 0.25f; break;
                    default: at2 = 0.1f; break;
                }
                n++;
                Instantiate(projectileToFire, transform.position, headFollower.transform.rotation * Quaternion.Euler(90f + 9f * n - 18f, 0, 0));
            }
        }

        // Puke incoming. Brace.
        public void StartPuking()
        {
            n = 0;
            puking = true;
        }

        // The head rests. The head has earned it.
        public void StopAttacking()
        {
            attacking = false;
        }

        // Ready...
        public void PrepareFire(int projectile)
        {
            src.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
            src.PlayOneShot(prepFireSounds[projectile]);
            prepFireParticles[projectile].Play();
            prepFireParticles[projectile].transform.rotation = headFollower.transform.rotation;
        }

        // ...FIRE.
        public void FireProjectile(int projectile)
        {
            GameObject proj = Instantiate(projectiles[projectile], transform.position, headFollower.transform.rotation * Quaternion.Euler(90f, 0, 0));
            if (proj.TryGetComponent<ConstantForce>(out ConstantForce cf))
            {
                cf.relativeForce *= anim.speed;
            }
            if (proj.TryGetComponent<Projectile>(out Projectile p))
            {
                p.difficulty = this.difficulty;
            }
            if (proj.TryGetComponent<ProjectileSpread>(out ProjectileSpread ps))
            {
                ps.transform.GetChild(0).GetComponent<Projectile>().difficulty = this.difficulty;
            }
            if (proj.TryGetComponent<Pincer>(out Pincer pinc))
            {
                pinc.difficulty = this.difficulty;
            }
            src.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
            src.PlayOneShot(fireSounds[projectile]);
            fireParticles[projectile].Play();
            fireParticles[projectile].transform.rotation = headFollower.transform.rotation;
        }
    }
}
