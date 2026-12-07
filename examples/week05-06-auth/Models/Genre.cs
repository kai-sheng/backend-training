namespace LibraryApi.Models;

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    // 導覽屬性：這個類別底下的所有書。EF Core 會依照 Book.GenreId 自動幫你對上。
    public List<Book> Books { get; set; } = new();
}
