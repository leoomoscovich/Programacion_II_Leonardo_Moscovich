using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Data;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Services
{
    public class PersonaService
    {
        public PersonaRepository _repository;

        public PersonaService()
        {
            _repository = new PersonaRepository();
        }
    }
}
