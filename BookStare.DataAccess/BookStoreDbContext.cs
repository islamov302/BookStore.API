using BookStare.DataAccess.Entites;
using Microsoft.EntityFrameworkCore;

namespace BookStare.DataAccess
{
    public sealed class BookStoreDbContext : DbContext
    {
        public BookStoreDbContext(DbContextOptions<BookStoreDbContext> options)
            : base (options)
        {

        }

        public DbSet<BookEntity> Books { get; set; }
    }
}
