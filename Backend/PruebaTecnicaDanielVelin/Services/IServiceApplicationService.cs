using PruebaTecnicaDanielVelin.Domain.Models;

namespace PruebaTecnicaDanielVelin.Services
{
    public interface IServiceApplicationService
    {
        public Service? getServiceById(int id);
        public IEnumerable<Service> getAllServices();
        public bool existServiceById(int id);
        public bool existServiceByName(string name);
        public Service? createService(ServiceDto serviceDto);
        public Service? updateService(int id, ServiceDto serviceDto);
        public bool deleteService(int id);
    }
}
