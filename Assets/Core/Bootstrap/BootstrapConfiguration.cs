using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

namespace Assets.Core.Bootstrap
{
    [Serializable]
    [CreateAssetMenu(fileName = "_BootstrapConfig", menuName = "Game/Configuration/Bootstrap")]
    public class BootstrapConfiguration : ScriptableObject
    {
        public List<BootstrappedScene> Scenes;

        public BootstrappedScene GetLoadingScreenScene() => Scenes.FirstOrDefault(s => s.Stage == SceneLoadType.LoadingScreen);
        public IEnumerable<BootstrappedScene> GetPreloadedScenes() => Scenes.Where(s => s.Stage == SceneLoadType.Preload);
        public BootstrappedScene GetMainScene() => Scenes.First(s => s.Stage == SceneLoadType.Main);
        public IEnumerable<BootstrappedScene> GetPostloadedScenes() => Scenes.Where(s => s.Stage == SceneLoadType.Postload);
        public IEnumerable<BootstrappedScene> GetScenesToUnload() => Scenes.Where(s => s.UnloadAfterInitialization);
    }
}
