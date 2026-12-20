// Shows how charged the railcannon is. Spoiler: never charged enough.
using UnityEngine;

namespace Straymode.InGameCode
{
    // A class act.
    public class RailChargeMeter : MonoBehaviour
    {
        UnityEngine.UI.Slider slider;
        WeaponCharges wc;
        // And so it begins.
        public void Start()
        {
            slider = GetComponent<UnityEngine.UI.Slider>();
            wc = WeaponCharges.Instance;
        }
        public void Update() => slider.normalizedValue = wc.raicharge / 5f;
    }
}
