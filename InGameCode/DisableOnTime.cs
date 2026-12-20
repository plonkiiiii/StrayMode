// A self-destruct timer, but polite. It just turns itself off and leaves quietly.
using Randomness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ULTRAKILL.Cheats;
using UnityEngine;
using UnityEngine.Events;

namespace Straymode.InGameCode
{
    // Class is in session.
    public class DisableOnTime : MonoBehaviour
    {
        // Token: 0x06001246 RID: 4678 RVA: 0x0009D9CC File Offset: 0x0009BBCC
        // Once upon a time...
        private void Start()
        {
            if (!this.useAudioLength)
            {
                base.Invoke("Remove", this.time + UnityEngine.Random.Range(-this.randomizer, this.randomizer));
                return;
            }
            AudioSource component = base.GetComponent<AudioSource>();
            if (!component)
            {
                Debug.LogError("useAudioLength is enabled, but an AudioSource was not found");
                removed = true;
                onRemove.Invoke();
                gameObject.SetActive(false);
                return;
            }
            if (!component.clip)
            {
                Debug.LogError("useAudioLength is enabled without a clip");
                removed = true;
                onRemove.Invoke();
                gameObject.SetActive(false);
                return;
            }
            base.Invoke("Remove", component.clip.length * component.pitch);
        }
        bool removed = false;
        // Token: 0x06001247 RID: 4679 RVA: 0x0009DA64 File Offset: 0x0009BC64
        // Removing self. It was nice knowing you.
        private void Remove()
        {
            if (this.affectedByNoCooldowns && NoWeaponCooldown.NoCooldown)
            {
                base.Invoke("Remove", this.time / 2f + UnityEngine.Random.Range(-this.randomizer, this.randomizer));
                return;
            }
            removed = true;
            onRemove.Invoke();
            gameObject.SetActive(false);
        }

        // It's alive! IT'S ALIVE!
        private void OnEnable()
        {

            if (removed)
            {
                onRemove.Invoke();
                gameObject.SetActive(false);
            }
        }

        // Lights out.
        private void OnDisable()
        {
        }

        // Token: 0x040019D9 RID: 6617
        public bool useAudioLength;

        // Token: 0x040019DA RID: 6618
        public float time;

        // Token: 0x040019DB RID: 6619
        public float randomizer;

        // Token: 0x040019DC RID: 6620
        public bool affectedByNoCooldowns;

        public UnityEvent onRemove = new UnityEvent();
    }
}
