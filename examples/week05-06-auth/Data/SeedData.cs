using LibraryApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data;

public static class SeedData
{
    // 資料庫是空的時候，放幾筆資料進去，方便練習。
    public static async Task EnsureSeededAsync(LibraryDbContext db)
    {
        if (!await db.Genres.AnyAsync())
        {
            Genre programming = new Genre { Name = "程式" };
            Genre novel = new Genre { Name = "小說" };
            Genre cooking = new Genre { Name = "料理" };
            Genre travel = new Genre { Name = "旅遊" };
            db.Genres.AddRange(programming, novel, cooking, travel);

            DateTime now = DateTime.UtcNow;
            db.Books.AddRange(
                new Book { Title = "C# 入門", Genre = programming, Price = 580, Copies = 3, CreatedAt = now.AddDays(-30) },
                new Book { Title = "SQL 實戰", Genre = programming, Price = 620, Copies = 1, CreatedAt = now.AddDays(-20) },
                new Book { Title = "山中小屋", Genre = novel, Price = 320, Copies = 5, CreatedAt = now.AddDays(-15) },
                new Book { Title = "海邊的午後", Genre = novel, Price = 280, Copies = 0, CreatedAt = now.AddDays(-10) },
                new Book { Title = "家常菜一百道", Genre = cooking, Price = 450, Copies = 2, CreatedAt = now.AddDays(-5) },
                new Book { Title = "甜點入門", Genre = cooking, Price = 380, Copies = 2, CreatedAt = now.AddDays(-1) });

            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync())
        {
            // 範例用的館員帳號。密碼寫在程式裡只是為了方便練習，正式的系統不可以這樣做。
            User librarian = new User
            {
                Email = "librarian@example.com",
                DisplayName = "館員",
                Role = Roles.Librarian,
                CreatedAt = DateTime.UtcNow,
            };
            librarian.PasswordHash = new PasswordHasher<User>().HashPassword(librarian, "Librarian123");
            db.Users.Add(librarian);
            await db.SaveChangesAsync();
        }
    }
}
