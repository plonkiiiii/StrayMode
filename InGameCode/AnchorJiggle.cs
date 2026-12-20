// Jiggle physics. For an anchor. We are so back.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Straymode
{
    // Behold, a class.
    public class AnchorJiggle : MonoBehaviour
    {
        public bool active = true, moveDirector = true;
        public Transform parent, director;
        Vector3 origRot;
        // And so it begins.
        private void Start()
        {
            origRot = transform.localEulerAngles;
        }
        // Jiggle jiggle jiggle. Every frame.
        void Update()
        {
            if (active)
            {
                transform.LookAt(transform.position - director.up, parent.up);
                transform.localRotation = Quaternion.Euler(new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y, 0));
                if (moveDirector)
                    director.rotation = Quaternion.Lerp(director.rotation, Quaternion.identity, 0.1f);
            }
            else
            {
                transform.localRotation = Quaternion.Euler(origRot);
            }
        }
    }
}
