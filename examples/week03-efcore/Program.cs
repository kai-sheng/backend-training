using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 你自己的資料庫密碼放在 appsettings.Local.json（git 不會記錄這個檔案）。
// 裡面有寫的設定會蓋過 appsettings.json。
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true);

// 把 LibraryDbContext「註冊」進來，並告訴它連線字串在設定檔的哪裡。
// 註冊之後，任何 API 只要在參數寫 LibraryDbContext db，系統就會自動給它一個。
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// 啟動時，如果資料庫是空的就放入範例資料。
// 要先照 README 建好資料庫，這一段才不會出錯。
using (IServiceScope scope = app.Services.CreateScope())
{
    LibraryDbContext db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    await SeedData.EnsureSeededAsync(db);
}

// async / await：查資料庫需要等待。await 的意思是「等它做完再往下」，
// 等待的期間伺服器可以先去處理別人的請求。
app.MapGet("/books", async (LibraryDbContext db, int? genreId, decimal? maxPrice) =>
{
    // 這時候還沒有真的去查資料庫，只是在「組」查詢。
    IQueryable<Book> query = db.Books.Where(b => b.IsAvailable);

    if (genreId != null)
    {
        query = query.Where(b => b.GenreId == genreId);
    }

    if (maxPrice != null)
    {
        query = query.Where(b => b.Price <= maxPrice);
    }

    // 到 ToListAsync 才真的送出 SQL。看終端機印出的 SQL，條件都在 WHERE 裡。
    var books = await query
        .OrderBy(b => b.Id)
        .Select(b => new { b.Id, b.Title, GenreName = b.Genre!.Name, b.Price, b.Copies })
        .ToListAsync();

    return books;
});

app.MapGet("/books/{id}", async (int id, LibraryDbContext db) =>
{
    // Include：順便把這本書的類別一起載入（SQL 裡會多一個 JOIN）。
    Book? book = await db.Books
        .Include(b => b.Genre)
        .FirstOrDefaultAsync(b => b.Id == id);

    if (book == null)
    {
        return Results.NotFound(new { message = $"找不到編號 {id} 的書" });
    }

    return Results.Ok(new { book.Id, book.Title, GenreName = book.Genre!.Name, book.Price, book.Copies });
});

app.MapPost("/books", async (BookRequest request, LibraryDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(new { message = "書名必填" });
    }

    bool genreExists = await db.Genres.AnyAsync(g => g.Id == request.GenreId);
    if (!genreExists)
    {
        return Results.BadRequest(new { message = "類別不存在" });
    }

    Book book = new Book
    {
        Title = request.Title.Trim(),
        GenreId = request.GenreId,
        Price = request.Price,
        Copies = request.Copies,
        CreatedAt = DateTime.UtcNow,
    };

    // Add 只是告訴 EF Core「我要新增這筆」，SaveChangesAsync 才真的寫進資料庫。
    db.Books.Add(book);
    await db.SaveChangesAsync();

    // 存檔之後，book.Id 已經是資料庫產生的編號了。
    return Results.Created($"/books/{book.Id}", new { book.Id, book.Title, book.Price, book.Copies });
});

app.MapPut("/books/{id}", async (int id, BookRequest request, LibraryDbContext db) =>
{
    Book? book = await db.Books.FirstOrDefaultAsync(b => b.Id == id);
    if (book == null)
    {
        return Results.NotFound(new { message = $"找不到編號 {id} 的書" });
    }

    // 直接改物件的屬性。EF Core 會記得哪些欄位被改過（變更追蹤），
    // SaveChangesAsync 時只 UPDATE 有變動的欄位。
    book.Title = request.Title.Trim();
    book.GenreId = request.GenreId;
    book.Price = request.Price;
    book.Copies = request.Copies;
    await db.SaveChangesAsync();

    return Results.Ok(new { book.Id, book.Title, book.Price, book.Copies });
});

app.MapDelete("/books/{id}", async (int id, LibraryDbContext db) =>
{
    Book? book = await db.Books.FirstOrDefaultAsync(b => b.Id == id);
    if (book == null)
    {
        return Results.NotFound(new { message = $"找不到編號 {id} 的書" });
    }

    db.Books.Remove(book);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapGet("/genres", async (LibraryDbContext db) =>
{
    // g.Books.Count 會被轉成 SQL 的子查詢，不會把所有書都載入記憶體。
    var genres = await db.Genres
        .OrderBy(g => g.Id)
        .Select(g => new { g.Id, g.Name, BookCount = g.Books.Count })
        .ToListAsync();

    return genres;
});

app.Run();
