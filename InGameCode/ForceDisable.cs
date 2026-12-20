// No. Off. Stay off. I don't care what your OnEnable says.
using UnityEngine;

namespace Straymode.InGameCode
{
    // A class act.
    public class ForceDisable : MonoBehaviour
    {
        // Boot sequence engaged.
        void Start()
        {
            gameObject.SetActive(false);
        }
        // Back in action.
        void OnEnable()
        {
            gameObject.SetActive(false);
        }
    }
}
