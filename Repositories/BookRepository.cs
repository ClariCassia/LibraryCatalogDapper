using Dapper;
using Microsoft.Data.Sqlite;
using LibraryCatalogDapper.Models;

namespace LibraryCatalogDapper.Repositories;

public class BookRepository : IBookRepository
{
    private readonly string _connectionString;

    public BookRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        using var connection = new SqliteConnection(_connectionString);

        const string sql = """
        SELECT
            Id,
            Title,
            Author,
            PublicationYear
        FROM Books;
        """;

        return await connection.QueryAsync<Book>(sql);
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        return await connection.QueryFirstOrDefaultAsync<Book>(
            "SELECT * FROM Books WHERE Id = @Id", new { Id = id });
    }

    public async Task CreateAsync(Book book)
    {
        using var connection = new SqliteConnection(_connectionString);

        var sql = """
            INSERT INTO Books ( Title, Author, PublicationYear)
            VALUES ( @Title, @Author, @PublicationYear)
        """;

        await connection.ExecuteAsync(sql, book);
    }

    public async Task UpdateAsync(Book book)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = """
            UPDATE Books
            SET Title = @Title, Author = @Author, PublicationYear = @PublicationYear
            WHERE Id = @Id
        """;

        await connection.ExecuteAsync(sql, book);
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.ExecuteAsync("DELETE FROM Books WHERE Id = @Id", new { Id = id });
    }
}