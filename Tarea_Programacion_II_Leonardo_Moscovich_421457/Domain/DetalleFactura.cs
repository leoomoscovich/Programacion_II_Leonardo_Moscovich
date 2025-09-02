using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain
{
    public class DetalleFactura
    {
        public int Id_Detalle_Factura { get; set; }    
        public int NroFactura { get; set; }           
        public int Id_Articulo { get; set; }          
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }   
    }
}
