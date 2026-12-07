using LibraryApi.Exceptions;
using LibraryApi.Models;

namespace LibraryApi.Services;

// 借閱的規則集中在這裡。這些方法不碰資料庫、不碰 HTTP，
// 給它輸入就有固定的輸出，所以最容易寫測試。
public static class LoanRules
{
    public static bool CanTransition(LoanStatus from, LoanStatus to)
    {
        return (from, to) switch
        {
            (LoanStatus.Requested, LoanStatus.PickedUp) => true,
            (LoanStatus.Requested, LoanStatus.Cancelled) => true,
            (LoanStatus.PickedUp, LoanStatus.Returned) => true,
            _ => false,
        };
    }

    public static void EnsureCanTransition(LoanStatus from, LoanStatus to)
    {
        if (!CanTransition(from, to))
        {
            throw new BusinessRuleException($"借閱單目前是 {from}，不能變更為 {to}");
        }
    }

    public static decimal CalculateDeposit(IEnumerable<LoanItem> items)
    {
        return items.Sum(i => i.UnitPrice * i.Quantity);
    }
}
