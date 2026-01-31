using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniLibrary.Application.DTOs.Book;
using MiniLibrary.Application.DTOs.Common;
using MiniLibrary.Application.Services;

namespace MiniLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    /// <summary>Get a paginated list of books. Results may be served from cache (30s).</summary>
    /// <param name="page">Page number (default 1).</param>
    /// <param name="pageSize">Page size (default 10).</param>
    /// <response code="200">Returns paginated books.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<BookDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResultDto<BookDto>>>> GetBooks(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _bookService.GetBooksAsync(page, pageSize, cancellationToken);
        return Ok(ApiResponse<PagedResultDto<BookDto>>.Ok(result));
    }

    /// <summary>Get a book by id.</summary>
    /// <param name="id">Book id.</param>
    /// <response code="200">Returns the book.</response>
    /// <response code="404">Book not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<BookDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var book = await _bookService.GetByIdAsync(id, cancellationToken);
        if (book == null)
            return NotFound(ApiResponse<BookDto>.Fail("Book not found."));
        return Ok(ApiResponse<BookDto>.Ok(book));
    }

    /// <summary>Add a new book. Admin only.</summary>
    /// <param name="request">Title, optional author and ISBN.</param>
    /// <response code="201">Book created.</response>
    /// <response code="403">Forbidden – not Admin.</response>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<BookDto>>> Create([FromBody] CreateBookRequestDto request, CancellationToken cancellationToken)
    {
        if (request == null)
            return BadRequest(ApiResponse<BookDto>.Fail("Request body is required."));

        var book = await _bookService.CreateAsync(request, cancellationToken);
        if (book == null)
            return BadRequest(ApiResponse<BookDto>.Fail("Failed to create book."));

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, ApiResponse<BookDto>.Ok(book));
    }

    /// <summary>Soft-delete a book. Admin only. Record is not removed from DB.</summary>
    /// <param name="id">Book id.</param>
    /// <response code="204">Deleted.</response>
    /// <response code="404">Book not found.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _bookService.SoftDeleteAsync(id, cancellationToken);
        if (!deleted)
            return NotFound(ApiResponse<object>.Fail("Book not found."));
        return NoContent();
    }
}
