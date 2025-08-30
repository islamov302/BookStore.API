using BookStare.Core.Abstractions;
using BookStore.Core.Abstractions;
using BookStore.Core.Model;

namespace BookStore.Applications.Services
{
    public class BooksServices : IBooksServices
    {
        private readonly IBooksRepository _booksRepository;
        public BooksServices(IBooksRepository booksRepository)
        {
            _booksRepository = booksRepository;
        }

        public async Task<List<Book>> GetBooks()
        {
            return await _booksRepository.GetBooks();
        }

        public async Task<Guid> CreateBook(Book book)
        {
            return await _booksRepository.CreateBook(book);
        }

        public async Task<Guid> UpdateBook(Guid id, string title, string description, decimal price)
        {
            return await _booksRepository.UpdateBook(id,title,description,price);
        }

        public async Task<Guid> RemoveBook(Guid id)
        {
            return await _booksRepository.RemoveBook(id);
        }
    }
}
