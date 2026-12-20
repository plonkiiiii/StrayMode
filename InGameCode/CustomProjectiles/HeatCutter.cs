// Hot knife, meet butter. The butter is a Stalker.
using System.Collections.Generic;
using System.Threading.Tasks;
using ULTRAKILL.Portal;
using UnityEngine;
using static Straymode.MainCode;

namespace Straymode.InGameCode.CustomProjectiles
{
    // Class is in session.
    public class HeatCutter : MonoBehaviour
    {
        public LineRenderer baseRend;
        public GameObject sourceWeapon;
        public float damage;
        public string hitter;
        public float damageLossPerEnemy;
        public float speed;

        // Toasty.
        public static async void BurnEnemy(EnemyIdentifier eid, float fuel, float oil = 1f)
        {
            bool flag = false;
            foreach (Flammable flm in eid.flammables)
            {
                if (!flm.burning && !flm.fuelOnly)
                { flm.Burn(fuel, true); flag = true; }
            }
            if (flag) return;
            if(!eid.isGasolined)
                OilEnemy(eid, oil, true);
            await Task.Yield();
            await Task.Yield();
            eid.StartBurning(fuel);
            eid.TryIgniteGasoline();
        }

        // Step 1: oil. Step 2: fire. Step 3: profit.
        public static void OilEnemy(EnemyIdentifier eid, float fuel, bool additive = false)
        {
            if(additive) { eid.AddFlammable(fuel); return; }
            eid.AddFlammable(0);
            float averageFuel = GetAvgFuel(eid);
            if (averageFuel < fuel)
            {
                eid.AddFlammable(fuel - averageFuel);
            }
        }

        // How much fuel do we have? Better check before the road trip.
        public static float GetAvgFuel(EnemyIdentifier eid)
        {
            List<float> fuels = new();
            foreach (Flammable flm in eid.flammables)
            {
                if(flm.fuelOnly)
                    fuels.Add(flm.fuel);
            }
            float averageFuel = 0;
            foreach (float f in fuels)
            {
                averageFuel += f;
            }
            averageFuel /= (float)fuels.Count;
            return averageFuel;
        }

        /// <summary>
        /// Finds all intersecting edges of a mesh with a cut plane
        /// </summary>
        /// <param name="tris">An array of triangle indicies</param>
        /// <param name="verts">An array of vertex positions</param>
        /// <param name="cutPoint">The cutting plane's position, make sure all corrdinates are in the same space (world space or local space)</param>
        /// <param name="cutNormal">The cutting plane's normal direction</param>
        /// <returns>A list of intersection positions</returns>
        // Actual geometry. In a mod. A math teacher somewhere just smiled.
        private List<Vector3> EdgePlaneIntersection(int[] tris, Vector3[] verts, Vector3 cutPoint, Vector3 cutNormal)
        {
            List<Vector3> hitPoints = new();
            HashSet<(int, int)> seenEdges = new(); // 2 triangle indicies make an edge, used for dedupe

            for (int i = 0; i < tris.Length; i += 3)
            {
                int a = tris[i], b = tris[i + 1], c = tris[i + 2]; // tri index 1 to 3
                (int, int)[] edges = { (a, b), (b, c), (c, a) }; // edges, you could replace `in edges` with `in new (int,int)[] { (a, b), (b, c), (c, a) }` but its ugly

                foreach (var (idx1, idx2) in edges) // go through each edge (var name is index1 and index2)
                {
                    (int, int) edge = idx1 < idx2 ? (idx1, idx2) : (idx2, idx1); // Used so (68, 5) is the same key regardless of order (so (5, 68) is also the same edge)

                    if (seenEdges.Add(edge)) // Don't eval the same edge twice
                    {
                        Vector3? hit = EdgePlaneHit(verts[idx1], verts[idx2], cutPoint, cutNormal); // Get the position of an edge plane intersection, EdgePlaneHit returns null if there isn't a hit
                        if (hit.HasValue)
                            hitPoints.Add(hit.Value);
                    }
                }
            }

            return hitPoints;
        }

        /// <summary>
        /// See if an Edge is hit by a Plane
        /// </summary>
        /// <param name="a">Edge 1 position</param>
        /// <param name="b">Edge 2 position</param>
        /// <param name="planePoint">The plane position</param>
        /// <param name="cutNormal">The plane normal</param>
        /// <returns>Potential hit position</returns>
        public static Vector3? EdgePlaneHit(Vector3 a, Vector3 b, Vector3 planePoint, Vector3 cutNormal)
        {
            float sDistA = Vector3.Dot(a - planePoint, cutNormal); // A SD(f YIPPEEE) of the edge position from the plane
            float sDistB = Vector3.Dot(b - planePoint, cutNormal);
            if (sDistA * sDistB >= 0f) // If both edges are on the same side then its a miss
                return null;
            float t = sDistA / (sDistA - sDistB); // lerp fract
            return Vector3.Lerp(a, b, t);
        }

        Rigidbody rb
        {
            get
            {
                if(!_rb) _rb = GetComponent<Rigidbody>();
                return _rb;
            }
        }
        Rigidbody _rb;

        Collider col
        {
            get
            {
                if (!_col) _col = GetComponent<Collider>();
                return _col;
            }
        }
        Collider _col;


        // Let there be light.
        public void Start()
        {
            SimplePortalTraveler s = this.GetOrAddComponent<SimplePortalTraveler>();
            s.rb = rb;
            s.SetType(PortalTravellerType.PLAYER_PROJECTILE);
        }

