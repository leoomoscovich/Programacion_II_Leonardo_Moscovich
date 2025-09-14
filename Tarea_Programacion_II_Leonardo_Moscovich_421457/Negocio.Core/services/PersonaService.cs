using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Negocio.Core.services;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Data;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Services
{
    public class PersonaService : IPersonaService
    {
        private readonly iPersonaRepository _repo;

        public PersonaService(iPersonaRepository repo)

        {
            _repo = repo;
           
        }

        public IEnumerable<Persona> GetAll()
        {
            return _repo.GetAll();
        }

        public Persona GetById(int id)
        {
            return _repo.GetById(id);
        }

        public bool Update(int id, Persona persona)
        {
            persona.Id = id;
            return _repo.Save(persona);
        }

        public bool Delete(int id)
        {
            return _repo.Delete(id);
        }
    

    public PersonaRepository _repository;

        public PersonaService()
        {
            _repository = new PersonaRepository();
        }

    }
}
