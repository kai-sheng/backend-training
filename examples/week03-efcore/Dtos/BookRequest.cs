namespace LibraryApi.Dtos;

public class BookRequest
{
    public string Title { get; set; } = "";
    public int GenreId { get; set; }
    public decimal Price { get; set; }
    public int Copies { get; set; }
}
