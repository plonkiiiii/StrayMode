using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Straymode.InGameCode.EnemyCode
{
    public class lephAnimProxy : MonoBehaviour
    {
        public lephHead head;

        public GameObject parryFlash, unParryFlash;

        public void StartPuke()
        {
            head.StartPuking();
        }

        public void StopPuke()
        {
            head.puking = false;
        }

        public void ThrowProjectile(int proj)
        {
            head.FireProjectile(proj);
        }

        public void PrepareThrow(int proj)
        {
            head.PrepareFire(proj);
        }

        public void ParriableFlash()
        {
            Instantiate(parryFlash, transform.position, transform.rotation);
        }

        public void UnParriableFlash()
        {
            Instantiate(unParryFlash, transform.position, transform.rotation);
        }

        public void StopAttacking()
        {
            head.StopAttacking();
        }
    }
}
