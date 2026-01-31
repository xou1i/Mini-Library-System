using MiniLibrary.Application.DTOs.Book;
using MiniLibrary.Application.DTOs.Common;

namespace MiniLibrary.Application.Services;

public interface IBookService
{
    Task<PagedResultDto<BookDto>> GetBooksAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<BookDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<BookDto?> CreateAsync(CreateBookRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> SoftDeleteAsync(int id, CancellationToken cancellationToken = default);
}
