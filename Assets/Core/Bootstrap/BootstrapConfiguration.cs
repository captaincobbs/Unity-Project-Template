using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Core.Bootstrap
{
    public class BootstrapConfiguration
    {
        public List<BootstrappedScene> Scenes;

        public BootstrappedScene GetLoadingScreenScene()
        {

        }

        public BootstrappedScene GetActiveScene()
        {

        }

        public IEnumerable<BootstrappedScene> GetPreloadedScenes()
        {

        }
        public IEnumerable<BootstrappedScene> GetPostloadedScenes()
        {

        }
    }
}
