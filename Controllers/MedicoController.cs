using Microsoft.AspNetCore.Mvc;
using TurnosConsultorioMedico.Services.Interfaces;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TurnosConsultorioMedico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
    {
        IMedicoService _service;
        public MedicoController(IMedicoService service)
        {
             _service = service;
        }
        // GET: api/<MedicoController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _service.GetAllMedicos();
            return StatusCode(result.code, result);
        }
     
    }
}
