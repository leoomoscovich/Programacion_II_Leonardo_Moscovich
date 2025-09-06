using System;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Data;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Domain;
using Tarea_Programacion_II_Leonardo_Moscovich_421457.Services;

namespace Tarea_Programacion_II_Leonardo_Moscovich_421457
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var artRepo = new ArticuloRepository();
            var cliRepo = new PersonaRepository();
            var formaRepo = new FormaPagoRepository();
            var facRepo = new FacturaRepository();
            var facService = new FacturaService(facRepo, artRepo);

            while (true)
            {
                Console.WriteLine("\n=== Menú Principal ===");
                Console.WriteLine("1 - Listar Clientes");
                Console.WriteLine("2 - Listar Artículos");
                Console.WriteLine("3 - Listar Formas de Pago");
                Console.WriteLine("4 - Nueva Factura");
                Console.WriteLine("5 - Ver Factura");
                Console.WriteLine("0 - Salir");
                Console.Write("Opción: ");

                var op = Console.ReadLine();
                if (op == "0") break;

                switch (op)
                {
                    case "1":
                        foreach (var c in cliRepo.GetAll())
                            Console.WriteLine($"{c.Id} - {c.Nombre} {c.Apellido} - {c.Email}");
                        break;

                    case "2":
                        foreach (var a in artRepo.GetAll())
                            Console.WriteLine($"{a.Id_Articulo} - {a.Nombre} (${a.PrecioUnitario})");
                        break;

                    case "3":
                        foreach (var f in formaRepo.GetAll())
                            Console.WriteLine($"{f.Id_Forma} - {f.Nombre}");
                        break;

                    case "4":
                        var factura = new Factura
                        { Fecha = DateTime.Now };
                        Console.Write("Id Cliente: "); factura.IdCliente = int.Parse(Console.ReadLine());
                        Console.Write("Id FormaPago: "); factura.IdFormaPago = int.Parse(Console.ReadLine());

                        while (true)
                        {
                            Console.Write("Id Artículo (0 fin): ");
                            int idA = int.Parse(Console.ReadLine());
                            if (idA == 0) break;

                            Console.Write("Cantidad: ");
                            int cant = int.Parse(Console.ReadLine());

                            facService.AgregarItem(factura, idA, cant);
                        }

                        facService.Guardar(factura);
                        Console.WriteLine($"Factura {factura.NroFactura} guardada!");
                        break;



                        while (true)
                        {
                            Console.Write("Id Artículo (0 fin): ");
                            int idA = int.Parse(Console.ReadLine());
                            if (idA == 0) break;

                            Console.Write("Cantidad: ");
                            int cant = int.Parse(Console.ReadLine());

                            facService.AgregarItem(factura, idA, cant);
                        }

                        facService.Guardar(factura);
                        Console.WriteLine($"Factura {factura.NroFactura} guardada!");
                        break;

                    case "5":
                        Console.Write("Nro factura: ");
                        int nro = int.Parse(Console.ReadLine());
                        using (var uow = new UnitOfWork(Properties.Resources.CadenaConexion))
                        {
                            var f = facRepo.GetById(nro, uow.Connection);
                            if (f == null) { Console.WriteLine("No existe."); break; }

                            Console.WriteLine($"Factura {f.NroFactura} | Fecha: {f.Fecha:d} | Cliente: {f.IdCliente} | FormaPago: {f.IdFormaPago}");
                            foreach (var d in f.Detalles)
                                Console.WriteLine($"   Art:{d.Id_Articulo} Cant:{d.Cantidad} Precio:{d.PrecioUnitario}");
                        }
                        break;
                }
            }
        }
    }
}
