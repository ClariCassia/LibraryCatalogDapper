using Dapper;
using Microsoft.Data.Sqlite;

namespace LibraryCatalogDapper.Data
{
    public class DatabaseSetup
    {
        public static void ConfigureDatabase(string connectionString)
        {
            using var connection = new SqliteConnection(connectionString);

            var sql = @"
                CREATE TABLE IF NOT EXISTS Books
                (
                   Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Author TEXT NOT NULL,
                    PublicationYear INTEGER NOT NULL
                );
            ";

            connection.Execute(sql);
        }
    }
}