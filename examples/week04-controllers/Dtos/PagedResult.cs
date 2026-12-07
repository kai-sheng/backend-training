namespace LibraryApi.Dtos;

// <T> 代表「裡面裝什麼型別都可以」：PagedResult<BookResponse>、PagedResult<UserResponse> 都能用同一個類別。
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(Total / (double)PageSize);
}
