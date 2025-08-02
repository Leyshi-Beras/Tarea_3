using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

public class CrudManager
{
    private string connectionString = "Server=localhost;Database=crud_productos_db;Uid=root;Pwd=tu_contraseña;";

    // Método para crear un nuevo producto
    public void CreateProducto(string nombre, decimal precio, int stock)
    {
        using (var connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            string query = "INSERT INTO productos (nombre, precio, stock) VALUES (@nombre, @precio, @stock)";
            using (var cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@precio", precio);
                cmd.Parameters.AddWithValue("@stock", stock);
                cmd.ExecuteNonQuery();
                Console.WriteLine("Producto creado con éxito.");
            }
        }
    }
}