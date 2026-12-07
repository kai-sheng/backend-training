using System.Text;
using LibraryApi.Data;
using LibraryApi.Middleware;
using LibraryApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// 你自己的資料庫密碼放在 appsettings.Local.json（git 不會記錄這個檔案）。
// 裡面有寫的設定會蓋過 appsettings.json。
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true);

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddControllers();

// 驗證（Authentication）：確認「你是誰」。這裡設定怎麼檢查請求帶來的 JWT。
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
        };
    });

// 授權（Authorization）：確認「你可以做什麼」。
builder.Services.AddAuthorization();

// 註冊自己寫的服務。Scoped：每一個請求建立一個新的，請求結束就丟掉。
builder.Services.AddScoped<TokenService>();

// 有人需要 ILoanService 的時候，給他一個 LoanService。
// 測試的時候可以換成別的實作，Controller 完全不用改。
builder.Services.AddScoped<ILoanService, LoanService>();

// 啟用記憶體快取。用法看 Controllers/GenresController.cs。
builder.Services.AddMemoryCache();

var app = builder.Build();

// 啟動時，如果資料庫是空的就放入範例資料。
// 要先照 README 建好資料庫，這一段才不會出錯。
using (IServiceScope scope = app.Services.CreateScope())
{
    LibraryDbContext db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    await SeedData.EnsureSeededAsync(db);
}

// 放在最前面，才接得住後面所有地方丟出來的例外。
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 順序很重要：先確認是誰，再確認能做什麼，最後才進到 Controller。
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
