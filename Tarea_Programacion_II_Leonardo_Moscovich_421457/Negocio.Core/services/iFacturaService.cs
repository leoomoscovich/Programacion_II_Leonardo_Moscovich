using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Negocio.Core.services
{
    public interface iFacturaService
    {
        
        
        bool Guardar(Factura factura);
        
    }
}
