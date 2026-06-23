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
                CREATE TABLE IF NOT EXISTS Livros
                (
                    Id TEXT PRIMARY KEY,
                    Titulo TEXT NOT NULL,
                    Autor TEXT NOT NULL,
                    AnoPublicacao INTEGER NOT NULL
                );
            ";

            connection.Execute(sql);
        }
    }
}