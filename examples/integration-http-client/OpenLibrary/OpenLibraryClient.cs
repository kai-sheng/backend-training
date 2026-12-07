using System.Diagnostics;
using System.Net;

namespace LibraryApi.OpenLibrary;

public interface IOpenLibraryClient
{
    Task<BookInfo?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken = default);
}

// 所有「跟 Open Library 講話」的程式都集中在這個類別。
// HttpClient 不是自己 new 的，是系統給的（看 Program.cs 的 AddHttpClient）。
public class OpenLibraryClient : IOpenLibraryClient
{
    private readonly HttpClient _http;
    private readonly ILogger<OpenLibraryClient> _logger;

    public OpenLibraryClient(HttpClient http, ILogger<OpenLibraryClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<BookInfo?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken = default)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        HttpResponseMessage response;

        try
        {
            // 網址是相對的，前面會接上 Program.cs 設定的 BaseAddress。
            response = await _http.GetAsync($"isbn/{isbn}.json", cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            // 連不上：對方掛了、網路斷了、網域打錯。
            _logger.LogWarning(ex, "Open Library 連線失敗，ISBN {Isbn}", isbn);
            throw new ExternalServiceException("書籍資料服務目前無法連線", ex);
        }
        catch (TaskCanceledException ex)
        {
            // 超過設定的逾時時間還沒回應。
            _logger.LogWarning("Open Library 逾時，ISBN {Isbn}，已等待 {Elapsed}ms", isbn, stopwatch.ElapsedMilliseconds);
            throw new ExternalServiceException("書籍資料服務回應逾時", ex);
        }

        _logger.LogInformation("Open Library 回應 {Status}，ISBN {Isbn}，耗時 {Elapsed}ms",
            (int)response.StatusCode, isbn, stopwatch.ElapsedMilliseconds);

        // 對方說「沒有這本書」。這是正常的結果，不是錯誤。
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        // 其他不是 2xx 的狀態碼：對方出錯了，或是我們的請求有問題。
        if (!response.IsSuccessStatusCode)
        {
            throw new ExternalServiceException($"書籍資料服務回應了 {(int)response.StatusCode}");
        }

        OpenLibraryBook? data;
        try
        {
            data = await response.Content.ReadFromJsonAsync<OpenLibraryBook>(cancellationToken);
        }
        catch (System.Text.Json.JsonException ex)
        {
            // 對方回了 200，但內容不是我們預期的格式。別人的 API 隨時可能改，不能假設格式永遠正確。
            throw new ExternalServiceException("書籍資料服務的回應格式不正確", ex);
        }

        if (data == null || string.IsNullOrWhiteSpace(data.Title))
        {
            return null;
        }

        // 把對方的形狀轉成我們自己的形狀。
        return new BookInfo(isbn, data.Title, data.NumberOfPages, data.PublishDate);
    }
}
