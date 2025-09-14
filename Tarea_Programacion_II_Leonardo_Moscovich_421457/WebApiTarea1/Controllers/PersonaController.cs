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
                return StatusCode(500, "No se ha podido obtener a la persona");
            }

            
        }

        [HttpGet]
        public IActionResult GetById()
        {
            try
            {

            }
            catch (Exception ex) 
            {

            }
        }

    }
}
