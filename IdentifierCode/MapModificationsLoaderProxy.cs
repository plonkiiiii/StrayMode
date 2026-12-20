// The middle manager of map mods. Does no work itself, takes all the credit.
using UnityEngine;
using System.Collections.Generic;

namespace Straymode.IdentifierCode
{
    // A class act.
    public class MapModificationsLoaderProxy : MonoSingleton<MapModificationsLoaderProxy>
    {
        public Dictionary<string, GameObject> modifications = new Dictionary<string, GameObject>();

        // Rise and shine.
        public void Awake()
        {
            MainCode.RunActualLevelReplacement();
        }

        // Go fetch the map mod, boy! Good proxy.
        public static GameObject GetMod(string name)
        {
            return Instance.transform.Find(name + (name.Contains(" Mods")?"":" Mods")).gameObject;
        }
    }
}
