using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Straymode.InGameCode
{
    public class BoneMerge : MonoBehaviour
    {
        Dictionary<string, Transform> source, reference;
        public Transform referenceObject;
        public void CreatePathSource(Transform t, string append = "")
        {
            if (t)
                if (t.childCount > 0)
                    foreach (Transform trans in t)
                    {
                        if (!trans) continue;
                        source.Add(append + trans.name, trans);
                        CreatePathSource(trans, append + "/" + trans.name);
                    }
        }
        public void CreatePathReference(Transform t, string append = "")
        {
            if(t)
                if(t.childCount > 0)
                    foreach (Transform trans in t)
                    {
                        if (!trans) continue;
                        reference.Add(append + trans.name, trans);
                        CreatePathReference(trans, append + "/" + trans.name);
                    }
        }
        public void Parent()
        {
            foreach (KeyValuePair<string, Transform> kvp in source)
            {
                if (reference.ContainsKey(kvp.Key))
                {
                    kvp.Value.parent = reference[kvp.Key];
                    kvp.Value.localPosition = new();
                    kvp.Value.localRotation = new();
                    kvp.Value.localScale = Vector3.one;
                }
            }
        }
        public void Initialize()
        {
            source = new();
            reference = new();
            CreatePathSource(transform, "");
            CreatePathReference(referenceObject, "");
            Parent();
        }
        public void Start()
        {
            if (referenceObject != null) Initialize();
        }
    }
}