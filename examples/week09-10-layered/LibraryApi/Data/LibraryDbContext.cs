using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data;

// DbContext 是程式和資料庫之間的橋樑。
// 每一個 DbSet 對應一張資料表，對它做的查詢會被 EF Core 轉成 SQL。
public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<LoanItem> LoanItems => Set<LoanItem>();

    // 在這裡補充資料表的細節：欄位長度、型別、索引。
    // 第 2 週你是手寫 CREATE TABLE，現在由這些設定產生。
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.Title).HasMaxLength(100);
            entity.Property(b => b.Price).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.Property(g => g.Name).HasMaxLength(50);
            entity.HasIndex(g => g.Name).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Email).HasMaxLength(200);
            entity.Property(u => u.DisplayName).HasMaxLength(50);
            entity.Property(u => u.Role).HasMaxLength(20);
            entity.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            // enum 預設存成數字。存成文字，直接看資料表時比較好懂。
            entity.Property(l => l.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(l => l.TotalDeposit).HasColumnType("decimal(10,2)");
            entity.Property(l => l.IdempotencyKey).HasMaxLength(100);
            entity.HasIndex(l => new { l.UserId, l.IdempotencyKey })
                .IsUnique()
                .HasFilter("[IdempotencyKey] IS NOT NULL");
        });

        modelBuilder.Entity<LoanItem>(entity =>
        {
            entity.Property(i => i.BookTitle).HasMaxLength(100);
            entity.Property(i => i.UnitPrice).HasColumnType("decimal(10,2)");
        });
    }
}
