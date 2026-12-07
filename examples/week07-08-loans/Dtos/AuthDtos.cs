using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Dtos;

public class RegisterRequest
{
    // 這些標籤是驗證規則。因為 Controller 有 [ApiController]，
    // 不合格的請求會自動回 400，根本不會進到你的程式。
    [Required(ErrorMessage = "Email 必填")]
    [EmailAddress(ErrorMessage = "Email 格式不正確")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "密碼必填")]
    [MinLength(8, ErrorMessage = "密碼至少 8 個字")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "顯示名稱必填")]
    [MaxLength(50, ErrorMessage = "顯示名稱不可超過 50 個字")]
    public string DisplayName { get; set; } = "";
}

public class LoginRequest
{
    [Required]
    public string Email { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}

public record AuthResponse(string Token, DateTime ExpiresAt);

public record UserResponse(int Id, string Email, string DisplayName, string Role, bool IsActive);
