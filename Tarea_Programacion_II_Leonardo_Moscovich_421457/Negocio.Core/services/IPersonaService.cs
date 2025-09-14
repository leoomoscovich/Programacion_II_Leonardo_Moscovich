using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Negocio.Core.services
{
    public interface IPersonaService
    {
        IEnumerable<Persona> GetAll();
        Persona GetById(int id);
        bool Update(int id, Persona persona);
        bool Delete(int id);
    }

}
