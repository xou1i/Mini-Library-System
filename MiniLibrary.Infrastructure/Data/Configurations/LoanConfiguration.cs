using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniLibrary.Domain;

namespace MiniLibrary.Infrastructure.Data.Configurations;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.BorrowedAt).IsRequired();
        builder.HasOne(e => e.User).WithMany(e => e.Loans).HasForeignKey(e => e.UserId);
        builder.HasOne(e => e.Book).WithMany(e => e.Loans).HasForeignKey(e => e.BookId);
    }
}
