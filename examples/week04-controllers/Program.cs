using LibraryApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 你自己的資料庫密碼放在 appsettings.Local.json（git 不會記錄這個檔案）。
// 裡面有寫的設定會蓋過 appsettings.json。
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true);

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// 啟用 Controller。上週所有 API 都擠在 Program.cs，現在各自搬到 Controllers 資料夾。
builder.Services.AddControllers();

var app = builder.Build();

// 啟動時，如果資料庫是空的就放入範例資料。
// 要先照 README 建好資料庫，這一段才不會出錯。
using (IServiceScope scope = app.Services.CreateScope())
{
    LibraryDbContext db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    await SeedData.EnsureSeededAsync(db);
}

// 把 Controllers 裡的 API 接上網址。
app.MapControllers();

app.Run();
