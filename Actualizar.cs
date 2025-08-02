using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

static void UpdateProducto(int id, string nuevoNombre, decimal nuevoPrecio, int nuevoStock)
{
    using (var connection = new MySqlConnection(connectionString))
    {
        connection.Open();
        string query = "UPDATE productos SET nombre = @nombre, precio = @precio, stock = @stock WHERE id = @id";
        using (var cmd = new MySqlCommand(query, connection))
        {
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nombre", nuevoNombre);
            cmd.Parameters.AddWithValue("@precio", nuevoPrecio);
            cmd.Parameters.AddWithValue("@stock", nuevoStock);
            int rowsAffected = cmd.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                Console.WriteLine("🔄 Producto actualizado con éxito.");
            }
            else
            {
                Console.WriteLine("❌ No se encontró el producto con ese ID.");
            }
        }
    }
}
