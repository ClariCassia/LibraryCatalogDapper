using LibraryCatalogDapper.Models;

namespace LibraryCatalogDapper.Repositories
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();

        Task<Book?> GetByIdAsync(Guid id);

        Task CreateAsync(Book book);

        Task UpdateAsync(Book book);

        Task DeleteAsync(Guid id);
    }
}