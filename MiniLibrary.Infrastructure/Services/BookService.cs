using Microsoft.EntityFrameworkCore;
using MiniLibrary.Application.DTOs.Book;
using MiniLibrary.Application.DTOs.Common;
using MiniLibrary.Application.Services;
using MiniLibrary.Infrastructure.Data;

namespace MiniLibrary.Infrastructure.Services;

public class BookService : IBookService
{
    public const string CacheKeyBooksAll = "books_all";
    public static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(30);

    private readonly AppDbContext _db;
    private readonly ICacheService _cache;

    public BookService(AppDbContext db, ICacheService cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<PagedResultDto<BookDto>> GetBooksAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        // Cache "books_all" for 30 seconds: use for first page when available
        if (page == 1)
        {
            var cached = _cache.Get<List<BookDto>>(CacheKeyBooksAll);
            if (cached != null)
            {
                var total = cached.Count;
                return new PagedResultDto<BookDto>
                {
                    Items = cached.Take(pageSize).ToList(),
                    Page = 1,
                    PageSize = pageSize,
                    TotalCount = total
                };
            }
        }

        var query = _db.Books.AsNoTracking().OrderBy(b => b.Id);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Isbn = b.Isbn,
                IsAvailable = b.IsAvailable
            })
            .ToListAsync(cancellationToken);

        // Populate cache for 30 seconds when serving first page
        if (page == 1)
        {
            var allBooks = await query.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Isbn = b.Isbn,
                IsAvailable = b.IsAvailable
            }).ToListAsync(cancellationToken);
            _cache.Set(CacheKeyBooksAll, allBooks, CacheDuration);
        }

        return new PagedResultDto<BookDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<BookDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await _db.Books.AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Isbn = b.Isbn,
                IsAvailable = b.IsAvailable
            })
            .FirstOrDefaultAsync(cancellationToken);
        return book;
    }

    public async Task<BookDto?> CreateAsync(CreateBookRequestDto request, CancellationToken cancellationToken = default)
    {
        var book = new Domain.Book
        {
            Title = request.Title,
            Author = request.Author,
            Isbn = request.Isbn,
            IsAvailable = true
        };
        _db.Books.Add(book);
        await _db.SaveChangesAsync(cancellationToken);
        _cache.Remove(CacheKeyBooksAll);
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Isbn = book.Isbn,
            IsAvailable = book.IsAvailable
        };
    }

    public async Task<bool> SoftDeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (book == null) return false;
        _db.Books.Remove(book); // SaveChanges will convert to soft delete
        await _db.SaveChangesAsync(cancellationToken);
        _cache.Remove(CacheKeyBooksAll);
        return true;
    }
}
