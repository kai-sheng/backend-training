using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

// [Route("books")]：這個類別裡的 API 網址都以 /books 開頭。
// [ApiController]：自動處理一些例行公事，例如請求的 JSON 格式不對時直接回 400。
[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly LibraryDbContext _db;

    // 建構式：系統建立這個 Controller 的時候，會把註冊過的 LibraryDbContext 傳進來。
    public BooksController(LibraryDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<BookResponse>>> GetAll(
        [FromQuery] string? keyword,
        [FromQuery] int? genreId,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1)
        {
            return BadRequest(new { message = "page 和 pageSize 必須大於 0" });
        }

        if (pageSize > 50)
        {
            pageSize = 50;
        }

        IQueryable<Book> query = _db.Books.Where(b => b.IsAvailable);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(b => b.Title.Contains(keyword));
        }

        if (genreId != null)
        {
            query = query.Where(b => b.GenreId == genreId);
        }

        switch (sort)
        {
            case "price_asc":
                query = query.OrderBy(b => b.Price);
                break;
            case "price_desc":
                query = query.OrderByDescending(b => b.Price);
                break;
            case "newest":
                query = query.OrderByDescending(b => b.CreatedAt);
                break;
            case null:
            case "":
                query = query.OrderBy(b => b.Id);
                break;
            default:
                return BadRequest(new { message = "sort 只能是 price_asc、price_desc、newest" });
        }

        // 先算總筆數（SELECT COUNT），再取這一頁（OFFSET ... FETCH）。兩次查詢。
        int total = await query.CountAsync();

        List<BookResponse> items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookResponse(b.Id, b.Title, b.GenreId, b.Genre!.Name, b.Price, b.Copies, b.CreatedAt))
            .ToListAsync();

        return new PagedResult<BookResponse> { Items = items, Total = total, Page = page, PageSize = pageSize };
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookResponse>> GetById(int id)
    {
        BookResponse? book = await _db.Books
            .Where(b => b.Id == id && b.IsAvailable)
            .Select(b => new BookResponse(b.Id, b.Title, b.GenreId, b.Genre!.Name, b.Price, b.Copies, b.CreatedAt))
            .FirstOrDefaultAsync();

        if (book == null)
        {
            return NotFound(new { message = $"找不到編號 {id} 的書" });
        }

        return book;
    }

    [Authorize(Roles = Roles.Librarian)]
    [HttpPost]
    public async Task<ActionResult<BookResponse>> Create(BookRequest request)
    {
        List<string> errors = BookValidator.Validate(request);
        Genre? genre = await _db.Genres.FirstOrDefaultAsync(g => g.Id == request.GenreId);
        if (genre == null)
        {
            errors.Add("類別不存在");
        }

        if (errors.Count > 0)
        {
            return BadRequest(new { errors });
        }

        Book book = new Book
        {
            Title = request.Title.Trim(),
            GenreId = request.GenreId,
            Price = request.Price,
            Copies = request.Copies,
            CreatedAt = DateTime.UtcNow,
        };
        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        BookResponse response = new BookResponse(book.Id, book.Title, book.GenreId, genre!.Name, book.Price, book.Copies, book.CreatedAt);

        // 201 Created，並在回應的 Location 標頭放上新資料的網址。
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, response);
    }

    [Authorize(Roles = Roles.Librarian)]
    [HttpPut("{id}")]
    public async Task<ActionResult<BookResponse>> Update(int id, BookRequest request)
    {
        Book? book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id && b.IsAvailable);
        if (book == null)
        {
            return NotFound(new { message = $"找不到編號 {id} 的書" });
        }

        List<string> errors = BookValidator.Validate(request);
        Genre? genre = await _db.Genres.FirstOrDefaultAsync(g => g.Id == request.GenreId);
        if (genre == null)
        {
            errors.Add("類別不存在");
        }

        if (errors.Count > 0)
        {
            return BadRequest(new { errors });
        }

        book.Title = request.Title.Trim();
        book.GenreId = request.GenreId;
        book.Price = request.Price;
        book.Copies = request.Copies;
        await _db.SaveChangesAsync();

        return new BookResponse(book.Id, book.Title, book.GenreId, genre!.Name, book.Price, book.Copies, book.CreatedAt);
    }

    [Authorize(Roles = Roles.Librarian)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        Book? book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id && b.IsAvailable);
        if (book == null)
        {
            return NotFound(new { message = $"找不到編號 {id} 的書" });
        }

        // 軟刪除：不真的刪掉，只標記成不可用。
        book.IsAvailable = false;
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
