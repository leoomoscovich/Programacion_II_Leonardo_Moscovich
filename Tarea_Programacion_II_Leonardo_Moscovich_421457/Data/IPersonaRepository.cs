using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Data
{
    public partial class IPersonaRepository : Component
    {
        public IPersonaRepository()
        {
            InitializeComponent();
        }

        public IPersonaRepository(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }
    }
}
