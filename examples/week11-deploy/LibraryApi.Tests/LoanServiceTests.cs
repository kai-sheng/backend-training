using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Exceptions;
using LibraryApi.Models;
using LibraryApi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace LibraryApi.Tests;

public class LoanServiceTests
{
    // 每個測試都用一個全新的、放在記憶體裡的資料庫，測試之間不會互相影響。
    // 注意：記憶體資料庫不會檢查外鍵，也不會真的執行樂觀鎖，
    // 所以「同時搶最後一本」這種測試要連真正的 SQL Server 才測得出來。
    private static LibraryDbContext CreateDb()
    {
        DbContextOptions<LibraryDbContext> options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        LibraryDbContext db = new LibraryDbContext(options);

        Genre genre = new Genre { Name = "程式" };
        db.Genres.Add(genre);
        db.Books.AddRange(
            new Book { Id = 1, Title = "C# 入門", Genre = genre, Price = 580, Copies = 3, CreatedAt = DateTime.UtcNow },
            new Book { Id = 2, Title = "SQL 實戰", Genre = genre, Price = 620, Copies = 0, CreatedAt = DateTime.UtcNow });
        db.Users.Add(new User { Id = 1, Email = "member@example.com", DisplayName = "小美", CreatedAt = DateTime.UtcNow });
        db.SaveChanges();

        return db;
    }

    private static LoanService CreateService(LibraryDbContext db)
    {
        return new LoanService(db, NullLogger<LoanService>.Instance);
    }

    private static CreateLoanRequest Request(params (int BookId, int Quantity)[] items)
    {
        return new CreateLoanRequest
        {
            Items = items.Select(i => new LoanItemRequest { BookId = i.BookId, Quantity = i.Quantity }).ToList(),
        };
    }

    [Fact]
    public async Task 借閱成功_館藏會減少_並記下當時的書名和價格()
    {
        using LibraryDbContext db = CreateDb();
        LoanService service = CreateService(db);

        Loan loan = await service.CreateAsync(1, Request((1, 2)), null);

        Assert.Equal(LoanStatus.Requested, loan.Status);
        Assert.Equal(1160, loan.TotalDeposit);
        Assert.Equal("C# 入門", loan.Items[0].BookTitle);
        Assert.Equal(1, db.Books.Single(b => b.Id == 1).Copies);
    }

    [Fact]
    public async Task 館藏不足_整張失敗_其他書的館藏也不會被扣()
    {
        using LibraryDbContext db = CreateDb();
        LoanService service = CreateService(db);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.CreateAsync(1, Request((1, 1), (2, 1)), null));

        Assert.Equal(3, db.Books.Single(b => b.Id == 1).Copies);
        Assert.Empty(db.Loans);
    }

    [Fact]
    public async Task 書改價之後_舊借閱單的押金不變()
    {
        using LibraryDbContext db = CreateDb();
        LoanService service = CreateService(db);
        Loan loan = await service.CreateAsync(1, Request((1, 1)), null);

        db.Books.Single(b => b.Id == 1).Price = 999;
        await db.SaveChangesAsync();

        Loan reloaded = await service.GetAsync(loan.Id, 1, false);
        Assert.Equal(580, reloaded.Items[0].UnitPrice);
        Assert.Equal(580, reloaded.TotalDeposit);
    }

    [Fact]
    public async Task 取消_館藏會加回去()
    {
        using LibraryDbContext db = CreateDb();
        LoanService service = CreateService(db);
        Loan loan = await service.CreateAsync(1, Request((1, 2)), null);

        await service.CancelAsync(loan.Id, 1, false);

        Assert.Equal(3, db.Books.Single(b => b.Id == 1).Copies);
        Assert.Equal(LoanStatus.Cancelled, db.Loans.Single().Status);
    }

    [Fact]
    public async Task 已取書之後_不能取消()
    {
        using LibraryDbContext db = CreateDb();
        LoanService service = CreateService(db);
        Loan loan = await service.CreateAsync(1, Request((1, 1)), null);
        await service.PickUpAsync(loan.Id);

        await Assert.ThrowsAsync<BusinessRuleException>(() => service.CancelAsync(loan.Id, 1, false));
    }

    [Fact]
    public async Task 別人的借閱單_當作不存在()
    {
        using LibraryDbContext db = CreateDb();
        LoanService service = CreateService(db);
        Loan loan = await service.CreateAsync(1, Request((1, 1)), null);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetAsync(loan.Id, 999, false));
    }

    [Fact]
    public async Task 同一個識別碼重送_不會建立第二張_館藏也只扣一次()
    {
        using LibraryDbContext db = CreateDb();
        LoanService service = CreateService(db);

        Loan first = await service.CreateAsync(1, Request((1, 1)), "abc-123");
        Loan second = await service.CreateAsync(1, Request((1, 1)), "abc-123");

        Assert.Equal(first.Id, second.Id);
        Assert.Single(db.Loans);
        Assert.Equal(2, db.Books.Single(b => b.Id == 1).Copies);
    }
}
