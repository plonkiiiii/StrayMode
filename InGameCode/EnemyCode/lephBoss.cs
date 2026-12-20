// Boss fight bookkeeping. The leph has a manager now. Unionized enemies when.
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Straymode.InGameCode.EnemyCode
{
    // Behold, a class.
    public class lephBoss : MonoBehaviour
    {
        public List<lephHead> heads;

        float timeSpawned;

        // Let there be light.
        public void Start()
        {
            ChallengeManager.Instance.challengeDone = false;
            timeSpawned = Time.time;
            GetComponent<EnemyIdentifier>().onDeath.AddListener(CheckChallenge);
        }

        // Did you do the challenge? I'm not mad, just disappointed.
        public void CheckChallenge()
        {
            if (Time.time < timeSpawned + 60f)
            {
                ChallengeManager.Instance.challengeDone = true;
            }
        }
    }
}
