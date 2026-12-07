using System.Text.Json.Serialization;

namespace LibraryApi.OpenLibrary;

// 對方回傳的 JSON 長什麼樣子，這個類別就長什麼樣子。欄位名稱照對方的文件。
// 對方的 JSON 裡還有很多別的欄位，沒有寫在這裡的會被忽略。
public class OpenLibraryBook
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("number_of_pages")]
    public int? NumberOfPages { get; set; }

    [JsonPropertyName("publish_date")]
    public string? PublishDate { get; set; }
}

// 我們自己系統裡用的形狀。Service 和 Controller 只認得這個，不認得上面那個。
// 哪天換一家書籍資料的供應商，只要改 OpenLibraryClient，其他地方都不用動。
public record BookInfo(string Isbn, string Title, int? Pages, string? PublishDate);

// 呼叫外部服務失敗時丟出的例外。
public class ExternalServiceException : Exception
{
    public ExternalServiceException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}
