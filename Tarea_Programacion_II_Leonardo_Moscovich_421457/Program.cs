using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Persona> personas = new List<Persona>
            {
                new Clientes("Leonardo Moscovich", "Calle Falsa 123", "123456789", "leoomoscovich@gmail.com"),
                new Clientes("Juan Perez", "Avenida Siempre Viva 456", "987654321", "juancito123@gmail.com")
            };

            foreach (var persona in personas)
            {
                persona.MostrarInformacion();
            }
        }
    }

    public class Articulos
    {
        private string nombre;
        private double precioUnitario;
        public string pNombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public double pPrecioUnitario
        {
            get { return precioUnitario; }
            set { precioUnitario = value; }
        }


    }

    public class FormaPago
    {
        private string nombre;
        public string pNombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

    }

    public class  DetalleFactura
    {
        private Articulos articulo;
        private int cantidad;
        public Articulos pArticulo
        {
            get { return articulo; }
            set { articulo = value; }
        }
        public int pCantidad
        {
            get { return cantidad; }
            set { cantidad = value; }
        }

        public double CalcularTotal()
        { 
            return articulo.pPrecioUnitario * cantidad;
        }
    }

 






}
