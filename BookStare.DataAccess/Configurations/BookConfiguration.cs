using BookStore.Core.Model;
using BookStare.DataAccess.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStare.DataAccess.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<BookEntity>
    {
        public void Configure(EntityTypeBuilder<BookEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .HasMaxLength(Book.MAX_TITLE_LENGHT)
                .IsRequired();

            builder.Property(x => x.Description)
               .IsRequired();

            builder.Property(x => x.Price)
               .IsRequired();
        }
    }
}
