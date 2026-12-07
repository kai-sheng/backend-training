// 這兩行是每個 ASP.NET Core 程式的開頭，現在不用懂，第 9 週會回來講。
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// List<Book> 是「一串 Book」。資料放在這個變數裡，也就是放在記憶體中。
// 程式一關掉，這些資料就消失了；第 3 週會改成存進資料庫。
List<Book> books = new List<Book>
{
    new Book { Id = 1, Title = "C# 入門", Genre = "程式", Price = 580, Copies = 3 },
    new Book { Id = 2, Title = "SQL 實戰", Genre = "程式", Price = 620, Copies = 1 },
    new Book { Id = 3, Title = "山中小屋", Genre = "小說", Price = 320, Copies = 5 },
    new Book { Id = 4, Title = "海邊的午後", Genre = "小說", Price = 280, Copies = 0 },
    new Book { Id = 5, Title = "家常菜一百道", Genre = "料理", Price = 450, Copies = 2 },
};

// 有人對 /books 發出 GET 請求時，回傳整串書。
// ASP.NET Core 會自動把 List<Book> 轉成 JSON。
app.MapGet("/books", () => books);

// {id} 是「路由參數」：網址 /books/3 裡的 3 會被放進 id 這個變數。
app.MapGet("/books/{id}", (int id) =>
{
    // 從 books 裡找出第一本 Id 等於 id 的書；找不到的話 book 會是 null（空的）。
    // 箭頭 => 的寫法明天會解釋，今天先知道這行在「找書」就好。
    Book? book = books.FirstOrDefault(b => b.Id == id);

    if (book == null)
    {
        // 找不到：回傳 404 Not Found。
        return Results.NotFound(new { message = "找不到這本書" });
    }
    else
    {
        // 找到了：回傳 200 OK 和那本書。
        return Results.Ok(book);
    }
});

// 啟動伺服器，開始等待請求。這行之後程式會一直執行，直到你按停止。
app.Run();
