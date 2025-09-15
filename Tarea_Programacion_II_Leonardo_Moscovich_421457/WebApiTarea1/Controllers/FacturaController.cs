using Microsoft.AspNetCore.Mvc;
using Negocio.Core.services;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;
using WebApiTarea1.Dtos;


namespace WebApiTarea1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacturaController : ControllerBase
    {

        private readonly iFacturaService _servicio;
        public FacturaController(iFacturaService service)
        {
            _servicio = service;
        }

        [HttpPost]

        public IActionResult Post([FromBody] FacturaPostDto dto)
        {
            if (dto == null || dto.Detalles == null || dto.Detalles.Count == 0)
            {
                return BadRequest("Factura Invalida");
            }

            var f = new Factura
            {
                IdCliente = dto.IdCliente,
                Fecha = dto.Fecha,
                IdFormaPago = dto.IdFormaPago,
            };

            foreach (var item in dto.Detalles)
            {
                _servicio.AgregarItem(f, item.IdArticulo, item.Cantidad);
            }

            try
            {
                var ok = _servicio.Guardar(f);
                if (!ok)
                {
                    return StatusCode(500, "No se pudo guardar la factura");
                }
                return Created($"/api/factura/{f.NroFactura}", new { nro = f.NroFactura });

            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error interno al procesar la factura");

            }

        }


        // GET
        [HttpGet]

        public IActionResult Get(int nro) 
        {
            try
            {
                var factura = _servicio.GetById(nro);
                if (factura == null)
                {
                    return BadRequest("Factura no encontrada");
                }
                else
                {
                    return Ok(factura);
                }
            }
            catch 
            {
                return StatusCode(500, "Error interno al intentar obtener la factura");
            }
        }



    }
    }


