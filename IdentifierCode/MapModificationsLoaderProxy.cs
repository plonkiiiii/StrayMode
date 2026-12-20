using UnityEngine;
using System.Collections.Generic;

namespace Straymode.IdentifierCode
{
    public class MapModificationsLoaderProxy : MonoSingleton<MapModificationsLoaderProxy>
    {
        public Dictionary<string, GameObject> modifications = new Dictionary<string, GameObject>();

        public void Awake()
        {
            MainCode.RunActualLevelReplacement();
        }

        public static GameObject GetMod(string name)
        {
            return Instance.transform.Find(name + (name.Contains(" Mods")?"":" Mods")).gameObject;
        }
    }
}
