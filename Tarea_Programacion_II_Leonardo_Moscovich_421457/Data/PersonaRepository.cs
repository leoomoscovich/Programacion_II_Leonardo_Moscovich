using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Data
{
    public class PersonaRepository : iPersonaRepository
    {
        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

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


        public Persona GetById(int id)
        {
            SqlConnection cn = new SqlConnection(Properties.Resources.CadenaConexion);
            SqlCommand cmd = new SqlCommand(
                @"select id_Cliente, nombre, apellido, email, telefono, estado_civil
          from Cliente
          where id_Cliente = @id", cn);

            cmd.Parameters.AddWithValue("@id", id);

            SqlDataReader dr = null;

            try
            {
                cn.Open();
                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Clientes c = new Clientes(
                        Convert.ToInt32(dr["id_Cliente"]),
                        dr["nombre"].ToString(),
                        dr["apellido"].ToString(),
                        dr["telefono"].ToString(),
                        dr["email"].ToString(),
                        dr["estado_civil"].ToString()
);

                    return c;
                }
                else
                {
                    return null; // no encontró nada
                }
            }
            finally
            {
                if (dr != null)
                {
                    dr.Close();
                };
                
            }
        }

        public bool Save(Persona persona)
        {
            throw new NotImplementedException();
        }
    }
}
