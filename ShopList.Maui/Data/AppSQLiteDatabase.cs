using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic;
using ShopList.Maui.Data.Configuration;
using ShopList.Maui.Models;

namespace ShopList.Maui.Data
{
    public static class AppSQLiteDataBase
    {
        public static async Task  InitializeDataBaseAsync()
        {
            using var connection = new SqliteConnection($"Data Source ={Constant.DatabasePath}");   

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            command.CommandText =
            @"CREATE TABLE IF NOT EXISTS ShopListItems (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                Nombre NVARCHAR(64) NOT NULL,
                Cantidad INTEGER NOT NULL DEFAULT 1,
                Comprado INTEGER NOT NULL DEFAULT 0
            )";

            await command.ExecuteNonQueryAsync();
        }

        public static async Task<IEnumerable<ShopListItem>> GetAllAsync()
        {
            using var connection = new SqliteConnection($"Data Source={Constant.DatabasePath}");

            await connection.OpenAsync();

            using var query = connection.CreateCommand();
            query.CommandText = "SELECT * FROM ShopListItems";

            using var reader = await query.ExecuteReaderAsync();

            var items = new List<ShopListItem>();

            while (await reader.ReadAsync())
            {
                var item = new ShopListItem
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    Comprado = reader.GetInt32(3) == 0 ? false : true,
                };

                items.Add(item);
            }

            return items;
        }
        public static async Task AddAsync(ShopListItem item)
        {
            using var connection = new SqliteConnection($"Data Source={Constant.DatabasePath}");
            await connection.OpenAsync();

            using var query = connection.CreateCommand();
            query.CommandText = 
                @"INSERT INTO ShopListItems 
                  (Nombre, Cantidad, Comprado)
                  VALUES ($Nombre, $Cantidad, $Comprado)";

            query.Parameters.AddWithValue("$Nombre", item.Nombre);
            query.Parameters.AddWithValue("$Cantidad", item.Cantidad);
            query.Parameters.AddWithValue("$Comprado", item.Comprado);

            await query.ExecuteNonQueryAsync();
        }
    }
}