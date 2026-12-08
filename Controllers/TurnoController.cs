using Microsoft.AspNetCore.Mvc;
using TurnosConsultorioMedico.DTOs;
using TurnosConsultorioMedico.Helper;
using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Services.Interfaces;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TurnosConsultorioMedico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TurnoController : ControllerBase
    {
        ITurnoService _service;
        public TurnoController(ITurnoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _service.GetAll();
            return StatusCode(result.code, result);
        }

        // GET api/<ValuesController>/5
        [HttpGet("{fecha}/ {hora}/{matricula}")] //GET POR PARAMETROS
        public async Task<IActionResult> Get(string fecha, string hora, int matricula)
        {
            var result = await _service.GetCantidadTurnos(fecha, hora, matricula);
            return StatusCode(result.code, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {

            try
            {
                TTurno? turno = await _service.GetById(id);
                if (turno != null)
                {
                    return Ok(turno);
                }
                else { return NotFound("No se Encontro"); }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en el Servidor: " + ex.Message);
                return BadRequest("Error Interno del Servidor :(");
            }
        }

        // POST api/<ValuesController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TurnoDto turno)
        {
            var result = await _service.PostTurno(turno);
            return StatusCode(result.code, result);
        }

        // PUT api/<ValuesController>/5
        //[HttpPut]
        //public async Task<IActionResult> Put([FromBody] Factura f)
        //{
        //    switch (await _service.Put(f))
        //    {
        //        case 1:
        //            return Ok("Factura Editada con Exito");
        //        case 2:
        //            return BadRequest("Hubo un Error al querer editar la Factura");
        //        case 3:
        //            return NotFound("No se encontro la Factura que se desea Editar");
        //        case 4:
        //            return BadRequest("La Forma de Pago Ingresada no es Correcta");
        //        default:
        //            throw new InvalidOperationException("Resultado Invalido");
        //    }
        //}

        // DELETE api/<ValuesController>/5


        //[HttpDelete("{id}")]
        //public async Task<ActionResult<ResponseBase>> Delete(int id)
        //{
        //    return await _service.Delete(id);
        //}

    }
}


