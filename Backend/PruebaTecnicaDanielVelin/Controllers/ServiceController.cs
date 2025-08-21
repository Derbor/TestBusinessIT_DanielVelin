using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaDanielVelin.Domain.Models;
using PruebaTecnicaDanielVelin.Services;

namespace PruebaTecnicaDanielVelin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceApplicationService _serviceApplicationService;

        public ServiceController(IServiceApplicationService serviceApplicationService)
        {
            _serviceApplicationService = serviceApplicationService;
        }

        [HttpGet]
        [Route("getById")]
        public ActionResult getById([FromQuery] int id)
        {
            Service? service = _serviceApplicationService.getServiceById(id);
            return service == null ? NotFound("SERVICE NOT FOUND") : Ok(service);
        }


        [HttpGet]
        [Route("list")]
        public ActionResult<IEnumerable<Service>> getAllServices()
        {
            return Ok(_serviceApplicationService.getAllServices());
        }

        [HttpPost]
        [Route("create")]
        public IActionResult createService([FromBody] ServiceDto serviceDto)
        {                
            if (_serviceApplicationService.existServiceByName(serviceDto.name))
                return Conflict("THERE ARE AN SERVICE WITH THAT NAME");

            Service? service = _serviceApplicationService.createService(serviceDto);
            return service == null ? BadRequest("ERROR IN THE REGISTRATION OF THE SERVICE") : Ok(service);
        }

        [HttpPut]
        [Route("update")]
        public IActionResult updateService([FromQuery] int id, [FromBody] ServiceDto serviceDto)
        {
            if (!_serviceApplicationService.existServiceById(id))
                return NotFound("SERVICE NOT FOUND");

            Service? updatedService = _serviceApplicationService.updateService(id, serviceDto);
            return updatedService == null ? BadRequest("ERROR UPDATING THE SERVICE") : Ok(updatedService);
        }

        [HttpDelete]
        [Route("delete")]
        public IActionResult deleteService([FromQuery] int id)
        {
            if (!_serviceApplicationService.existServiceById(id))
                return NotFound("SERVICE NOT FOUND");
            bool serviceDeleted = _serviceApplicationService.deleteService(id);
            return !serviceDeleted ? BadRequest("ERROR DELETING THE SERVICE") : Ok("SERVICE DELETED SUCCESFULLY");
        }
    }
}
