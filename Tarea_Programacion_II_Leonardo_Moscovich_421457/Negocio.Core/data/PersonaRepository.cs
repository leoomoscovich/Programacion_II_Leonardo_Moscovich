using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Azure.Amqp.Framing;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Data
{
    public class PersonaRepository : iPersonaRepository
    {

        //Metodo para eliminar un cliente por id
        public bool Delete(int id)
        {
            using (SqlConnection cn = new SqlConnection("Data Source=DESKTOP-CFTFTLN;Initial Catalog=PrimeraTarea;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand(
                    "delete from Cliente where id_Cliente = @id", cn);
                cmd.Parameters.AddWithValue("@id", id);

                try
                {
                    cn.Open();
                    return cmd.ExecuteNonQuery() == 1;
                }
                finally
                {
                    if (cn.State != ConnectionState.Closed) cn.Close();
                }
            }
        }


        public List<Persona> GetAll()
        {

            var list = new List<Persona>();
            //Crear la conexion
             var cn = new SqlConnection("Data Source=DESKTOP-CFTFTLN;Initial Catalog=PrimeraTarea;Integrated Security=True;");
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

        //Metodo para buscar un cliente por id
        public Persona GetById(int id)
        {
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-CFTFTLN;Initial Catalog=PrimeraTarea;Integrated Security=True;");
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
        //Metodo para guardar un cliente (insertar o actualizar)
        public bool Save(Persona p)
        {
            using (SqlConnection cn = new SqlConnection("Data Source=DESKTOP-CFTFTLN;Initial Catalog=PrimeraTarea;Integrated Security=True;"))
            {
                SqlCommand cmd;
                try
                {
                    cn.Open();

                    if (p.Id == 0)
                    {
                        cmd = new SqlCommand(@"
                    insert into Cliente (nombre, apellido, email, telefono, estado_civil)
                    values (@nombre, @apellido, @email, @telefono, @estado_civil);
                    select cast(scope_identity() as int);", cn);

                        cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                        cmd.Parameters.AddWithValue("@apellido", p.Apellido);
                        cmd.Parameters.AddWithValue("@email", p.Email);
                        cmd.Parameters.AddWithValue("@telefono", p.Telefono);
                        cmd.Parameters.AddWithValue("@estado_civil", p.Estado_Civil);


                        //No entiendo muy bien que hace, trabaja con el id y deuelve 1 sola columna creo 
                        object id = cmd.ExecuteScalar();
                        p.Id = Convert.ToInt32(id);
                        return true;
                    }
                    else
                    {
                        cmd = new SqlCommand(@"
                    update Cliente
                       set nombre = @nombre,
                           apellido = @apellido,
                           email = @email,
                           telefono = @telefono,
                           estado_civil = @estado_civil
                     where id_Cliente = @id", cn);

                        cmd.Parameters.AddWithValue("@id", p.Id);
                        cmd.Parameters.AddWithValue("@nombre", p.Nombre);
                        cmd.Parameters.AddWithValue("@apellido", p.Apellido);
                        cmd.Parameters.AddWithValue("@email", p.Email);
                        cmd.Parameters.AddWithValue("@telefono", p.Telefono);
                        cmd.Parameters.AddWithValue("@estado_civil", p.Estado_Civil);

                        return cmd.ExecuteNonQuery() == 1;
                    }
                }
                finally
                {
                    if (cn.State != ConnectionState.Closed) cn.Close();
                }
            }
        }

    }
}
