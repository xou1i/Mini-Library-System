using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniLibrary.Domain;

namespace MiniLibrary.Infrastructure.Data.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Author).HasMaxLength(200);
        builder.Property(e => e.Isbn).HasMaxLength(50);
        builder.HasMany(e => e.Loans).WithOne(e => e.Book).HasForeignKey(e => e.BookId);
    }
}
