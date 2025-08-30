using BookStore.Core.Model;


namespace BookStore.Core.Abstractions
{
    public interface IBooksServices
    {
        public  Task<List<Book>> GetBooks();
        public  Task<Guid> CreateBook(Book book);

        public  Task<Guid> UpdateBook(Guid id, string title, string description, decimal price);

        public  Task<Guid> RemoveBook(Guid id);

    }
}
