using Microsoft.AspNetCore.Mvc;
using Negocio.Core.services;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Services;


namespace WebApiTarea1.Controllers
{
    public class FacturaController : Controller
    {
        private FacturaService _servicio;
        public FacturaController()
        {
            _servicio = new FacturaService();
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
