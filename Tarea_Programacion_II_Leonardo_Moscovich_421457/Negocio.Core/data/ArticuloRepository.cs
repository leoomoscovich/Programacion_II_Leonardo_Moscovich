using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Data
{
    public class ArticuloRepository : iArticuloRepository        
    {
        public List <Articulo> GetAll()
        {
            List<Articulo> articulos = new List<Articulo>();
            SqlConnection con = new SqlConnection(Properties.Resources.CadenaConexion);
            SqlCommand cmd = new SqlCommand("SELECT Id_Articulo, nombre, precio_unitario FROM Articulos", con);

            //Abro conexion 
            con.Open();

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())   
                {
                    Articulo articulo = new Articulo(
                        Convert.ToInt32(dr["Id_Articulo"]),
                        dr["nombre"].ToString(),
                        Convert.ToDecimal(dr["precio_unitario"])
                        );
                    articulos.Add(articulo);
                }
            }
            return articulos;

        }


        public Articulo GetById(int id)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-CFTFTLN;Initial Catalog=PrimeraTarea;Integrated Security=True;");
            SqlCommand cmd = new SqlCommand("SELECT Id_Articulo, nombre, precio_unitario FROM Articulos WHERE Id_Articulo = @id", conn);

            cmd.Parameters.AddWithValue("@id", id);

            try
            {
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                    {
                    Articulo articulo = new Articulo(
                        Convert.ToInt32(dr["Id_Articulo"]),
                        dr["nombre"].ToString(),
                        Convert.ToDecimal(dr["precio_unitario"])
                        );
                    return articulo;
                }
                else
                {
                    return null; // no encontró nada
                }
                {
                    
                }
            }
            finally
            {             
                if (conn != null)
                    conn.Close();
            }



        }


        

    }
}
