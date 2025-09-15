using Microsoft.AspNetCore.Mvc;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Negocio.Core.services;  


namespace WebApiTarea1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonaController : ControllerBase
    {
        private readonly IPersonaService _servicio;

        public PersonaController(IPersonaService service)
        {
            _servicio = service;
        }
        [HttpGet]
        public IActionResult GET()
        {
            try
            {
                var persona = _servicio.GetAll();
                return Ok(persona);
            }

            catch (Exception ex)
            {
                return StatusCode(500, "No se ha podido obtener a las personas");
            }


        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var persona = _servicio.GetById(id);
                if (persona == null)
                {
                    return NotFound($"No se ha encontrado a la persona con ID: {id}");

                }
                return Ok(persona);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "No se ha podido obtener a la persona");
            }
        }

        [HttpDelete("{id}")]

        public IActionResult Delete(int id)
        {
            try
            {
                var persona = _servicio.Delete(id);
                if (persona == null)
                {
                    return NotFound($"No se ha encontrado a la persona que se quiere eliminar");

                }
                return Ok(persona);
            }

            catch (Exception ex)
            {
                return StatusCode(500, "No se ha podido eliminar a la persona");
            }
        }

        [HttpPost]

        public IActionResult Post([FromBody] Persona oPersona)
        {
            try
            {
                if (oPersona == null)
                {
                    return BadRequest("Datos de persona invalidos");
                }
                bool result = _servicio.Update(oPersona);
                if (result)
                {
                    return Ok("Guardado con exito");
                }
                else
                {
                    return StatusCode(500, "Error al guardar la persona");
                }

            }

            catch
            {
                return StatusCode(500, "Error INTERNO al procesar la solicitud");
            }

        }

        [HttpPut("{id}")]

        public IActionResult Put(int id, [FromBody] Persona oPersona)
        {
            try
            {
                if (oPersona == null)
                {
                    return BadRequest("Datos de persona invalidos");
                }
                oPersona.Id = id;
                bool result = _servicio.Update(oPersona);
                if (result)
                {
                    return Ok("Guardado con exito");
                }
                else
                {
                    return StatusCode(500, "Error al guardar la persona");
                }
            }

            catch (Exception ex) 
            {
                return StatusCode(500, "Error INTERNO al procesar la solicitud");
            }
        }
    }
}


