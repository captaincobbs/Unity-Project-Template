using System;

namespace Assets.Core.Bootstrap
{
    /// <summary>A data class for defining a scene to be used by the bootstrapper</summary>
    [Serializable]
    public sealed class BootstrappedScene
    {
        public string Path;
        public SceneLoadType Stage;
        public bool UnloadAfterInitialization;
    }
}
