using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

using Cysharp.Threading.Tasks;

namespace Assets.Core.Services
{
    public class ServiceManager : IServiceManager
    {
        public bool IsInitialized { get; private set; } = false;
        public float InitializationProgress { get; private set; } = 0f;
        private int _totalInitializationWeight;

        private readonly IServiceRegistry _serviceRegistry;
        private readonly List<ServiceInitializationTier> _initializationTiers = new();
        private readonly ConcurrentDictionary<Type, float> _serviceProgress = new();
        private readonly ConcurrentBag<ServiceInitializationResult> _initializationResults = new();

        public IReadOnlyList<ServiceInitializationTier> InitializationTiers => _initializationTiers;
        public IReadOnlyDictionary<Type, float> ServiceProgress => _serviceProgress;
        public IReadOnlyCollection<ServiceInitializationResult> InitializationResults => _initializationResults;

        public ServiceManager(IServiceRegistry serviceRegistry)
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
            for (int i = _initializationTiers.Count - 1; i >= 0; i--)
            {
                ServiceInitializationTier tier = _initializationTiers[i];
                cancellation.ThrowIfCancellationRequested();
                await ShutdownTierAsync(tier, cancellation);
            }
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
            await UniTask.WhenAll(tier.Services.Select(descriptor => InitializeServiceAsync(descriptor, cancellation)));
        }

        private async UniTask InitializeServiceAsync(ServiceDescriptor descriptor, CancellationToken cancellation, int retriesRemaining = 3)
        {
            if (retriesRemaining <= 0)
            {
                Logger.LogError("[ServiceManager] Unable to restart Initialization -- out of retries!");
                return;
            }

            IService service = descriptor.Service;
            _serviceProgress[descriptor.ServiceType] = 0f;

            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                IProgress<float> progressReporter = new Progress<float>(progress => ReportServiceProgress(descriptor, progress));
                await service.InitializeAsync(_serviceRegistry, progressReporter, cancellation);
                ReportServiceProgress(descriptor, 1f);

                stopwatch.Stop();

                _initializationResults.Add(new(descriptor, true, stopwatch.Elapsed, null));
                Logger.Log($"[ServiceManager] Initialized {descriptor.ServiceType.Name}");
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _initializationResults.Add(new(descriptor, false, stopwatch.Elapsed, ex));

                Logger.LogException($"[ServiceManager] Failed to initialize service {descriptor.ServiceType.Name}", ex);
                switch (descriptor.FailureBehavior)
                {
                    case InitializationFailureBehavior.StopInitialization:
                        Logger.Log("[ServiceManager] Initialization has stopped!");
                        throw;
                    case InitializationFailureBehavior.RetryInitialization:
                        Logger.Log("[ServiceManager] Initialization failed! Retrying");
                        await InitializeServiceAsync(descriptor, cancellation, retriesRemaining);
                        break;
                }
            }
        }

        private async UniTask ShutdownTierAsync(ServiceInitializationTier tier, CancellationToken cancellation)
        {
            await UniTask.WhenAll(tier.Services.Select(descriptor => ShutdownServiceAsync(descriptor, cancellation)));
        }

        private async UniTask ShutdownServiceAsync(ServiceDescriptor descriptor, CancellationToken cancellation)
        {
            try
            {
                await descriptor.Service.ShutdownAsync(cancellation);
                Logger.Log($"[ServiceManager] Shutdown {descriptor.ServiceType.Name}");
            }
            catch (Exception ex)
            {
                Logger.LogException($"[ServiceManager] Failed to shutdown service {descriptor.ServiceType.Name}", ex);
            }
        }

        private void BuildInitializationTiers()
        {
            IEnumerable<ServiceDescriptor> services = _serviceRegistry.GetAllServices();
            IReadOnlyList<ServiceInitializationTier> tiers = ServiceDependencyGraphBuilder.Build(services);

            _initializationTiers.Clear();
            _initializationTiers.AddRange(tiers);

            _totalInitializationWeight = GetTotalInitializationWeight();
        }

        private void UpdateOverallProgress() => InitializationProgress = CalculateWeightedProgress();

        private void ReportServiceProgress(ServiceDescriptor descriptor, float progress)
        {
            progress = Math.Clamp(progress, 0f, 1f);
            _serviceProgress[descriptor.ServiceType] = progress;
            UpdateOverallProgress();
        }

        private float CalculateWeightedProgress()
        {
            if (_totalInitializationWeight <= 0f)
            {
                return 0f;
            }

            float totalProgress = 0f;
            foreach (ServiceDescriptor descriptor in _initializationTiers.SelectMany(tier => tier.Services))
            {
                float progress = GetServiceProgress(descriptor.ServiceType);
                totalProgress += progress * descriptor.Weight;
            }

            return totalProgress / _totalInitializationWeight;
        }

        private int GetTotalInitializationWeight() => _initializationTiers.SelectMany(tier => tier.Services).Sum(descriptor => descriptor.Weight);

        public void Reset()
        {
            _initializationTiers.Clear();
            _serviceProgress.Clear();
            _initializationResults.Clear();
        }
    }
}
