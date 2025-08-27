using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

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
    // Cambia la clase Persona de internal a public para que coincida la accesibilidad con Clientes
    public abstract class Persona
    {
        
        public string NombreCompleto
        { get; set; }
        public string Direccion
        { get; set; }
        public string Telefono
        { get; set; }
        public string Email
        { get; set; }
        public Persona(string nombreCompleto, string direccion, string telefono, string email)
        {
            if (string.IsNullOrEmpty(NombreCompleto))
                throw new ArgumentException("El nombre no puede estar vacío.");
            nombreCompleto = NombreCompleto;
            direccion = Direccion;
            telefono = Telefono;
            email = Email;
        }

        public abstract void MostrarInformacion();
    }

    public class Clientes:Persona
    {
        public Clientes(string nombreCompleto, string direccion, string telefono, string email)
            : base(nombreCompleto, direccion, telefono, email)
        { 

        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"Nombre: {NombreCompleto}, Dirección: {Direccion}, Teléfono: {Telefono}, Email: {Email}");
        }

       
    }



}
