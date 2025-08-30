using BookStore.Core.Model;

namespace BookStare.Core.Abstractions
{
    public interface IBooksRepository
    {
        Task<List<Book>> GetBooks();
        Task<Guid> CreateBook(Book book);
        Task<Guid> UpdateBook(Guid id, string title, string description, decimal price);

        Task<Guid> RemoveBook(Guid id);
    }
}
