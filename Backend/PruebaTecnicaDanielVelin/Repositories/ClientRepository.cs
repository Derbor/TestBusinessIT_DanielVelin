using Microsoft.EntityFrameworkCore;
using PruebaTecnicaDanielVelin.Database;
using PruebaTecnicaDanielVelin.Domain.Models;

namespace PruebaTecnicaDanielVelin.Repositories
{
    public class ClientRepository
    {
        private DatabaseContext _context;

        public ClientRepository(DatabaseContext context)
        {
            _context = context;
        }

        public Client? getClientByEmail(string email)
        {
            return _context.Clients.FirstOrDefault(c => c.Email == email);
        }

        public IEnumerable<Client> getAllClients()
        {
            return _context.Clients.ToList();
        }

        public bool existClient(string email)
        {
            return _context.Clients.Count(c => c.Email == email) > 0;
        }

        public bool registerClient(Client client)
        {
            _context.Clients.Add(client);
            return _context.SaveChanges() > 0;
        }

        public Client updateClient(Client client)
        {
            _context.Clients.Update(client);
            _context.SaveChanges();
            return client;
        }

        public bool deleteClient(string email)
        {
            int deleted = _context.Clients
                .Where(c => c.Email == email)
                .ExecuteDelete();
            return deleted > 0;
        }
    }
}
