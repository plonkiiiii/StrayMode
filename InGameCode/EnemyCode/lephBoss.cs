using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Straymode.InGameCode.EnemyCode
{
    public class lephBoss : MonoBehaviour
    {
        public List<lephHead> heads;

        float timeSpawned;

        public void Start()
        {
            ChallengeManager.Instance.challengeDone = false;
            timeSpawned = Time.time;
            GetComponent<EnemyIdentifier>().onDeath.AddListener(CheckChallenge);
        }

        public void CheckChallenge()
        {
            if (Time.time < timeSpawned + 60f)
            {
                ChallengeManager.Instance.challengeDone = true;
            }
        }
    }
}
