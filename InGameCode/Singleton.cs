using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Straymode.InGameCode
{
    public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
    {
        private static T instance;

        void Awake()
        {
            if (instance != null)
                Destroy(this);
            else
                instance = (T)this;
        }
        void OnEnable() => Awake();
    }

    public class Popup : MonoBehaviour
    {
        void OnEnable()
        {
            if (FindObjectOfType<Popup>() != null) Destroy(this.gameObject);
        }
    }
}
