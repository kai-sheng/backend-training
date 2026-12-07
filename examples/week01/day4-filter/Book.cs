// Book 是一個「類別」：它描述「一本書有哪些資料」。
// 類別本身不是一本書，它是書的「表格格式」。
// 用 new Book { ... } 才會真的產生一本書（稱為「物件」）。
public class Book
{
    // int：整數。每本書的編號。
    public int Id { get; set; }

    // string：文字。= "" 的意思是「預設是空字串」。
    public string Title { get; set; } = "";

    // 書的類別，例如「程式」「小說」。
    public string Genre { get; set; } = "";

    // decimal：有小數的數字，專門用來存金額。
    public decimal Price { get; set; }

    // 館藏數量。
    public int Copies { get; set; }
}
