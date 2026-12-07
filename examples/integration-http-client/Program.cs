using LibraryApi.OpenLibrary;

var builder = WebApplication.CreateBuilder(args);

// 註冊一個「專門用來呼叫 Open Library」的 HttpClient。
// 不要在程式裡自己寫 new HttpClient()：每次都 new 會把電腦的連線用光；
// 只 new 一個放著永遠用，對方換了 IP 你又不會知道。交給系統管理就沒有這兩個問題。
builder.Services.AddHttpClient<IOpenLibraryClient, OpenLibraryClient>(client =>
{
    // 網址和逾時時間從設定檔讀，不寫死在程式裡。
    client.BaseAddress = new Uri(builder.Configuration["OpenLibrary:BaseUrl"]!);
    client.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue<int>("OpenLibrary:TimeoutSeconds"));

    // 很多 API 要求說明「你是誰」。這是讀文件才會知道的事。
    client.DefaultRequestHeaders.UserAgent.ParseAdd("backend-training-example/1.0");
});

var app = builder.Build();

app.MapGet("/lookup/{isbn}", async (string isbn, IOpenLibraryClient openLibrary, CancellationToken cancellationToken) =>
{
    try
    {
        BookInfo? book = await openLibrary.GetByIsbnAsync(isbn, cancellationToken);

        if (book == null)
        {
            return Results.NotFound(new { message = $"查不到 ISBN {isbn} 的書" });
        }

        return Results.Ok(book);
    }
    catch (ExternalServiceException ex)
    {
        // 是「別人」出問題，不是我們的程式錯，也不是使用者的請求錯。
        // 502 Bad Gateway：我方正常，但是我依賴的服務沒有給我正確的回應。
        return Results.Json(new { message = ex.Message }, statusCode: StatusCodes.Status502BadGateway);
    }
});

app.Run();
