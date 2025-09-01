using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain
{
    public class Clientes : Persona
    {
        public Clientes(string nombreCompleto, string direccion, string telefono, string email)
            : base(nombreCompleto, direccion, telefono, email)
        {

        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"Nombre: {NombreCompleto}, Dirección: {Direccion}, Teléfono: {Telefono}, Email: {Email}");
        }


    }
}
