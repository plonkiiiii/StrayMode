// Whiplash middleman. Catches things so you don't have to.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Straymode.InGameCode
{
    // A class act.
    public class WhipAnimProxy : MonoBehaviour
    {
        // Caught it! Good catch, nice hands.
        public void CatchDone()
        {
            HookArm.instance.CatchOver();
        }
        // Taking a little break.
        public void OnDisable()
        {
            HookArm.instance.CatchOver();
            transform.Find("Armature/Bone/Bone.001/Bone.002").localPosition = new Vector3(-0.00194f, 0.00665f, -0.00026f);
            transform.Find("Armature/Bone/Bone.001/Bone.002").localRotation = Quaternion.Euler(0,-90,0);
        }
    }
}