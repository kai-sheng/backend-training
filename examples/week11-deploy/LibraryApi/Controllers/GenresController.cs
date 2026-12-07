using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace LibraryApi.Controllers;

[ApiController]
[Route("genres")]
public class GenresController : ControllerBase
{
    private const string CacheKey = "genres:all";

    private readonly LibraryDbContext _db;

    // IDistributedCache：快取放在程式「外面」（這裡是 Redis）。
    // IMemoryCache 的資料在這一個程式的記憶體裡；如果 API 同時開了三台，三台各有各的快取，
    // 其中一台清掉了，另外兩台還是舊的。放在 Redis，三台看到的是同一份。
    private readonly IDistributedCache _cache;
    private readonly ILogger<GenresController> _logger;

    public GenresController(LibraryDbContext db, IDistributedCache cache, ILogger<GenresController> logger)
    {
        _db = db;
        _cache = cache;
        _logger = logger;
    }

    [HttpGet]
    public async Task<List<GenreResponse>> GetAll()
    {
        // Redis 存的是文字，所以物件要先轉成 JSON 才能放，拿出來再轉回物件。
        string? json = await _cache.GetStringAsync(CacheKey);
        if (json != null)
        {
            _logger.LogInformation("類別清單：從 Redis 取得，沒有查資料庫");
            return JsonSerializer.Deserialize<List<GenreResponse>>(json)!;
        }

        List<GenreResponse> genres = await _db.Genres
            .OrderBy(g => g.Id)
            .Select(g => new GenreResponse(g.Id, g.Name, g.Books.Count(b => b.IsAvailable)))
            .ToListAsync();

        await _cache.SetStringAsync(
            CacheKey,
            JsonSerializer.Serialize(genres),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) });
        _logger.LogInformation("類別清單：查了資料庫，並放進 Redis");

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

        await _cache.RemoveAsync(CacheKey);

        return Created($"/genres/{genre.Id}", new GenreResponse(genre.Id, genre.Name, 0));
    }
}
