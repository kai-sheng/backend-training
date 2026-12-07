using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using LibraryApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly LibraryDbContext _db;
    private readonly TokenService _tokens;
    private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

    public AuthController(LibraryDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest request)
    {
        // Email 一律轉小寫再比對和儲存，避免 A@x.com 和 a@x.com 被當成兩個人。
        string email = request.Email.Trim().ToLowerInvariant();

        bool exists = await _db.Users.AnyAsync(u => u.Email == email);
        if (exists)
        {
            return Conflict(new { message = "這個 Email 已經註冊過了" });
        }

        User user = new User
        {
            Email = email,
            DisplayName = request.DisplayName.Trim(),
            Role = Roles.Member,
            CreatedAt = DateTime.UtcNow,
        };

        // 雜湊：把密碼變成一長串看不出原樣的文字，而且沒辦法反推回去。
        // 同一個密碼每次雜湊的結果都不同（因為加了隨機的 salt）。
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Created("/users/me", new UserResponse(user.Id, user.Email, user.DisplayName, user.Role, user.IsActive));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        string email = request.Email.Trim().ToLowerInvariant();
        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        // 帳號不存在、密碼錯誤、帳號被停用，都回一樣的訊息。
        // 如果分開講，別人就能用這支 API 測出「哪些 Email 有註冊」。
        if (user == null || !user.IsActive)
        {
            return Unauthorized(new { message = "帳號或密碼錯誤" });
        }

        PasswordVerificationResult result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "帳號或密碼錯誤" });
        }

        return _tokens.CreateToken(user);
    }
}
