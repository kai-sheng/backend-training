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

// 問號後面的東西叫 query string，例如 /books?genre=小說&maxPrice=300
// string? 和 decimal? 的問號代表「可以沒有」：沒帶這個條件時，值會是 null。
app.MapGet("/books", (string? genre, decimal? minPrice, decimal? maxPrice) =>
{
    // 先準備一個空的清單，符合條件的書會被放進來。
    List<Book> result = new List<Book>();

    // foreach：把 books 裡的每一本書拿出來，一本一本檢查。
    foreach (Book book in books)
    {
        // || 是「或」：沒有指定類別，或是類別相符，就算通過。
        bool genreOk = genre == null || book.Genre == genre;
        bool minOk = minPrice == null || book.Price >= minPrice;
        bool maxOk = maxPrice == null || book.Price <= maxPrice;

        // && 是「而且」：三個條件都通過才放進結果。
        if (genreOk && minOk && maxOk)
        {
            result.Add(book);
        }
    }

    return result;

    // 上面整段可以用 LINQ 寫成一行，效果完全一樣。
    // 先確定你看得懂 foreach 的版本，再來對照這一行：
    //
    // return books.Where(b =>
    //     (genre == null || b.Genre == genre) &&
    //     (minPrice == null || b.Price >= minPrice) &&
    //     (maxPrice == null || b.Price <= maxPrice)).ToList();
});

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

app.MapPost("/books", (BookRequest request) =>
{
    // 昨天這裡有三個 if，今天改成呼叫 BookValidator（看 BookValidator.cs）。
    string? error = BookValidator.Validate(request);
    if (error != null)
    {
        return Results.BadRequest(new { message = error });
    }

    Book book = new Book
    {
        Id = GetNextId(books),
        Title = request.Title,
        Genre = request.Genre,
        Price = request.Price,
        Copies = request.Copies,
    };
    books.Add(book);

    return Results.Created("/books/" + book.Id, book);
});

// PUT 用來「修改」一筆已經存在的資料。
app.MapPut("/books/{id}", (int id, BookRequest request) =>
{
    Book? book = books.FirstOrDefault(b => b.Id == id);
    if (book == null)
    {
        return Results.NotFound(new { message = "找不到這本書" });
    }

    // 修改也要驗證，而且用的是跟新增同一套規則。
    string? error = BookValidator.Validate(request);
    if (error != null)
    {
        return Results.BadRequest(new { message = error });
    }

    book.Title = request.Title;
    book.Genre = request.Genre;
    book.Price = request.Price;
    book.Copies = request.Copies;

    return Results.Ok(book);
});

// DELETE 用來「刪除」。
app.MapDelete("/books/{id}", (int id) =>
{
    Book? book = books.FirstOrDefault(b => b.Id == id);
    if (book == null)
    {
        return Results.NotFound(new { message = "找不到這本書" });
    }

    books.Remove(book);

    // 204 No Content：刪除成功，沒有東西需要回傳。
    return Results.NoContent();
});

// 這是一個「方法」：把一段會重複使用的步驟取個名字。
// 小括號裡是它需要的資料（參數），最前面的 int 是它算完會交回來的東西（回傳值）。
// 做的事：找出目前最大的編號，加 1 當成新書的編號。
int GetNextId(List<Book> list)
{
    int max = 0;

    foreach (Book b in list)
    {
        if (b.Id > max)
        {
            max = b.Id;
        }
    }

    return max + 1;
}

// 啟動伺服器，開始等待請求。這行之後程式會一直執行，直到你按停止。
app.Run();
