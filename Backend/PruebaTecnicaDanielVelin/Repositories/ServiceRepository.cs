using Microsoft.EntityFrameworkCore;
using PruebaTecnicaDanielVelin.Database;
using PruebaTecnicaDanielVelin.Domain.Models;

namespace PruebaTecnicaDanielVelin.Repositories
{
    public class ServiceRepository
    {
        private DatabaseContext _context;

        public ServiceRepository(DatabaseContext context)
        {
            _context = context;
        }

        public Service? getServiceById(int id)
        {
            return _context.Services.FirstOrDefault(s => s.Id == id);
        }

        public IEnumerable<Service> getAllServices()
        {
            return _context.Services.ToList();
        }

        public bool existServiceById(int id)
        {
            return _context.Services.Count(s => s.Id == id) > 0;
        }

        public bool existServiceByName(string name)
        {
            return _context.Services.Count(s => s.Name == name) > 0;
        }

        public Service createService(ServiceDto serviceDto)
        {
            Service service = new Service();
            service.Name = serviceDto.name;
            service.Description = serviceDto.description;
            _context.Services.Add(service);
            _context.SaveChanges();
            return service;
        }

        public Service updateService(Service service, ServiceDto serviceDto)
        {
            service.Name = serviceDto.name;
            service.Description = serviceDto.description;
            _context.Services.Update(service);
            _context.SaveChanges();
            return service;
        }

        public bool deleteService(int id)
        {
            int deleted = _context.Services
                .Where(s => s.Id == id)
                .ExecuteDelete();
            return deleted > 0;
        }
    }
}
