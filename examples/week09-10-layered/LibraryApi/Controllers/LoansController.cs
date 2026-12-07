using LibraryApi.Dtos;
using LibraryApi.Models;
using LibraryApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

// 跟第 7–8 週的版本對照：Controller 現在只做三件事。
//   1. 從請求裡取出資料（網址、內容、標頭、登入者）
//   2. 交給 Service
//   3. 把結果轉成回應
// 找不到、不合格、違反規則的情況都沒有出現在這裡，
// Service 會丟出例外，由 ExceptionHandlingMiddleware 統一轉成錯誤回應。
[ApiController]
[Route("loans")]
[Authorize]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loans;

    public LoansController(ILoanService loans)
    {
        _loans = loans;
    }

    [HttpPost]
    public async Task<ActionResult<LoanResponse>> Create(
        CreateLoanRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey)
    {
        Loan loan = await _loans.CreateAsync(User.GetUserId(), request, idempotencyKey);
        return Created($"/loans/{loan.Id}", ToResponse(loan));
    }

    [HttpGet]
    public async Task<List<LoanResponse>> GetAll([FromQuery] LoanStatus? status)
    {
        List<Loan> loans = await _loans.ListAsync(User.GetUserId(), User.IsLibrarian(), status);
        return loans.Select(ToResponse).ToList();
    }

    [HttpGet("{id}")]
    public async Task<LoanResponse> GetById(int id)
    {
        return ToResponse(await _loans.GetAsync(id, User.GetUserId(), User.IsLibrarian()));
    }

    [HttpPost("{id}/pickup")]
    [Authorize(Roles = Roles.Librarian)]
    public async Task<LoanResponse> PickUp(int id)
    {
        return ToResponse(await _loans.PickUpAsync(id));
    }

    [HttpPost("{id}/return")]
    [Authorize(Roles = Roles.Librarian)]
    public async Task<LoanResponse> Return(int id)
    {
        return ToResponse(await _loans.ReturnAsync(id));
    }

    [HttpPost("{id}/cancel")]
    public async Task<LoanResponse> Cancel(int id)
    {
        return ToResponse(await _loans.CancelAsync(id, User.GetUserId(), User.IsLibrarian()));
    }

    private static LoanResponse ToResponse(Loan loan)
    {
        List<LoanItemResponse> items = loan.Items
            .Select(i => new LoanItemResponse(i.BookId, i.BookTitle, i.UnitPrice, i.Quantity))
            .ToList();

        return new LoanResponse(loan.Id, loan.UserId, loan.Status.ToString(), loan.TotalDeposit, loan.CreatedAt, items);
    }
}
