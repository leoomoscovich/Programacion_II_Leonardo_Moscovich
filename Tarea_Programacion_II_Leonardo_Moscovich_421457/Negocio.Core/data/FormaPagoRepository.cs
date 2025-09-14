using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Data
{
    public class FormaPagoRepository : iFormaPagoRepository
    {
        public List<FormaPago> GetAll()
        {
            { 
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-CFTFTLN;Initial Catalog=PrimeraTarea;Integrated Security=True;");
                SqlCommand cmd = new SqlCommand("SELECT Id_Forma, nombre FROM FormaPago", con);
                var formasPago = new List<FormaPago>();

                con.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var forma = new FormaPago
                        {
                            Id_Forma = Convert.ToInt32(dr["Id_FormaPago"]),
                            Nombre = dr["nombre"].ToString()
                        };

                        formasPago.Add(forma);
                    }
                }
                return formasPago;
            }
        }


        //Metodo GetById hecho con un constructor SIN parametros
        public FormaPago GetById(int id)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-CFTFTLN;Initial Catalog=PrimeraTarea;Integrated Security=True;");
            SqlCommand cmd = new SqlCommand("SELECT Id_FormaPago, nombre FROM FormaPago WHERE Id_FormaPago = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            try
            {
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    FormaPago forma = new FormaPago
                    {
                        Id_Forma = Convert.ToInt32(dr["Id_FormaPago"]),
                        Nombre = dr["nombre"].ToString()
                    };
                    return forma;
                }
                else
                {
                    return null;
                }
            }
            finally
            {
                if (conn.State != System.Data.ConnectionState.Closed) conn.Close();
                
            }
            
        }

    }
}
