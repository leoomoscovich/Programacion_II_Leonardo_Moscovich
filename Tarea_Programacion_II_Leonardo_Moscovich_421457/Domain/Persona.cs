using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain
{
    public abstract class Persona
    {

            public string NombreCompleto
            { get; set; }
            public string Direccion
            { get; set; }
            public string Telefono
            { get; set; }
            public string Email
            { get; set; }
            public Persona(string nombreCompleto, string direccion, string telefono, string email)
            {
                if (string.IsNullOrEmpty(nombreCompleto))
                    throw new System.ArgumentException("El nombre no puede estar vacío.");
                NombreCompleto = nombreCompleto;
                Direccion = direccion;
                Telefono = telefono;
                Email = email;
            }

        public abstract void MostrarInformacion(); 
    }
}
