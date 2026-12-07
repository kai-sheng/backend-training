namespace LibraryApi.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";

    // 存的是雜湊過的密碼，不是密碼本身。就算資料庫外洩，也看不出原本的密碼。
    public string PasswordHash { get; set; } = "";

    public string DisplayName { get; set; } = "";
    public string Role { get; set; } = Roles.Member;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

public static class Roles
{
    public const string Member = "Member";
    public const string Librarian = "Librarian";
}
