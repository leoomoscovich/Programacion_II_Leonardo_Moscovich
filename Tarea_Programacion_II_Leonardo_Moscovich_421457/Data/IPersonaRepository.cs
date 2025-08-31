using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457.Data
{
    public partial class IPersonaRepositoryy : Component
    {
        public IPersonaRepositoryy()
        {
            InitializeComponent();
        }

        public IPersonaRepositoryy(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }
    }
}
