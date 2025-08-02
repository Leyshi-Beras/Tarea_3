using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

static void DeleteProducto(int id)
{
    using (var connection = new MySqlConnection(connectionString))
    {
        connection.Open();
        string query = "DELETE FROM productos WHERE id = @id";
        using (var cmd = new MySqlCommand(query, connection))
        {
            cmd.Parameters.AddWithValue("@id", id);
            int rowsAffected = cmd.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                Console.WriteLine("🗑️ Producto eliminado con éxito.");
            }
            else
            {
                Console.WriteLine("❌ No se encontró el producto con ese ID.");
            }
        }
    }
}