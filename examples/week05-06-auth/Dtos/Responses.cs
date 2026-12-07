namespace LibraryApi.Dtos;

// 回傳給外面看的書籍資料。跟資料庫的 Book 分開，
// 這樣資料表多了不該公開的欄位時，不會不小心一起送出去。
public record BookResponse(int Id, string Title, int GenreId, string GenreName, decimal Price, int Copies, DateTime CreatedAt);

public record GenreResponse(int Id, string Name, int BookCount);

public class GenreRequest
{
    public string Name { get; set; } = "";
}
