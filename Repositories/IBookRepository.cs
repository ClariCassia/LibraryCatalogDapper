using LibraryCatalogDapper.Models;

namespace LibraryCatalogDapper.Repositories
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();

        Task<Book?> GetByIdAsync(int id);

        Task CreateAsync(Book book);

        Task UpdateAsync(Book book);

        Task DeleteAsync(int id);
    }
}