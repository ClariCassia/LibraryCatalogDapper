using LibraryCatalogDapper.Models;
using LibraryCatalogDapper.Repositories;

namespace LibraryCatalogDapper.Endpoints;

public static class BookEndpoints
{
    public static void MapBookEndpoints(this WebApplication app)
    {
        app.MapGet("/books", async (IBookRepository repository) =>
        {
            var books = await repository.GetAllAsync();
            return Results.Ok(books);
        });

        app.MapGet("/books/{id}", async (Guid id, IBookRepository repository) =>
        {
            var book = await repository.GetByIdAsync(id);
            return book is not null ? Results.Ok(book) : Results.NotFound();
        });

        app.MapPost("/books", async (Book book, IBookRepository repository) =>
        {
            await repository.CreateAsync(book);
            return Results.Created($"/books/{book.Id}", book);
        });

        app.MapPut("/books/{id}", async (Guid id, Book book, IBookRepository repository) =>
        {
            book.Id = id;
            await repository.UpdateAsync(book);
            return Results.NoContent();
        });

        app.MapDelete("/books/{id}", async (Guid id, IBookRepository repository) =>
        {
            await repository.DeleteAsync(id);
            return Results.NoContent();
        });
    }
}