using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Exceptions;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Services;

// 介面：只寫「能做哪些事」，不寫「怎麼做」。
// Controller 只認得這個介面，不知道背後是哪一個類別在做事。
public interface ILoanService
{
    Task<Loan> CreateAsync(int userId, CreateLoanRequest request, string? idempotencyKey);
    Task<List<Loan>> ListAsync(int userId, bool isLibrarian, LoanStatus? status);
    Task<Loan> GetAsync(int id, int userId, bool isLibrarian);
    Task<Loan> PickUpAsync(int id);
    Task<Loan> ReturnAsync(int id);
    Task<Loan> CancelAsync(int id, int userId, bool isLibrarian);
}

public class LoanService : ILoanService
{
    private readonly LibraryDbContext _db;
    private readonly ILogger<LoanService> _logger;

    public LoanService(LibraryDbContext db, ILogger<LoanService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<Loan> CreateAsync(int userId, CreateLoanRequest request, string? idempotencyKey)
    {
        // 冪等：同一個人用同一個識別碼重送，直接回傳上次建立的那一張，不再建立新的。
        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            Loan? existing = await _db.Loans
                .Include(l => l.Items)
                .FirstOrDefaultAsync(l => l.UserId == userId && l.IdempotencyKey == idempotencyKey);

            if (existing != null)
            {
                _logger.LogInformation("重複的請求，回傳既有的借閱單 {LoanId}", existing.Id);
                return existing;
            }
        }

        if (request.Items.Count == 0)
        {
            throw new InvalidRequestException("至少要借一本書");
        }

        if (request.Items.Any(i => i.Quantity <= 0))
        {
            throw new InvalidRequestException("數量必須大於 0");
        }

        if (request.Items.Select(i => i.BookId).Distinct().Count() != request.Items.Count)
        {
            throw new InvalidRequestException("同一本書請合併成一筆");
        }

        // 第一步：全部檢查完，確定每一本都借得到。這一步不改任何資料。
        List<int> bookIds = request.Items.Select(i => i.BookId).ToList();
        List<Book> books = await _db.Books
            .Where(b => bookIds.Contains(b.Id) && b.IsAvailable)
            .ToListAsync();

        foreach (LoanItemRequest item in request.Items)
        {
            Book? book = books.FirstOrDefault(b => b.Id == item.BookId);
            if (book == null)
            {
                throw new NotFoundException($"找不到編號 {item.BookId} 的書");
            }

            if (book.Copies < item.Quantity)
            {
                throw new BusinessRuleException($"《{book.Title}》只剩 {book.Copies} 本");
            }
        }

        // 第二步：確定都沒問題，才開始扣館藏和建立借閱單。
        Loan loan = new Loan
        {
            UserId = userId,
            Status = LoanStatus.Requested,
            CreatedAt = DateTime.UtcNow,
            IdempotencyKey = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey,
        };

        foreach (LoanItemRequest item in request.Items)
        {
            Book book = books.First(b => b.Id == item.BookId);
            book.Copies -= item.Quantity;

            loan.Items.Add(new LoanItem
            {
                BookId = book.Id,
                BookTitle = book.Title,
                UnitPrice = book.Price,
                Quantity = item.Quantity,
            });
        }

        loan.TotalDeposit = LoanRules.CalculateDeposit(loan.Items);
        _db.Loans.Add(loan);

        // 只存檔一次，所以「扣館藏」和「建立借閱單」本來就在同一個交易裡。
        // 如果這時候別的請求剛好也改了同一本書，Book.RowVersion 對不上，
        // 這裡會丟出 DbUpdateConcurrencyException，整次存檔都不算數。這就是防止超借的地方。
        await _db.SaveChangesAsync();

        _logger.LogInformation("使用者 {UserId} 建立了借閱單 {LoanId}，共 {ItemCount} 種書，押金 {TotalDeposit}",
            userId, loan.Id, loan.Items.Count, loan.TotalDeposit);

        return loan;
    }

    public async Task<List<Loan>> ListAsync(int userId, bool isLibrarian, LoanStatus? status)
    {
        IQueryable<Loan> query = _db.Loans.Include(l => l.Items);

        if (!isLibrarian)
        {
            query = query.Where(l => l.UserId == userId);
        }

        if (status != null)
        {
            query = query.Where(l => l.Status == status);
        }

        return await query.OrderByDescending(l => l.CreatedAt).ToListAsync();
    }

    public async Task<Loan> GetAsync(int id, int userId, bool isLibrarian)
    {
        Loan? loan = await _db.Loans.Include(l => l.Items).FirstOrDefaultAsync(l => l.Id == id);

        if (loan == null || (loan.UserId != userId && !isLibrarian))
        {
            throw new NotFoundException($"找不到編號 {id} 的借閱單");
        }

        return loan;
    }

    public async Task<Loan> PickUpAsync(int id)
    {
        Loan loan = await FindAsync(id);
        LoanRules.EnsureCanTransition(loan.Status, LoanStatus.PickedUp);

        loan.Status = LoanStatus.PickedUp;
        loan.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("借閱單 {LoanId} 已取書", loan.Id);
        return loan;
    }

    public async Task<Loan> ReturnAsync(int id)
    {
        Loan loan = await FindAsync(id);
        LoanRules.EnsureCanTransition(loan.Status, LoanStatus.Returned);

        await RestoreCopiesAsync(loan);
        loan.Status = LoanStatus.Returned;
        loan.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("借閱單 {LoanId} 已歸還", loan.Id);
        return loan;
    }

    public async Task<Loan> CancelAsync(int id, int userId, bool isLibrarian)
    {
        Loan loan = await GetAsync(id, userId, isLibrarian);
        LoanRules.EnsureCanTransition(loan.Status, LoanStatus.Cancelled);

        await RestoreCopiesAsync(loan);
        loan.Status = LoanStatus.Cancelled;
        loan.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("借閱單 {LoanId} 已由使用者 {UserId} 取消", loan.Id, userId);
        return loan;
    }

    private async Task<Loan> FindAsync(int id)
    {
        Loan? loan = await _db.Loans.Include(l => l.Items).FirstOrDefaultAsync(l => l.Id == id);
        if (loan == null)
        {
            throw new NotFoundException($"找不到編號 {id} 的借閱單");
        }

        return loan;
    }

    private async Task RestoreCopiesAsync(Loan loan)
    {
        List<int> bookIds = loan.Items.Select(i => i.BookId).ToList();
        List<Book> books = await _db.Books.Where(b => bookIds.Contains(b.Id)).ToListAsync();

        foreach (LoanItem item in loan.Items)
        {
            Book? book = books.FirstOrDefault(b => b.Id == item.BookId);
            if (book != null)
            {
                book.Copies += item.Quantity;
            }
        }
    }
}
