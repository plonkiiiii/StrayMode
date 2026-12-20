// Player Streetcleaner beam. Yes, YOU get to be the flamethrower guy now.
using UnityEngine;

namespace Straymode
{
    // Behold, a class.
    public class PlySCBeam : MonoBehaviour
    {
        private GameObject hitParticle;

        // Boot sequence engaged.
        private void Start()
        {
            hitParticle = new GameObject();
        }
        // Called once per frame. Unity said so (it's in the template).
        private void Update()
        {
            this.hitPosition = base.transform.position + base.transform.forward * 100f;
            Vector3 forward = base.transform.forward * -1f;
            LayerMask mask = LayerMaskDefaults.Get(LMD.EnemiesAndEnvironment);
            RaycastHit raycastHit;
            if (Physics.Raycast(base.transform.position, base.transform.forward, out raycastHit, 100, mask, QueryTriggerInteraction.Ignore))
            {
                this.hitPosition = raycastHit.point;
                forward = raycastHit.normal;
            }

            hitParticle.transform.position = this.hitPosition;
            hitParticle.transform.forward = forward;
            hitRotation = hitParticle.transform.rotation;
        }

        // Token: 0x0400020B RID: 523
        public bool active = true;

        // Token: 0x04000210 RID: 528
        public Vector3 hitPosition;
        public Quaternion hitRotation;
    }
}
