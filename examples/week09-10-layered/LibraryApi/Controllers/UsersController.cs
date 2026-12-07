using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using LibraryApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

// [Authorize] 放在類別上：這裡面的 API 全部都要登入（帶著有效的 token）才能呼叫。
// 沒帶 token 會得到 401。
[ApiController]
[Route("users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly LibraryDbContext _db;

    public UsersController(LibraryDbContext db)
    {
        _db = db;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserResponse>> GetMe()
    {
        // User 是 Controller 內建的屬性，代表「這個請求的 token 裡寫的那個人」。
        int userId = User.GetUserId();

        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            return NotFound();
        }

        return new UserResponse(user.Id, user.Email, user.DisplayName, user.Role, user.IsActive);
    }

    // 只有本人或館員可以看。
    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponse>> GetById(int id)
    {
        // 有登入不代表什麼都能看。這裡檢查的是「這筆資料是不是你的」。
        // 少了這個檢查，任何會員都能把網址的編號改掉去看別人的資料。
        if (User.GetUserId() != id && !User.IsLibrarian())
        {
            // 403 Forbidden：知道你是誰，但是你沒有權限。
            return Forbid();
        }

        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        return new UserResponse(user.Id, user.Email, user.DisplayName, user.Role, user.IsActive);
    }

    // Roles = ...：除了要登入，角色還必須是館員。角色不符會得到 403。
    [HttpGet]
    [Authorize(Roles = Roles.Librarian)]
    public async Task<List<UserResponse>> GetAll()
    {
        return await _db.Users
            .OrderBy(u => u.Id)
            .Select(u => new UserResponse(u.Id, u.Email, u.DisplayName, u.Role, u.IsActive))
            .ToListAsync();
    }

    [HttpPost("{id}/deactivate")]
    [Authorize(Roles = Roles.Librarian)]
    public async Task<IActionResult> Deactivate(int id)
    {
        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        user.IsActive = false;
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
