using System;
using System.Data.SqlClient;
using System.Linq;
using Negocio.Core.services;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Data;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Services;

namespace Negocio.Core.services
{
    public class FacturaService : iFacturaService
    {
        private readonly iFacturaRepository _facRep;
        private readonly iArticuloRepository _artRep;


        public FacturaService(iFacturaRepository fac, iArticuloRepository art)
        {
            _facRep = fac;
            _artRep = art;
        }

        public void AgregarItem(Factura f, int id_Articulo, int cantidad)

        {
            var art = _artRep.GetById(id_Articulo);
            if (art == null)
            {
                throw new Exception("No se encontró el articulo");

            }

            var ya = f.Detalles.FirstOrDefault(d => d.Id_Articulo == id_Articulo);
            if (ya != null) ya.Cantidad += cantidad;
            else f.Detalles.Add(new DetalleFactura
            {
                Id_Articulo = id_Articulo,
                Cantidad = cantidad,
                PrecioUnitario = art.PrecioUnitario
            });
        }

        public bool Guardar(Factura f)
        {
            using (var uow = new UnitOfWork("Data Source=DESKTOP-CFTFTLN;Initial Catalog=PrimeraTarea;Integrated Security=True;"))
            {
                try
                {
                    uow.Begin();
                    f.NroFactura = _facRep.InsertarCabecera(f, uow.Connection, uow.Transaction);
                    foreach (var d in f.Detalles)
                    {
                        d.NroFactura = f.NroFactura;
                        _facRep.InsertarDetalle(d, uow.Connection, uow.Transaction);
                    }
                    uow.Commit();
                    return true;
                }
                catch
                {
                    uow.Rollback();
                    throw;
                }
            }
        }
        public Factura GetById(int nro)
        {
            using (var cn = new SqlConnection("Data Source=DESKTOP-CFTFTLN;Initial Catalog=PrimeraTarea;Integrated Security=True;"))
            {
                cn.Open();
                // tu repo acepta tx = null, perfecto
                return _facRep.GetById(nro, cn, null);
            }
        }

    }
}
        