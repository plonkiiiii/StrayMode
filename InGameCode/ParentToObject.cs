// Finds this object a parent. Adoption agency simulator.
using UnityEngine;
using static Straymode.MainCode;

namespace Straymode.InGameCode
{
    // Class is in session.
    public class ParentToObject : MonoBehaviour
    {
        public string root, children;
        public bool useCN = false;
        public int child = 0;
        public bool disableOriginal = false;
        public string ogRoot, ogChildren;
        public bool ogUseCN = false;
        public int ogChild = 0;
        // Start is called before the first frame update
        // We're live!
        void Start()
        {
            if (disableOriginal)
                FindObjectEvenIfDisabled(ogRoot, ogChildren, ogChild, ogUseCN).AddComponent<ForceDisable>();
            transform.parent = FindObjectEvenIfDisabled(root, children, child, useCN).transform;
        }
    }
}
