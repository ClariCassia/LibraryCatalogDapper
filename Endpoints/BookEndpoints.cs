using LibraryCatalogDapper.DTOs;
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

        app.MapGet("/books/{id:int}", async (
            int id,
            IBookRepository repository) =>
        {
            var book = await repository.GetByIdAsync(id);

            return book is not null
                ? Results.Ok(book)
                : Results.NotFound();
        });

      
        app.MapPost("/books", async (BookRequestDTO bookDto, IBookRepository repository) =>
        {
            
            var book = new Book
            {
                Title = bookDto.Title,
                Author = bookDto.Author,
                PublicationYear = bookDto.PublicationYear
            };

            
            await repository.CreateAsync(book);

            
            return Results.Created($"/books/{book.Id}", book);
        });

        
        app.MapPut("/books/{id}", async (int id, BookRequestDTO bookDto, IBookRepository repository) =>
        {
           
            var existingBook = await repository.GetByIdAsync(id);
            if (existingBook is null)
            {
                return Results.NotFound();
            }

        
            var bookToUpdate = new Book
            {
                Id = id, 
                Title = bookDto.Title,
                Author = bookDto.Author,
                PublicationYear = bookDto.PublicationYear
            };

            
            await repository.UpdateAsync(bookToUpdate);

     
            return Results.NoContent();
        });

        app.MapDelete("/books/{id:int}", async (
            int id,
            IBookRepository repository) =>
        {
            await repository.DeleteAsync(id);

            return Results.NoContent();
        });
    }
}