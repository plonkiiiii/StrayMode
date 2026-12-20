using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Straymode
{
    public class AnchorJiggle : MonoBehaviour
    {
        public bool active = true, moveDirector = true;
        public Transform parent, director;
        Vector3 origRot;
        private void Start()
        {
            origRot = transform.localEulerAngles;
        }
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
