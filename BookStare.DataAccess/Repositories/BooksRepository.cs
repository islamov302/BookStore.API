using BookStore.Core.Model;
using BookStare.Core.Abstractions;
using BookStare.DataAccess.Entites;
using Microsoft.EntityFrameworkCore;


namespace BookStare.DataAccess.Repositories
{
    public class BooksRepository : IBooksRepository
    {
        private readonly BookStoreDbContext _context;
        public BooksRepository(BookStoreDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetBooks()
        {
            var bookEntities = await _context.Books
                .AsNoTracking()
                .ToListAsync();

            var books = bookEntities
                .Select(b => Book.Create(b.Id, b.Title, b.Description, b.Price).Book)
                .ToList();

            return books;
        }

        public async Task<Guid> CreateBook(Book book)
        {
            var bookEntity = new BookEntity
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                Price = book.Price,
            };

            await _context.Books.AddAsync(bookEntity);
            await _context.SaveChangesAsync();

            return bookEntity.Id;
        }

        public async Task<Guid> UpdateBook(Guid id, string title, string description, decimal price)
        {
            await _context.Books.Where(x => x.Id == id).ExecuteUpdateAsync(e =>
            e.SetProperty(s => s.Title, title)
            .SetProperty(s => s.Description, description)
            .SetProperty(s => s.Price, price));

            return id;
        }

        public async Task<Guid> RemoveBook(Guid id)
        {

            await _context.Books.
                Where(x => x.Id == id).
                ExecuteDeleteAsync();

            return id;
        }
    }
}
