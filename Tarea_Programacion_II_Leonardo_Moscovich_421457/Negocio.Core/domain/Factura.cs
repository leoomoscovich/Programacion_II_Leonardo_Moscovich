using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain
{
    public class Factura
    {
        public int NroFactura { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public int IdCliente { get; set; }
        public int IdFormaPago { get; set; }
        public List<DetalleFactura> Detalles { get; } = new List<DetalleFactura>();

        public Factura(int nroFactura, DateTime fecha, int idCliente, int idFormaPago)
        {
            NroFactura = nroFactura;
            Fecha = fecha;
            IdCliente = idCliente;
            IdFormaPago = idFormaPago;
        }

        public Factura(DateTime fecha, int idCliente, int idFormaPago)
        {
            
            Fecha = fecha;
            IdCliente = idCliente;
            IdFormaPago = idFormaPago;
        }

        public Factura()
        {
        }


    }


    }
