using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        CrudManager crud = new CrudManager();

        Console.WriteLine("### CRUD de Productos ###");
        
        // Operación CREATE
        crud.CreateProducto("Laptop", 1200.50m, 5);
        crud.CreateProducto("Mouse", 25.00m, 50);

        // Operación READ
        Console.WriteLine("\n--- Productos en la Base de Datos ---");
        List<string> productos = crud.ReadProductos();
        foreach (var p in productos)
        {
            Console.WriteLine(p);
        }

        // Operación UPDATE (Actualizar el precio de la Laptop con ID 1)
        Console.WriteLine("\n--- Actualizando producto (ID 1) ---");
        crud.UpdateProducto(1, "Laptop Pro", 1500.00m, 4);

        // Ver el resultado del UPDATE
        Console.WriteLine("\n--- Productos después de la actualización ---");
        productos = crud.ReadProductos();
        foreach (var p in productos)
        {
            Console.WriteLine(p);
        }

        // Operación DELETE (Eliminar el Mouse con ID 2)
        Console.WriteLine("\n--- Eliminando producto (ID 2) ---");
        crud.DeleteProducto(2);

        // Ver el resultado del DELETE
        Console.WriteLine("\n--- Productos después de la eliminación ---");
        productos = crud.ReadProductos();
        foreach (var p in productos)
        {
            Console.WriteLine(p);
        }
        
        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}