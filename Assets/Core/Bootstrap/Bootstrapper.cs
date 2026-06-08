using System.Threading.Tasks;

using Assets.Core.Services;

namespace Assets.Core.Bootstrap
{
    /// <summary>Orchestrates the game startup sequences.
    /// Reads a BootstrapConfig to determine which scenes to load, whether to show a loading screen, splash screens, etc.
    /// Loads all boot scenes and initializes all registered services, then sets an active scene and unloads itself.</summary>
    public class Bootstrapper
    {
        // Set via dependency injection
        private ServiceManager serviceManager;

        public async Task InitializeGameAsync()
        {

        }

        /// <summary>Handles shutting down services and unloading assets cleanly</summary>
        public async Task ShutdownGameAsync()
        {

        }
    }
}
