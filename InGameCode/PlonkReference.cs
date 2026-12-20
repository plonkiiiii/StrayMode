// A reference to plonk. The author has entered the codebase.
using UnityEngine.AddressableAssets;
using UnityEngine;

namespace Straymode.InGameCode
{
    // A PlonkReference walks into a bar. The bar is an asset bundle.
    public class PlonkReference : AssetReference
    {
        private GameObject _asset;

        // It does what it says. Probably.
        public PlonkReference(GameObject asset)
        {
            _asset = asset;
        }

        public override UnityEngine.Object Asset => _asset;

        // Reference -> asset. Alchemy.
        public UnityEngine.Object ToAsset()
        {
            return Asset;
        }
    }
}
