// There can be only one. (Highlander reference, ages us all.)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Straymode.InGameCode
{
    // Behold, a class.
    public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
    {
        private static T instance;

        // Five more minutes... no? Fine.
        void Awake()
        {
            if (instance != null)
                Destroy(this);
            else
                instance = (T)this;
        }
        void OnEnable() => Awake();
    }

    // Pop-up! Like a toaster, but with UI.
    public class Popup : MonoBehaviour
    {
        // Lights on.
        void OnEnable()
        {
            if (FindObjectOfType<Popup>() != null) Destroy(this.gameObject);
        }
    }
}
