namespace Assets.Core.Services
{
    public interface IServiceFactory
    {
        IService Create(ServiceRegistrationInfo registration);
    }
}
