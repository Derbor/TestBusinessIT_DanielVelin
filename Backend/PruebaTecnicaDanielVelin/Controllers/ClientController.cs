using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaDanielVelin.Domain.Models;
using PruebaTecnicaDanielVelin.Services;

namespace PruebaTecnicaDanielVelin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpGet]
        [Route("getByEmail")]
        public ActionResult getByEmail([FromQuery] string email)
        {
            Client? client = _clientService.getClientByEmail(email);
            return client == null ? NotFound("EMAIL NOT REGISTERED") : Ok(client);
        }


        [HttpGet]
        [Route("list")]
        public ActionResult<IEnumerable<Client>> getAllClients()
        {
            return Ok(_clientService.getAllClients());
        }

        [HttpPost]
        [Route("register")]
        public IActionResult registerClient([FromBody] Client client)
        {                
            if (_clientService.existClient(client.Email))
                return Conflict("ALREADY USED EMAIL");

            bool registered = _clientService.registerClient(client);
            return !registered ? BadRequest("ERROR IN THE REGISTRATION OF THE CLIENT") : Ok(client);
        }

        [HttpPut]
        [Route("update")]
        public IActionResult updateClient([FromBody] Client client)
        {
            if (!_clientService.existClient(client.Email))
                return NotFound("EMAIL NOT REGISTERED");

            Client? updatedClient = _clientService.updateClient(client);
            return updatedClient == null ? BadRequest("ERROR UPDATING THE CLIENT") : Ok(client);
        }

        [HttpDelete]
        [Route("delete")]
        public IActionResult deleteClient([FromQuery] string email)
        {
            if (!_clientService.existClient(email))
                return NotFound("EMAIL NOT REGISTERED");

            bool clientDeleted = _clientService.deleteClient(email);
            return !clientDeleted ? BadRequest("ERROR DELETING THE CLIENT") : Ok("CLIENT DELETED SUCCESFULLY");
        }
    }
}
