using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Data
{
    public class PersonaRepository : iPersonaRepository
    {
        public List<Persona> GetAll()
        {

            var list = new List<Persona>();
            var cn = new SqlConnection(Properties.Resources.CadenaConexion);
            var cmd = new SqlCommand(@"
                select id, nombre, apellido, email, telefono, estado_civil
                from cliente ", cn);
            var datahelper = DataHelper.Instance.CreateCommand(cn, cmd );


        }
}
