using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Data
{
    public class FormaPagoRepository
    {
        List<FormaPago> GetAll()
        {
            { 
                SqlConnection con = new SqlConnection(Properties.Resources.CadenaConexion);
                SqlCommand cmd = new SqlCommand("SELECT Id_FormaPago, nombre FROM FormaPago", con);
                var formasPago = new List<FormaPago>();

                con.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var forma = new FormaPago
                        {
                            pId_forma = Convert.ToInt32(dr["Id_FormaPago"]),
                            pNombre = dr["nombre"].ToString()
                        };

                        formasPago.Add(forma);
                    }
                }
                return formasPago;
            }
        }
    }
}
