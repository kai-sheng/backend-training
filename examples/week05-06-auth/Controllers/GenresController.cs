using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("genres")]
public class GenresController : ControllerBase
{
    private readonly LibraryDbContext _db;

    public GenresController(LibraryDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<List<GenreResponse>> GetAll()
    {
        return await _db.Genres
            .OrderBy(g => g.Id)
            .Select(g => new GenreResponse(g.Id, g.Name, g.Books.Count(b => b.IsAvailable)))
            .ToListAsync();
    }

    [Authorize(Roles = Roles.Librarian)]
    [HttpPost]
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
            // 409 Conflict：請求本身沒有錯，但是跟現有的資料衝突。
            return Conflict(new { message = $"類別「{name}」已經存在" });
        }

        Genre genre = new Genre { Name = name };
        _db.Genres.Add(genre);
        await _db.SaveChangesAsync();

        return Created($"/genres/{genre.Id}", new GenreResponse(genre.Id, genre.Name, 0));
    }
}
