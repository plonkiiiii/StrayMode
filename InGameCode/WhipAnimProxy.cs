using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Straymode.InGameCode
{
    public class WhipAnimProxy : MonoBehaviour
    {
        public void CatchDone()
        {
            HookArm.instance.CatchOver();
        }
        public void OnDisable()
        {
            HookArm.instance.CatchOver();
            transform.Find("Armature/Bone/Bone.001/Bone.002").localPosition = new Vector3(-0.00194f, 0.00665f, -0.00026f);
            transform.Find("Armature/Bone/Bone.001/Bone.002").localRotation = Quaternion.Euler(0,-90,0);
        }
    }
}