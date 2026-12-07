namespace LibraryApi.Dtos;

public class CreateLoanRequest
{
    public List<LoanItemRequest> Items { get; set; } = new();
}

public class LoanItemRequest
{
    public int BookId { get; set; }
    public int Quantity { get; set; }
}

public record LoanItemResponse(int BookId, string BookTitle, decimal UnitPrice, int Quantity);

public record LoanResponse(int Id, int UserId, string Status, decimal TotalDeposit, DateTime CreatedAt, List<LoanItemResponse> Items);
