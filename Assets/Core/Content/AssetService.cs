using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

using UnityObject = UnityEngine.Object;

namespace Assets.Core.Content
{
    /// <summary>Manages loading, caching, and unloading of game assets via Unity Addressables.
    /// Caches assets by key, assets loaded under a specific module will have their module id prefixed to their key.</summary>
    public class AssetService
    {
        public async Task<T> LoadAssetAsync<T>(string address)
        {

        }

        public void UnloadAsset(UnityObject asset)
        {

        }

        public Task<UnityObject> InstantiatePrefabAsync(string address)
        {

        }
    }
}