        // Physics o'clock.
        public void FixedUpdate()
        {
            rb.velocity = transform.forward * speed;

            for (int i = 0; i < 10; i++)
            {
                if (Physics.Raycast(transform.position + transform.right * 5 - transform.right * i, transform.forward, out RaycastHit other, 3f, LayerMaskDefaults.Get(LMD.Environment)))
                {
                    if (other.transform.gameObject.TryGetComponent<MeshFilter>(out MeshFilter mf))
                    {
                        if (!hitFilters.Contains(mf))
                        {
                            Mesh mesh = null;
                            if (mf.TryGetComponent<PreservedOriginalMesh>(out PreservedOriginalMesh pom)) mesh = pom.mesh;
                            if (!mesh && mf.TryGetComponent<MeshCollider>(out MeshCollider mcol)) mesh = mcol.sharedMesh;
                            if (!mesh) mesh = mf.mesh;
                            mesh = Instantiate(mesh);
                            mesh.UploadMeshData(false);
                            int[] tris = mesh.triangles;
                            Vector3[] verts = mesh.vertices;
                            Destroy(mesh);
                            List<Vector3> hitPoints = EdgePlaneIntersection(tris, verts, mf.transform.InverseTransformPoint(transform.position), mf.transform.InverseTransformDirection(transform.up));
                            List<Vector3> linePoints = new();
                            foreach (Vector3 v in hitPoints)
                            {
                                Vector3 realPos = mf.transform.TransformPoint(v);
                                if (Vector3.Distance(Vector3.ProjectOnPlane(realPos, transform.forward), Vector3.ProjectOnPlane(transform.position, transform.forward)) < col.bounds.extents.magnitude && transform.InverseTransformPoint(realPos).z > 0)
                                {
                                    linePoints.Add(realPos + other.normal);
                                }
                            }
                            LineRenderer rend = Instantiate(baseRend, Vector3.zero, Quaternion.identity, null);
                            rend.gameObject.SetActive(true);
                            rend.numPositions = linePoints.Count;
                            rend.SetPositions(linePoints.ToArray());
                            rend.transform.parent = mf.transform;
                            hitFilters.Add(mf);
                        }
                    }
                }
            }
        }

        List<MeshFilter> hitFilters = new();

        List<EnemyIdentifier> hitEnemies = new();

        bool hasHitProjectile;

        // Something touched me. Ew.
        public void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<Projectile>(out Projectile projectile)) 
            {
                GameObject gameObject2 = Instantiate<GameObject>((!this.hasHitProjectile) ? MonoSingleton<DefaultReferenceManager>.Instance.superExplosion : projectile.explosionEffect, projectile.transform.position, Quaternion.identity);
                if (!gameObject2.activeSelf)
                {
                    gameObject2.SetActive(true);
                }
                gameObject2.transform.SetParent(base.transform.parent, true);
                Destroy(projectile.gameObject);
                hasHitProjectile = true;
            }
            if (other.TryGetComponent<Glass>(out Glass glass)) glass.Shatter();
            if (other.TryGetComponent<Breakable>(out Breakable brk) && !brk.unbreakable && !brk.precisionOnly && !brk.specialCaseOnly) brk.ForceBreak();
            EnemyIdentifier eid = null;
            EnemyIdentifierIdentifier eidid = null;
            if (!other.TryGetComponent<EnemyIdentifier>(out eid))
            {
                if (other.TryGetComponent<EnemyIdentifierIdentifier>(out eidid))
                {
                    eid = eidid.eid;
                }
            }
            if (eid != null && !hitEnemies.Contains(eid))
            {
                bool explodedEnemy = false;
                if (((eid.flammables != null && eid.flammables.Count > 0) || eid.isGasolined) && transform.localScale.x > 0.95f)
                {
                    bool flag = eid.isGasolined;
                    if(!flag)
                        foreach (Flammable f in eid.flammables) { if (f.burning) { flag = true; break; } }
                    if (flag)
                    {
                        GameObject exp = Instantiate(DefaultReferenceManager.Instance.explosion, transform.position, transform.rotation, transform.parent);
                        exp.SetActive(true);
                        foreach(Explosion e in exp.GetComponentsInChildren<Explosion>())
                        {
                            e.sourceWeapon = this.sourceWeapon;
                        }
                    }
                }
                if (!eid.hitterWeapons.Contains("strayswordhb")) eid.hitterWeapons.Add("strayswordhb");
                eid.hitter = "strayswordhb";
                eid.DeliverDamage(eidid ? eidid.gameObject : eid.gameObject, transform.forward * 1000f, eidid ? eidid.transform.position : eid.GetCenter().position,
                    damage * (explodedEnemy ? 0f : 1f), false, 0, sourceWeapon, false, false);
                if (eid.TryGetComponent<Zombie>(out Zombie zomb))
                {
                    if (!eid.dead)
                        eid.DeliverDamage(eid.gameObject, Vector3.zero, eid.transform.position, eid.health * 10, false);
                    zomb.ChestExplosion(true, false);
                }
                for (int i = 0; i < 3; i++)
                {
                    GameObject blood = Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Head.prefab"),
                        transform.position + new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f),
                        Random.Range(-2f, 2f)),
                        transform.rotation,
                        eid.GetGoreZone() ? eid.GetGoreZone().transform : null);
                    blood.SetActive(true);
                    blood.GetComponent<Bloodsplatter>().hpAmount = 20;
                }
                hitEnemies.Add(eid);
                BurnEnemy(eid, 10f, 4f);
            }
            if (eid == null && eidid == null && other.TryGetComponent<Flammable>(out Flammable flm) && !flm.wet && !flm.enemyOnly) flm.Burn(10, true);
        }
    }
}
