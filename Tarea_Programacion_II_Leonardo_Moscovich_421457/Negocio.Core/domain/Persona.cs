using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain
{
    public abstract class Persona
    {
            public int Id
            { get; set; }
        public string Nombre
            { get; set; }
        public string Apellido { get; set; }
            
            public string Telefono
            { get; set; }
            public string Email
            { get; set; }

        public string Estado_Civil
            { get; set; }
        public Persona(int id,string nombre, string apellido, string telefono, string email, string estado_civil)
            {
                if (string.IsNullOrEmpty(nombre))
                    throw new System.ArgumentException("El nombre no puede estar vacío.");
                Id = id;
                Nombre = nombre;
                Apellido = apellido;
                
                Telefono = telefono;
                Email = email;
                Estado_Civil = estado_civil;
        }

        public abstract void MostrarInformacion(); 
    }
}
