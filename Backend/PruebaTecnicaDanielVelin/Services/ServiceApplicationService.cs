using PruebaTecnicaDanielVelin.Domain.Models;
using PruebaTecnicaDanielVelin.Repositories;

namespace PruebaTecnicaDanielVelin.Services
{
    public class ServiceApplicationService : IServiceApplicationService
    {
        private ServiceRepository _serviceRepository;

        public ServiceApplicationService(ServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public Service? getServiceById(int id) { 
            return _serviceRepository.getServiceById(id);
        }

        public IEnumerable<Service> getAllServices() { 
            return _serviceRepository.getAllServices();
        }

        public bool existServiceById(int id)
        {
            return _serviceRepository.existServiceById(id);
        }
        public bool existServiceByName(string name)
        {
            return _serviceRepository.existServiceByName(name);
        }

        public Service? createService(ServiceDto serviceDto) {
            return _serviceRepository.createService(serviceDto);
        }

        public Service? updateService(int id, ServiceDto serviceDto) {
            if (this.existServiceByName(serviceDto.name)) {
                return null;
            }
            Service service = _serviceRepository.getServiceById(id)!;
            return _serviceRepository.updateService(service!, serviceDto);
        }
        public bool deleteService(int id) { 
            return _serviceRepository.deleteService(id);
        }
    }
}
