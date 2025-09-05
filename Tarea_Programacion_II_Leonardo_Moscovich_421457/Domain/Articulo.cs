using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain
{
    public class Articulo
    {
        public int Id_Articulo { get; set; }
        public string Nombre { get; set; } = "";
        public decimal PrecioUnitario { get; set; }
    


    public Articulo(int id_Articulo, string nombre, decimal precioUnitario)
        {
            Id_Articulo = id_Articulo;
            Nombre = nombre;
            PrecioUnitario = precioUnitario;
        }
    }
}
