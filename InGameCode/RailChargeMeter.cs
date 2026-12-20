using UnityEngine;

namespace Straymode.InGameCode
{
    public class RailChargeMeter : MonoBehaviour
    {
        UnityEngine.UI.Slider slider;
        WeaponCharges wc;
        public void Start()
        {
            slider = GetComponent<UnityEngine.UI.Slider>();
            wc = WeaponCharges.Instance;
        }
        public void Update() => slider.normalizedValue = wc.raicharge / 5f;
    }
}
