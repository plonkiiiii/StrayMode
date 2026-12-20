using UnityEngine.AddressableAssets;
using UnityEngine;

namespace Straymode.InGameCode
{
    public class PlonkReference : AssetReference
    {
        private GameObject _asset;

        public PlonkReference(GameObject asset)
        {
            _asset = asset;
        }

        public override UnityEngine.Object Asset => _asset;

        public UnityEngine.Object ToAsset()
        {
            return Asset;
        }
    }
}
