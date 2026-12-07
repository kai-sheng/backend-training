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
}
