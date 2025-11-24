using System;
using System.Collections.Generic;
using System.Linq;

public class Program
{
    
    private static List<Producto> productos = new List<Producto>();
    private static int nextId = 1; 

    public static void Main(string[] args)
    {
        bool continuar = true;
        while (continuar)
        {
            MostrarMenu();
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    CrearProducto();
                    break;
                case "2":
                    MostrarProductos();
                    break;
                case "3":
                    ActualizarProducto();
                    break;
                case "4":
                    EliminarProducto();
                    break;
                case "5":
                    continuar = false;
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }
            Console.WriteLine("\n--- Presione Enter para continuar ---");
            Console.ReadLine();
        }
    }

    private static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("=== CRUD Simple de Productos en C# ===");
        Console.WriteLine("1. Crear Producto");
        Console.WriteLine("2. Mostrar Productos (Leer)");
        Console.WriteLine("3. Actualizar Producto");
        Console.WriteLine("4. Eliminar Producto");
        Console.WriteLine("5. Salir");
        Console.Write("Seleccione una opción: ");
    }

  

    // CREATE
    private static void CrearProducto()
    {
        Console.WriteLine("\n--- Crear Producto ---");
        var nuevoProducto = new Producto();

        nuevoProducto.Id = nextId++;

        Console.Write("Ingrese Nombre del Producto: ");
        nuevoProducto.Nombre = Console.ReadLine();

        Console.Write("Ingrese Precio del Producto: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal precio))
        {
            nuevoProducto.Precio = precio;
        }
        else
        {
            Console.WriteLine("Error: El precio ingresado no es válido. Se establecerá en 0.");
            nuevoProducto.Precio = 0;
        }

        productos.Add(nuevoProducto);
        Console.WriteLine($"Producto Creado con ID: {nuevoProducto.Id}");
    }

    // READ
    private static void MostrarProductos()
    {
        Console.WriteLine("\n--- Listado de Productos ---");
        if (productos.Any())
        {
            foreach (var p in productos)
            {
                Console.WriteLine(p);
            }
        }
        else
        {
            Console.WriteLine("No hay productos registrados.");
        }
    }

    // UPDATE
    private static void ActualizarProducto()
    {
        Console.WriteLine("\n--- Actualizar Producto ---");
        MostrarProductos();
        Console.Write("Ingrese el ID del producto a actualizar: ");

        if (int.TryParse(Console.ReadLine(), out int idBuscado))
        {
            
            var productoAActualizar = productos.FirstOrDefault(p => p.Id == idBuscado);

            if (productoAActualizar != null)
            {
                Console.WriteLine($"Producto encontrado: {productoAActualizar}");

                Console.Write($"Nuevo Nombre (deje vacío para mantener actual: '{productoAActualizar.Nombre}'): ");
                string nuevoNombre = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nuevoNombre))
                {
                    productoAActualizar.Nombre = nuevoNombre;
                }

                Console.Write($"Nuevo Precio (deje vacío para mantener actual: '{productoAActualizar.Precio:C}'): ");
                string inputPrecio = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(inputPrecio) && decimal.TryParse(inputPrecio, out decimal nuevoPrecio))
                {
                    productoAActualizar.Precio = nuevoPrecio;
                }

                Console.WriteLine("Producto actualizado con éxito.");
            }
            else
            {
                Console.WriteLine("Error: Producto no encontrado.");
            }
        }
        else
        {
            Console.WriteLine("Error: ID no válido.");
        }
    }

    // DELETE
    private static void EliminarProducto()
    {
        Console.WriteLine("\n--- Eliminar Producto ---");
        MostrarProductos();
        Console.Write("Ingrese el ID del producto a eliminar: ");

        if (int.TryParse(Console.ReadLine(), out int idBuscado))
        {
            
            int elementosEliminados = productos.RemoveAll(p => p.Id == idBuscado);

            if (elementosEliminados > 0)
            {
                Console.WriteLine("Producto eliminado con éxito.");
            }
            else
            {
                Console.WriteLine("Error: Producto no encontrado.");
            }
        }
        else
        {
            Console.WriteLine("Error: ID no válido.");
        }
    }
}