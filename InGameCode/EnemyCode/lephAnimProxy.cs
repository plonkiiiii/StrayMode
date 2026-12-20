// Puke, throw, flash, repeat. The leph's whole personality in one file.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Straymode.InGameCode.EnemyCode
{
    // A class act.
    public class lephAnimProxy : MonoBehaviour
    {
        public lephHead head;

        public GameObject parryFlash, unParryFlash;

        // Here it comes.
        public void StartPuke()
        {
            head.StartPuking();
        }

        // Okay, done now. Someone get a mop.
        public void StopPuke()
        {
            head.puking = false;
        }

        // Yeet.
        public void ThrowProjectile(int proj)
        {
            head.FireProjectile(proj);
        }

        // Pre-yeet stretching.
        public void PrepareThrow(int proj)
        {
            head.PrepareFire(proj);
        }

        // Blue flash = PUNCH IT.
        public void ParriableFlash()
        {
            Instantiate(parryFlash, transform.position, transform.rotation);
        }

        // Orange flash = do NOT punch it. Run.
        public void UnParriableFlash()
        {
            Instantiate(unParryFlash, transform.position, transform.rotation);
        }

        // Ceasefire. Truce. For now.
        public void StopAttacking()
        {
            head.StopAttacking();
        }
    }
}
