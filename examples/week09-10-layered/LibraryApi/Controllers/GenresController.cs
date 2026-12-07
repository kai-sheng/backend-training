using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace LibraryApi.Controllers;

[ApiController]
[Route("genres")]
public class GenresController : ControllerBase
{
    // 快取的「鑰匙」。存和取都用同一個名字。
    private const string CacheKey = "genres:all";

    private readonly LibraryDbContext _db;
    private readonly IMemoryCache _cache;
    private readonly ILogger<GenresController> _logger;

    public GenresController(LibraryDbContext db, IMemoryCache cache, ILogger<GenresController> logger)
    {
        _db = db;
        _cache = cache;
        _logger = logger;
    }

    // 類別很少變動，卻每個頁面都會用到，很適合快取。
    // 做法（cache-aside）：先看快取有沒有；沒有才查資料庫，查完順手放進快取。
    [HttpGet]
    public async Task<List<GenreResponse>> GetAll()
    {
        if (_cache.TryGetValue(CacheKey, out List<GenreResponse>? cached) && cached != null)
        {
            _logger.LogInformation("類別清單：從快取取得，沒有查資料庫");
            return cached;
        }

        List<GenreResponse> genres = await _db.Genres
            .OrderBy(g => g.Id)
            .Select(g => new GenreResponse(g.Id, g.Name, g.Books.Count(b => b.IsAvailable)))
            .ToListAsync();

        // 放 5 分鐘。時間到了會自動消失，下一次請求再重新查。
        _cache.Set(CacheKey, genres, TimeSpan.FromMinutes(5));
        _logger.LogInformation("類別清單：查了資料庫，並放進快取");

        return genres;
    }

    [HttpPost]
    [Authorize(Roles = Roles.Librarian)]
    public async Task<ActionResult<GenreResponse>> Create(GenreRequest request)
    {
        string name = request.Name.Trim();
        if (name.Length == 0)
        {
            return BadRequest(new { message = "類別名稱必填" });
        }

        bool exists = await _db.Genres.AnyAsync(g => g.Name == name);
        if (exists)
        {
            return Conflict(new { message = $"類別「{name}」已經存在" });
        }

        Genre genre = new Genre { Name = name };
        _db.Genres.Add(genre);
        await _db.SaveChangesAsync();

        // 資料變了，快取裡的舊清單要丟掉，不然接下來 5 分鐘大家看到的都是舊的。
        _cache.Remove(CacheKey);

        return Created($"/genres/{genre.Id}", new GenreResponse(genre.Id, genre.Name, 0));
    }
}
