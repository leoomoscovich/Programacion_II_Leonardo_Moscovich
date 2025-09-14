using Microsoft.AspNetCore.Mvc;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApiTarea1.Controllers
{
    public class PersonaController : Controller
    {
        private PersonaService _servicio;

        public PersonaController()
        {
            _servicio = new PersonaService();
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

        [HttpPost("{id}")]

        public IActionResult Post(Persona oPersona, int id)
        {
            try
            {
                if (oPersona == null)
                {
                    return BadRequest("Datos de persona invalidos");
                }

                bool result = _servicio.Update(id, oPersona);
                if (result)
                {
                    return Ok("Guardado con exito");
                }
                else
                {
                    return StatusCode(500, "Error al guardar el producto");
                }

            }

            catch
            {
                return StatusCode(500, "Error INTERNO alprocesar la solicitud");
            }

        }
    }
}


