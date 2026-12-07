using System.Security.Claims;
using LibraryApi.Models;

namespace LibraryApi.Services;

public static class ClaimsPrincipalExtensions
{
    // 從 token 裡取出目前登入者的編號。
    public static int GetUserId(this ClaimsPrincipal user)
    {
        return int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    public static bool IsLibrarian(this ClaimsPrincipal user)
    {
        return user.IsInRole(Roles.Librarian);
    }
}
