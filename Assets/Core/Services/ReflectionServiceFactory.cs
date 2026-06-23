using System;

namespace Assets.Core.Services
{
    public class ReflectionServiceFactory : IServiceFactory
    {
        public IService Create(ServiceRegistrationInfo registration)
        {
            return (IService)Activator.CreateInstance(registration.ImplementationType);
        }
    }
}
