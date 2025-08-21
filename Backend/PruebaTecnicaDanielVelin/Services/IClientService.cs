using PruebaTecnicaDanielVelin.Domain.Models;

namespace PruebaTecnicaDanielVelin.Services
{
    public interface IClientService
    {
        public Client? getClientByEmail(string email);
        public IEnumerable<Client> getAllClients();
        public bool existClient(string email);
        public bool registerClient(Client client);
        public Client updateClient(Client client);
        public bool deleteClient(string email);
    }
}
