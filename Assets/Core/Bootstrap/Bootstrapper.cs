using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

using Assets.Core.Data;
using Assets.Core.Services;

using Cysharp.Threading.Tasks;

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Core.Bootstrap
{
    /// <summary>Orchestrates the game startup sequences.
    /// Reads a BootstrapConfig to determine which scenes to load, whether to show a loading screen, splash screens, etc.
    /// Loads all boot scenes and initializes all registered services, then sets an active scene and unloads itself.</summary>
    public abstract class Bootstrapper : MonoBehaviour
    {
        protected IServiceManager ServiceManager;
        protected IServiceRegistry ServiceRegistry;
        protected IServiceFactory ServiceFactory;

        [SerializeField] private BootstrapConfiguration _configuration;
        private readonly List<ServiceRegistrationInfo> _registrations = new();

        private void Awake()
        {
            CancellationToken cancellation = CancellationToken.None;
            RunAsync(destroyCancellationToken).Forget();
        }

        public async UniTask RunAsync(CancellationToken cancellation)
        {
            CreateEngine();

            await LoadSceneAsync(_configuration.GetLoadingScreenScene(), cancellation, throwIfNull: false);
            await LoadScenesAsync(_configuration.GetPreloadedScenes(), cancellation);

            DiscoverServices();
            CreateAndRegisterServices();

            await OnPreInitializationAsync(cancellation);
            await ServiceManager.InitializeAsync(cancellation);
            await OnPostInitializationAsync(cancellation);

            await LoadSceneAsync(_configuration.GetMainScene(), cancellation, true);
            await LoadScenesAsync(_configuration.GetPostloadedScenes(), cancellation);

            await UnloadScenesAsync(_configuration.GetScenesToUnload(), cancellation);

            await OnStartupFinishedAsync(cancellation);
        }

        public async UniTask ShutdownAsync(CancellationToken cancellation)
        {
            await OnPreShutdownAsync(cancellation);
            await ServiceManager.ShutdownAsync(cancellation);
            await OnPostShutdownAsync(cancellation);
        }

        protected virtual void CreateEngine()
        {
            ServiceRegistry = new ServiceRegistry();
            ServiceManager = new ServiceManager(ServiceRegistry);
            ServiceFactory = new ReflectionServiceFactory();

            Service.Initialize(ServiceRegistry);
        }

        // Scan for loaded assemblies. This includes both the game's core programming and also any included modded assemblies
        protected virtual IEnumerable<Assembly> GetAssemblies()
        {
            return AppDomain.CurrentDomain.GetAssemblies();
        }

        protected abstract UniTask OnPreInitializationAsync(CancellationToken cancellation);
        protected abstract UniTask OnPostInitializationAsync(CancellationToken cancellation);
        protected abstract UniTask OnStartupFinishedAsync(CancellationToken cancellation);
        protected abstract UniTask OnPreShutdownAsync(CancellationToken cancellation);
        protected abstract UniTask OnPostShutdownAsync(CancellationToken cancellation);

        private void DiscoverServices()
        {
            _registrations.Clear();
            List<ServiceRegistrationInfo> services = ServiceDiscovery.DiscoverServices(GetAssemblies()).ToList();
            Logger.Log($"[Bootstrapper] Discovered {services.Count} services: {string.Join(", ", services.Select(s => s.ServiceType.Name))}");
            _registrations.AddRange(services);
        }

        private void CreateAndRegisterServices()
        {
            foreach (ServiceRegistrationInfo registration in _registrations)
            {
                IService service = ServiceFactory.Create(registration);
                Logger.Log($"[Bootstrapper] Created {registration.ServiceType.Name}");
                ServiceRegistry.Register(registration, service);
                Logger.Log($"[Bootstrapper] Registered {registration.ServiceType.Name}");
            }
        }

        #region Scene Management
        private async UniTask LoadScenesAsync(IEnumerable<BootstrappedScene> scenes, CancellationToken cancellation)
        {
            foreach (BootstrappedScene scene in scenes)
            {
                await LoadSceneAsync(scene, cancellation);
            }
        }

        private async UniTask LoadSceneAsync(BootstrappedScene scene, CancellationToken cancellation, bool setActive = false, bool throwIfNull = true)
        {
            if (scene == null)
            {
                throw new InvalidOperationException("[Bootstrapper] Required bootstrapped scene is missing.");
            }

            if (!TryGetSceneBuildIndex(scene.Path, out int buildIndex))
            {
                throw new InvalidOperationException($"[Bootstrapper] Scene '{scene.Path}' is not included in Build Settings.");
            }

            AsyncOperation operation = SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Additive);

            while (!operation.isDone)
            {
                cancellation.ThrowIfCancellationRequested();
                await UniTask.Yield();
            }

            if (setActive)
            {
                Scene loadedScene = SceneManager.GetSceneByBuildIndex(buildIndex);
                SceneManager.SetActiveScene(loadedScene);
            }
        }

        private async UniTask UnloadScenesAsync(IEnumerable<BootstrappedScene> scenes, CancellationToken cancellation)
        {
            foreach (BootstrappedScene scene in scenes)
            {
                cancellation.ThrowIfCancellationRequested();

                if (scene == null)
                {
                    continue;
                }

                if (TryGetSceneBuildIndex(scene.Path, out int buildIndex))
                {
                    await SceneManager.UnloadSceneAsync(buildIndex);
                }
            }
        }

        private bool TryGetSceneBuildIndex(string path, out int index)
        {
            index = SceneUtility.GetBuildIndexByScenePath(path);
            return index >= 0;
        }
        #endregion Scene Management
    }
}
