using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using LibraryApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

// 這個版本把所有邏輯都寫在 Controller 裡，方便一次看完整個流程。
// 第 9 週會把它拆開，到時候請回來對照。
[ApiController]
[Route("loans")]
[Authorize]
public class LoansController : ControllerBase
{
    private readonly LibraryDbContext _db;

    public LoansController(LibraryDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<LoanResponse>> Create(CreateLoanRequest request)
    {
        if (request.Items.Count == 0)
        {
            return BadRequest(new { message = "至少要借一本書" });
        }

        if (request.Items.Any(i => i.Quantity <= 0))
        {
            return BadRequest(new { message = "數量必須大於 0" });
        }

        if (request.Items.Select(i => i.BookId).Distinct().Count() != request.Items.Count)
        {
            return BadRequest(new { message = "同一本書請合併成一筆" });
        }

        // 交易：從這裡開始，到 CommitAsync 之前的所有資料庫變更，要嘛全部成功，要嘛全部不算。
        // 中途 return 或發生例外，離開這個方法時交易會自動取消（rollback）。
        await using var transaction = await _db.Database.BeginTransactionAsync();

        Loan loan = new Loan
        {
            UserId = User.GetUserId(),
            Status = LoanStatus.Requested,
            CreatedAt = DateTime.UtcNow,
        };

        foreach (LoanItemRequest item in request.Items)
        {
            Book? book = await _db.Books.FirstOrDefaultAsync(b => b.Id == item.BookId && b.IsAvailable);
            if (book == null)
            {
                return NotFound(new { message = $"找不到編號 {item.BookId} 的書" });
            }

            if (book.Copies < item.Quantity)
            {
                return Conflict(new { message = $"《{book.Title}》只剩 {book.Copies} 本" });
            }

            // 扣館藏。
            book.Copies -= item.Quantity;

            // 書名和押金從資料庫的書複製過來（快照），不採用用戶端傳來的任何金額。
            loan.Items.Add(new LoanItem
            {
                BookId = book.Id,
                BookTitle = book.Title,
                UnitPrice = book.Price,
                Quantity = item.Quantity,
            });
        }

        loan.TotalDeposit = loan.Items.Sum(i => i.UnitPrice * i.Quantity);

        _db.Loans.Add(loan);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        // 補充：只呼叫一次 SaveChangesAsync 的時候，EF Core 本來就會把這一次的所有變更包成一個交易。
        // 這裡明確寫出來，是為了讓你看到交易的範圍。一個流程裡需要存檔兩次以上的時候，就一定要自己開。

        return Created($"/loans/{loan.Id}", ToResponse(loan));
    }

    [HttpGet]
    public async Task<List<LoanResponse>> GetAll([FromQuery] LoanStatus? status)
    {
        IQueryable<Loan> query = _db.Loans.Include(l => l.Items);

        // 會員只看得到自己的借閱單，館員看得到全部。
        if (!User.IsLibrarian())
        {
            int userId = User.GetUserId();
            query = query.Where(l => l.UserId == userId);
        }

        if (status != null)
        {
            query = query.Where(l => l.Status == status);
        }

        List<Loan> loans = await query.OrderByDescending(l => l.CreatedAt).ToListAsync();
        return loans.Select(ToResponse).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LoanResponse>> GetById(int id)
    {
        Loan? loan = await _db.Loans.Include(l => l.Items).FirstOrDefaultAsync(l => l.Id == id);

        // 不是自己的借閱單，一律當作不存在（回 404 而不是 403），不讓別人知道這個編號有沒有資料。
        if (loan == null || (loan.UserId != User.GetUserId() && !User.IsLibrarian()))
        {
            return NotFound(new { message = $"找不到編號 {id} 的借閱單" });
        }

        return ToResponse(loan);
    }

    [HttpPost("{id}/pickup")]
    [Authorize(Roles = Roles.Librarian)]
    public async Task<ActionResult<LoanResponse>> PickUp(int id)
    {
        Loan? loan = await _db.Loans.Include(l => l.Items).FirstOrDefaultAsync(l => l.Id == id);
        if (loan == null)
        {
            return NotFound(new { message = $"找不到編號 {id} 的借閱單" });
        }

        // 狀態只能照順序走：已申請 → 已取書 → 已歸還。
        if (loan.Status != LoanStatus.Requested)
        {
            return Conflict(new { message = $"目前狀態是 {loan.Status}，不能取書" });
        }

        loan.Status = LoanStatus.PickedUp;
        loan.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ToResponse(loan);
    }

    [HttpPost("{id}/return")]
    [Authorize(Roles = Roles.Librarian)]
    public async Task<ActionResult<LoanResponse>> Return(int id)
    {
        Loan? loan = await _db.Loans.Include(l => l.Items).FirstOrDefaultAsync(l => l.Id == id);
        if (loan == null)
        {
            return NotFound(new { message = $"找不到編號 {id} 的借閱單" });
        }

        if (loan.Status != LoanStatus.PickedUp)
        {
            return Conflict(new { message = $"目前狀態是 {loan.Status}，不能歸還" });
        }

        await RestoreCopiesAsync(loan);
        loan.Status = LoanStatus.Returned;
        loan.UpdatedAt = DateTime.UtcNow;

        // 「把館藏加回去」和「改狀態」在同一次存檔裡，所以是同一個交易。
        await _db.SaveChangesAsync();

        return ToResponse(loan);
    }

    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<LoanResponse>> Cancel(int id)
    {
        Loan? loan = await _db.Loans.Include(l => l.Items).FirstOrDefaultAsync(l => l.Id == id);
        if (loan == null || (loan.UserId != User.GetUserId() && !User.IsLibrarian()))
        {
            return NotFound(new { message = $"找不到編號 {id} 的借閱單" });
        }

        // 只有還沒取書的可以取消。
        if (loan.Status != LoanStatus.Requested)
        {
            return Conflict(new { message = $"目前狀態是 {loan.Status}，不能取消" });
        }

        await RestoreCopiesAsync(loan);
        loan.Status = LoanStatus.Cancelled;
        loan.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ToResponse(loan);
    }

    private async Task RestoreCopiesAsync(Loan loan)
    {
        foreach (LoanItem item in loan.Items)
        {
            Book? book = await _db.Books.FirstOrDefaultAsync(b => b.Id == item.BookId);
            if (book != null)
            {
                book.Copies += item.Quantity;
            }
        }
    }

    private static LoanResponse ToResponse(Loan loan)
    {
        List<LoanItemResponse> items = loan.Items
            .Select(i => new LoanItemResponse(i.BookId, i.BookTitle, i.UnitPrice, i.Quantity))
            .ToList();

        return new LoanResponse(loan.Id, loan.UserId, loan.Status.ToString(), loan.TotalDeposit, loan.CreatedAt, items);
    }
}
