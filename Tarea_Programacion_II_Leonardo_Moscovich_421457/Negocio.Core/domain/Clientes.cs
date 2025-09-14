using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain
{
    public class Clientes : Persona
    {
        public Clientes(int id,string nombre, string apellido, string telefono, string email, string estado_civil)
            : base(id,nombre, apellido,  telefono, email,estado_civil)
        {

        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"Nombre: {Nombre} {Apellido}, Teléfono: {Telefono}, Email: {Email}, Estado Civil {Estado_Civil}");
        }


    }
}
