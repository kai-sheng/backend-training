using System.Security.Claims;
using System.Text;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace LibraryApi.Services;

public class TokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    // 產生 JWT。JWT 是一段簽過名的文字，裡面寫著「這個人是誰、什麼角色、什麼時候過期」。
    // 伺服器之後只要驗證簽名，就能相信裡面的內容，不用再查資料庫。
    public AuthResponse CreateToken(User user)
    {
        SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        DateTime expiresAt = DateTime.UtcNow.AddHours(2);

        SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor
        {
            // Claims：寫在 token 裡的資料。注意 token 的內容任何人都能解開來看，
            // 所以不可以放密碼這類機密。簽名只保證內容「沒被改過」。
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
            }),
            Expires = expiresAt,
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        };

        string token = new JsonWebTokenHandler().CreateToken(descriptor);
        return new AuthResponse(token, expiresAt);
    }
}
