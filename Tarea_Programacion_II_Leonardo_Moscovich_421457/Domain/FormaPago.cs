using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain
{
    public class FormaPago
    {
        public int Id_Forma { get; set; }
        public string Nombre { get; set; } = "";

        //Constructor sin parametros
        public FormaPago() { }


        //Constructor con parametros
        public FormaPago(int id_Forma, string nombre)
        {
            Id_Forma = id_Forma;
            Nombre = nombre;
        }
    }
}
