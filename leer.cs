using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

static List<string> ReadProductos()
{
    var productos = new List<string>();
    using (var connection = new MySqlConnection(connectionString))
    {
        connection.Open();
        string query = "SELECT id, nombre, precio, stock FROM productos";
        using (var cmd = new MySqlCommand(query, connection))
        {
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    productos.Add($"ID: {reader["id"]}, Nombre: {reader["nombre"]}, Precio: {reader["precio"]}, Stock: {reader["stock"]}");
                }
            }
        }
    }
    return productos;
}