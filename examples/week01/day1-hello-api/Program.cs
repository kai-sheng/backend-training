// 這兩行是每個 ASP.NET Core 程式的開頭，現在不用懂，第 9 週會回來講。
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 變數：一個有名字的盒子，裡面放資料。
// string 放文字，int 放整數。
string title = "C# 入門";
string genre = "程式";
int price = 580;

// MapGet 的意思：有人對 /books 這個網址發出 GET 請求時，執行後面那段程式。
// new { ... } 會組出一包資料，ASP.NET Core 會自動把它轉成 JSON 回傳。
app.MapGet("/books", () => new { Id = 1, Title = title, Genre = genre, Price = price });

// 啟動伺服器，開始等待請求。這行之後程式會一直執行，直到你按停止。
app.Run();
