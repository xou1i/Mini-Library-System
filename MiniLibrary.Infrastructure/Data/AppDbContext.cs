using Microsoft.EntityFrameworkCore;
using MiniLibrary.Domain;

namespace MiniLibrary.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Global query filter: ignore soft-deleted records
        modelBuilder.Entity<User>().HasQueryFilter(e => e.IsDeleted != true);
        modelBuilder.Entity<Book>().HasQueryFilter(e => e.IsDeleted != true);
    }

    public override int SaveChanges()
    {
        UpdateAuditFields();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateAuditFields()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Modified || e.State == EntityState.Added);

        foreach (var entry in entries)
        {
            if (entry.Entity is IAuditable auditable)
            {
                auditable.UpdatedAt = DateTime.UtcNow;
                if (entry.State == EntityState.Modified)
                    auditable.Changes = $"Updated at {DateTime.UtcNow:O}";
            }

            if (entry.Entity is ISoftDeletable softDeletable && entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                softDeletable.IsDeleted = true;
                softDeletable.DeletedAt = DateTime.UtcNow;
                if (entry.Entity is IAuditable a)
                {
                    a.UpdatedAt = DateTime.UtcNow;
                    a.Changes = "Soft deleted";
                }
            }
        }
    }
}
