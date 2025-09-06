using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Data
{
    public interface iFacturaRepository
    {
        int InsertarCabecera(Factura factura, SqlConnection conn, SqlTransaction tx);
        bool InsertarDetalle(DetalleFactura detalle, SqlConnection conn, SqlTransaction tx);
        Factura GetById(int id, SqlConnection conn, SqlTransaction tx = null);
    }
}
