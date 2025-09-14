using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Data
{
    public interface iPersonaRepository
    {
        List<Persona> GetAll();
        Persona GetById(int id);
        bool Save(Persona persona);

        bool Delete(int id);
    }
}
