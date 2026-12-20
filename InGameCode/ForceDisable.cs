using UnityEngine;

namespace Straymode.InGameCode
{
    public class ForceDisable : MonoBehaviour
    {
        void Start()
        {
            gameObject.SetActive(false);
        }
        void OnEnable()
        {
            gameObject.SetActive(false);
        }
    }
}
