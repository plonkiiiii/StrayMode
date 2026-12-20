using UnityEngine;

namespace Straymode.InGameCode
{
    public class GetDirtyWithKills : MonoBehaviour
    {
        SkinnedMeshRenderer smr;
        public void Update()
        {

            if (smr == null)
                smr = GetComponent<SkinnedMeshRenderer>();
            else
            {
                if (StatsManager.Instance.killRanks[StatsManager.Instance.killRanks.Length - 1] > 0)
                {
                    Color[] cols = new Color[smr.sharedMesh.vertices.Length];
                    for (int i = 0; i < cols.Length; i++)
                        cols[i] =
                        Color.Lerp(Color.white, Color.green,
                        (float)StatsManager.Instance.kills /
                        StatsManager.Instance.killRanks[StatsManager.Instance.killRanks.Length - 1]);
                    smr.sharedMesh.SetColors(cols);
                }
                else if(StatsManager.Instance.styleRanks[StatsManager.Instance.styleRanks.Length - 1] > 0)
                {
                    Color[] cols = new Color[smr.sharedMesh.vertices.Length];
                    for (int i = 0; i < cols.Length; i++)
                        cols[i] =
                        Color.Lerp(Color.white, Color.green,
                        (float)StatsManager.Instance.stylePoints /
                        (float)StatsManager.Instance.styleRanks[StatsManager.Instance.styleRanks.Length - 1]);
                    smr.sharedMesh.SetColors(cols);
                }
                else
                {
                    Color[] cols = new Color[smr.sharedMesh.vertices.Length];
                    for (int i = 0; i < cols.Length; i++)
                        cols[i] = Color.green;
                    smr.sharedMesh.SetColors(cols);
                }
            }
        }
    }
}
