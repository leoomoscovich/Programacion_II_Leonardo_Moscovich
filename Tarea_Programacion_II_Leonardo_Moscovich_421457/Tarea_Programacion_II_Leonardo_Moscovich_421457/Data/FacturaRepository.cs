using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Data
{
    public class FacturaRepository :iFacturaRepository
    {
        public int InsertarCabecera(Factura factura, SqlConnection conn, SqlTransaction tx)
        {
            var cmd = new SqlCommand("INSERT INTO Facturas (id_Cliente, Id_FormaPago, Fecha) " +
                "VALUES (@id_Cliente, @formaPago, @fecha); " +
                "SELECT SCOPE_IDENTITY()", conn, tx);

            cmd.Parameters.AddWithValue("@id_Cliente", factura.IdCliente);
            cmd.Parameters.AddWithValue("@formaPago", factura.IdFormaPago);
            cmd.Parameters.AddWithValue("@fecha", factura.Fecha);
            return Convert.ToInt32(cmd.ExecuteScalar());



        }

        public bool InsertarDetalle(DetalleFactura detalle, SqlConnection conn, SqlTransaction tx)
        {
            var cmd = new SqlCommand("INSERT INTO DetalleFactura (nroFactura, id_articulo, cantidad, precioUnitario) " +
                "VALUES (@nroFactura, @id_articulo, @cantidad, @precioUnitario)", conn, tx);
            cmd.Parameters.AddWithValue("@id_Factura", detalle.NroFactura);
            cmd.Parameters.AddWithValue("@id_Articulo", detalle.Id_Articulo);
            cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
            cmd.Parameters.AddWithValue("@precio_Unitario", detalle.PrecioUnitario);
            return cmd.ExecuteNonQuery() > 0;
        }

        public Factura GetById(int id, SqlConnection conn, SqlTransaction tx = null)
        {
            var cmd = new SqlCommand("SELECT nroFactura, id_Cliente, formaPago, fecha FROM Facturas WHERE nroFactura = @id", conn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            using (var dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    


                    Factura factura = new Factura(
                        Convert.ToInt32(dr["nroFactura"]),
                        Convert.ToDateTime(dr["fecha"]),
                        Convert.ToInt32(dr["id_Cliente"]),
                        Convert.ToInt32(dr["formaPago"])

                        );
                    return factura;
                }
                else
                {
                    return null; // no encontró nada
                }
            }
        }
    }
}
