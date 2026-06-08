using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

using Cysharp.Threading.Tasks;

namespace Assets.Core.Services
{
    public class ServiceManager : IServiceManager
    {
        public bool IsInitialized { get; private set; } = false;
        public float InitializationProgress { get; private set; } = 0f;
        private int _totalInitializationWeight;

        private readonly ServiceRegistry _serviceRegistry;
        private readonly List<ServiceInitializationTier> _initializationTiers = new();
        private readonly Dictionary<Type, float> _serviceProgress = new();
        private readonly List<ServiceInitializationResult> _initializationResults = new();

        public IReadOnlyList<ServiceInitializationTier> InitializationTiers => _initializationTiers;
        public IReadOnlyDictionary<Type, float> ServiceProgress => _serviceProgress;
        public IReadOnlyList<ServiceInitializationResult> InitializationResults => _initializationResults;

        public ServiceManager(ServiceRegistry serviceRegistry)
        {
            _serviceRegistry = serviceRegistry;
        }

        public async UniTask InitializeAsync(CancellationToken cancellation = default)
        {
            if (IsInitialized)
            {
                Logger.LogWarning("[ServiceManager] Services already initialized");
                return;
            }

            BuildInitializationTiers();

            foreach (ServiceInitializationTier tier in _initializationTiers)
            {
                cancellation.ThrowIfCancellationRequested();
                await InitializeTierAsync(tier, cancellation);
            }

            IsInitialized = true;
        }

        public async UniTask ShutdownAsync(CancellationToken cancellation = default)
        {

        }

        public float GetServiceProgress<TService>() where TService : class, IService => GetServiceProgress(typeof(TService));

        public float GetServiceProgress(Type serviceType)
        {
            if (_serviceProgress.TryGetValue(serviceType, out float progress))
            {
                return progress;
            }

            return 0f;
        }

        private async UniTask InitializeTierAsync(ServiceInitializationTier tier, CancellationToken cancellation)
        {
            List<UniTask> initializationTasks = new(tier.Services.Count);
            foreach (IService service in tier.Services)
            {
                UniTask task = InitializeServiceAsync(service, cancellation);
                initializationTasks.Add(task);
            }

            await UniTask.WhenAll(initializationTasks);
        }

        private async UniTask InitializeServiceAsync(IService service, CancellationToken cancellation)
        {
            _serviceProgress[service.GetType()] = 0f;

            IProgress<float> progressReporter = new Progress<float>(progress => ReportServiceProgress(service, progress));
            await service.InitializeAsync(_serviceRegistry, progressReporter, cancellation);

            ReportServiceProgress(service, 1f);
        }

        private async UniTask ShutdownTierAsync(ServiceInitializationTier tier, CancellationToken cancellation)
        {

        }

        private void BuildInitializationTiers()
        {
            IEnumerable<ServiceDescriptor> services = _serviceRegistry.GetAllServices();
            ServiceDependencyGraphBuilder builder = new();

            IReadOnlyList<ServiceInitializationTier> tiers = builder.Build(services);

            _initializationTiers.Clear();
            _initializationTiers.AddRange(tiers);

            _totalInitializationWeight = GetTotalInitializationWeight();
        }

        private void UpdateOverallProgress() => InitializationProgress = CalculateWeightedProgress();

        private void ReportServiceProgress(IService service, float progress)
        {
            progress = Math.Clamp(progress, 0f, 1f);
            _serviceProgress[service.GetType()] = progress;
            UpdateOverallProgress();
        }

        private float CalculateWeightedProgress()
        {
            int totalWeight = GetTotalInitializationWeight();

            if (totalWeight <= 0f)
            {
                return 0f;
            }

            float totalProgress = 0f;
            foreach (IService service in _initializationTiers.SelectMany(tier => tier.Services))
            {
                float progress = GetServiceProgress(service.GetType());
                totalProgress += progress * service.Weight;
            }

            return totalProgress / totalWeight;
        }

        private int GetTotalInitializationWeight() => _initializationTiers.SelectMany(tier => tier.Services).Sum(service => service.Weight);
    }
}
