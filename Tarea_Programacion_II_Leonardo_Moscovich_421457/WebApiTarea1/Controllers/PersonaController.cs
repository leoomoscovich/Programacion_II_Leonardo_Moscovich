using Microsoft.AspNetCore.Mvc;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Services;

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



    }
}

