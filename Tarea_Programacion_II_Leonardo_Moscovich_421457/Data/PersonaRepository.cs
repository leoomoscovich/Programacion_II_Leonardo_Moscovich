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
            //Crear la conexion
            var cn = new SqlConnection(Properties.Resources.CadenaConexion);
            //Crear el comando
            var cmd = new SqlCommand(@"
                select id_Cliente, nombre, apellido, email, telefono, estado_civil
                from cliente ", cn);

            //Abrir conexion
            cn.Open();

            //Ejecutar el comando y mapear filas 

            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    var cliente = new Clientes(
                        Convert.ToInt32(dr["id_Cliente"]),
                        dr["nombre"].ToString(),
                        dr["apellido"].ToString(),
                        dr["email"].ToString(),
                        dr["telefono"].ToString(),
                        dr["estado_civil"].ToString()
                        );
                    
                    list.Add(cliente);
                }
            }
            return list;
        }
    }
}
