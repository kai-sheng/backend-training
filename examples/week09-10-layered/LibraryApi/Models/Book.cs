using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";

    // 外鍵：這本書屬於哪個類別。
    public int GenreId { get; set; }

    // 導覽屬性：這本書的類別物件。沒有用 Include 載入的時候會是 null。
    public Genre? Genre { get; set; }

    public decimal Price { get; set; }
    public int Copies { get; set; }
    public bool IsAvailable { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    // 資料庫每次更新這一列，都會自動換一個新的版本值。
    // EF Core 存檔時會檢查「我讀到的版本」跟「資料庫現在的版本」是否相同，
    // 不同就代表有別人先改過了，會丟出 DbUpdateConcurrencyException。這就是樂觀鎖。
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
