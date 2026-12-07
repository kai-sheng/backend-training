// 新增或修改書籍時，使用者要傳進來的資料。
// 注意這裡沒有 Id：編號由伺服器決定，不讓使用者自己指定。
public class BookRequest
{
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public decimal Price { get; set; }
    public int Copies { get; set; }
}
