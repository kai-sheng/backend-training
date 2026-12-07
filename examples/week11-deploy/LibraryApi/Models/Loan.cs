namespace LibraryApi.Models;

public enum LoanStatus
{
    Requested,   // 已申請
    PickedUp,    // 已取書
    Returned,    // 已歸還
    Cancelled,   // 已取消
}

public class Loan
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public LoanStatus Status { get; set; }
    public decimal TotalDeposit { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // 用戶端為「這一次送出」產生的識別碼。同一個識別碼重送，不會建立第二張借閱單。
    public string? IdempotencyKey { get; set; }

    public List<LoanItem> Items { get; set; } = new();
}

public class LoanItem
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public Loan? Loan { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }

    // 快照：借閱當下的書名和押金（書的定價）。
    // 之後書改名或改價，這張借閱單的內容都不會變。
    public string BookTitle { get; set; } = "";
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }
}
