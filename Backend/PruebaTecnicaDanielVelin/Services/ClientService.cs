using PruebaTecnicaDanielVelin.Domain.Models;
using PruebaTecnicaDanielVelin.Repositories;

namespace PruebaTecnicaDanielVelin.Services
{
    public class ClientService : IClientService
    {
        private ClientRepository _clientRepository;

        public ClientService(ClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public Client? getClientByEmail(string email) { 
            return _clientRepository.getClientByEmail(email);
        }

        public IEnumerable<Client> getAllClients() { 
            return _clientRepository.getAllClients();
        }
        public bool existClient(string email)
        {
            return _clientRepository.existClient(email);
        }

        public bool registerClient(Client client) {
            return _clientRepository.registerClient(client);
        }

        public Client updateClient(Client client) {
            return _clientRepository.updateClient(client);
        }
        public bool deleteClient(string email) { 
            return _clientRepository.deleteClient(email);
        }
    }
}
