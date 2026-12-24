using System;
using System.Collections.Generic;
using System.Text;
using ULTRAKILL.Cheats;
using UnityEngine;
using static Straymode.MainCode;

namespace Straymode.InGameCode.CustomProjectiles
{
    public class SickleMagnet : MonoBehaviour
    {
        public int maxWeight;
        int weight;
        public float lifetime = 25f;
        public AnimationCurve decayByWeight = AnimationCurve.EaseInOut(0, 1, 20, 5);
        public float catchRange = 7.5f;
        public GameObject beep, breakParticle, hitParticle;
        bool embedded = false;

        int environmentMask, hitMask;

        Rigidbody rb;

        Collider col;

        List<StrayProjectile> caught = new();

        bool canBeep = true;

        public static SickleMagnet curMagnet;

        public void Start()
        {
            this.environmentMask = LayerMaskDefaults.Get(LMD.Environment);
            this.hitMask = LayerMaskDefaults.Get(LMD.EnemiesAndEnvironment);

            rb = GetComponent<Rigidbody>();
            col = rb.GetComponent<Collider>();

            if (curMagnet != null)
                curMagnet.lifetime = 0;
            curMagnet = this;

            InvokeRepeating("ReflectCaught", 1f, 1f);
        }

        public void ReflectCaught()
        {
            foreach (StrayProjectile proj in caught)
            {
                if (!proj) continue;
                proj.transform.forward = -(proj.transform.position - transform.position).normalized;
                proj.transform.position = transform.position + (proj.transform.position - transform.position).normalized * (catchRange-0.5f);
            }
        }

        public void FixedUpdate()
        {
            if (!embedded)
            {
                transform.forward = rb.velocity.normalized;
                if (Physics.Raycast(transform.position, rb.velocity.normalized, out RaycastHit hit, col.bounds.extents.magnitude, this.environmentMask))
                {
                    embedded = true;
                    transform.forward = Vector3.Lerp(transform.forward, -hit.normal, 0.5f);
                    transform.position = hit.point + hit.normal * col.bounds.extents.magnitude / 2f;
                    rb.isKinematic = true;
                    transform.parent = hit.transform;
                    GameObject part = Instantiate(hitParticle, hit.point, Quaternion.identity);
                    part.transform.up = hit.normal;
                }
                if (Physics.Raycast(transform.position, rb.velocity.normalized, out RaycastHit hit1, col.bounds.extents.magnitude, this.hitMask))
                {
                    EnemyIdentifier eid = null;
                    EnemyIdentifierIdentifier eidid = null;
                    if (hit1.transform.TryGetComponent<EnemyIdentifierIdentifier>(out eidid))
                    {
                        eid = eidid.eid;
                    }
                    else
                    {
                        if (hit1.transform.TryGetComponent<EnemyIdentifier>(out eid))
                        {
                            eidid = eid.GetComponentInChildren<EnemyIdentifierIdentifier>();
                        }
                    }
                    if (eid == null) return;
                    
                    embedded = true;
                    transform.forward = Vector3.Lerp(transform.forward, -hit1.normal, 0.5f);
                    transform.position = hit1.point + hit1.normal * col.bounds.extents.magnitude / 2f;
                    rb.isKinematic = true;
                    transform.parent = eidid.transform;
                    GameObject part = Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Head.prefab"), hit1.point, Quaternion.identity);
                    part.transform.up = hit1.normal;
                    part.SetActive(true);
                    lifetime *= 0.5f;
                    CancelInvoke("ReflectCaught");
                }
            }
            else
            {
                lifetime -= Time.fixedDeltaTime * decayByWeight.Evaluate(Mathf.Min(caught.Count, decayByWeight.keys[decayByWeight.keys.Length-1].time));
                if (NoWeaponCooldown.NoCooldown && lifetime < 1)
                {
                    lifetime = 2;
                }
                if(!canBeep)
                    canBeep = lifetime % 1 > 0.5f;
                if(canBeep && lifetime % 1 <= 0.5f)
                {
                    canBeep = false;
                    Instantiate(beep, transform.Find("Beep").position, transform.rotation);
                }
                foreach (StrayProjectile proj in StrayProjectile.magnetables)
                {
                    if (!proj) continue;
                    if (proj.isMagneted) continue;
                    if (caught.Contains(proj)) continue;
                    if (Vector3.Distance(proj.transform.position, transform.position) <= catchRange)
                    {
                        proj.isMagneted = true;
                        caught.Add(proj);
                        if (proj.TryGetComponent<SphereCollider>(out SphereCollider scol)) scol.radius *= 2;
                        proj.damage *= 0.67f;
                    }
                }
                foreach (StrayProjectile proj in caught)
                {
                    if (!proj) continue;
                    if (Vector3.Distance(proj.transform.position, transform.position) > catchRange)
                    {
                        proj.transform.forward = Vector3.ProjectOnPlane(proj.transform.forward, (proj.transform.position - transform.position).normalized);
                        proj.transform.position = transform.position + (proj.transform.position - transform.position).normalized * catchRange;
                    }
                    if (Mathf.Abs(proj.transform.position.y - transform.position.y) > catchRange*0.33f)
                    {
                        proj.transform.position = new(proj.transform.position.x, transform.position.y + (proj.transform.position.y > transform.position.y ? catchRange * 0.33f : -catchRange * 0.33f), proj.transform.position.z);
                        proj.transform.forward = new(proj.transform.forward.x, 0f, proj.transform.forward.z);
                    }
                }
                if (lifetime <= 0) {
                    Destroy(this.gameObject);
                }
            }
        }
        public void OnDestroy()
        {
            Instantiate(breakParticle, transform.position, transform.rotation);
            CancelInvoke("ReflectCaught");
            foreach (StrayProjectile proj in caught)
            {
                if (!proj) continue;
                proj.isMagneted = false;
            }
        }
    }
}
