// Spawns Streetcleaners. Nobody asked for more Streetcleaners. Here they are anyway.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Straymode.InGameCode.EnemyCode
{
    // Class is in session.
    public class StreetcleanerSpawnerProxy : MonoBehaviour
    {

        public GameObject prefab, spawnOnDeath, activateOnLand;
        public List<GameObject> activateOnDeath;
        public Transform escapeTarget;
        GameObject instance;

        // Hello again.
        public void OnEnable()
        {
            if (!instance)
            {
                instance = Instantiate(prefab, transform.position, transform.rotation, transform.parent);
                V2 v2 = instance.GetComponent<V2>();
                v2.escapeTarget = escapeTarget;
                v2.spawnOnDeath = spawnOnDeath;
                AnimationEventToUltrakillEvent aetue = null;
                if (instance.GetComponentInChildren<AnimationEventToUltrakillEvent>() != null) aetue = instance.GetComponentInChildren<AnimationEventToUltrakillEvent>();
                if (aetue) aetue.onEvent.toActivateObjects = new GameObject[] { activateOnLand };
                if(activateOnDeath != null && activateOnDeath.Count > 0)
                {
                    v2.GetComponent<EnemyIdentifier>().activateOnDeath = activateOnDeath.ToArray();
                }
            }
            else
            {
                instance.SetActive(true);
            }
        }
        // Brb.
        public void OnDisable()
        {
            if (instance) instance.SetActive(false);
        }
    }
}
