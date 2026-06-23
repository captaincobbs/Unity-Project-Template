using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Core.Services
{
    public static class Service
    {
        private static IServiceRegistry _registry;

        internal static void Initialize(IServiceRegistry registry)
        {
            _registry = registry;
        }

        public static T Get<T>() where T : class, IService
        {
            return _registry.GetService<T>();
        }

        public static bool TryGet<T>(out T service) where T : class, IService
        {
            return _registry.TryGetService<T>(out service);
        }
    }
}
