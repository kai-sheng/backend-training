using LibraryApi.Exceptions;
using LibraryApi.Models;
using LibraryApi.Services;

namespace LibraryApi.Tests;

// 測試的名稱寫成一句話：什麼情況下、應該怎樣。
// 把所有測試的名稱列出來，讀起來就是這個系統的規格。
public class LoanRulesTests
{
    // [Theory] + [InlineData]：同一個測試，用好幾組資料各跑一次。
    [Theory]
    [InlineData(LoanStatus.Requested, LoanStatus.PickedUp)]
    [InlineData(LoanStatus.Requested, LoanStatus.Cancelled)]
    [InlineData(LoanStatus.PickedUp, LoanStatus.Returned)]
    public void 合法的狀態變更_應該允許(LoanStatus from, LoanStatus to)
    {
        Assert.True(LoanRules.CanTransition(from, to));
    }

    [Theory]
    [InlineData(LoanStatus.Requested, LoanStatus.Returned)]   // 還沒取書就歸還
    [InlineData(LoanStatus.PickedUp, LoanStatus.Cancelled)]   // 取書之後才取消
    [InlineData(LoanStatus.PickedUp, LoanStatus.Requested)]   // 往回走
    [InlineData(LoanStatus.Returned, LoanStatus.PickedUp)]    // 已歸還又取書
    [InlineData(LoanStatus.Cancelled, LoanStatus.PickedUp)]   // 已取消又取書
    [InlineData(LoanStatus.Requested, LoanStatus.Requested)]  // 沒有變
    public void 不合法的狀態變更_應該拒絕(LoanStatus from, LoanStatus to)
    {
        Assert.False(LoanRules.CanTransition(from, to));
    }

    [Fact]
    public void 不合法的狀態變更_應該丟出商業規則例外()
    {
        Assert.Throws<BusinessRuleException>(() =>
            LoanRules.EnsureCanTransition(LoanStatus.Returned, LoanStatus.Cancelled));
    }

    [Fact]
    public void 押金_是每一項的單價乘數量再加總()
    {
        // Arrange：準備資料
        List<LoanItem> items = new List<LoanItem>
        {
            new LoanItem { UnitPrice = 580, Quantity = 1 },
            new LoanItem { UnitPrice = 320, Quantity = 2 },
        };

        // Act：執行要測的東西
        decimal deposit = LoanRules.CalculateDeposit(items);

        // Assert：確認結果
        Assert.Equal(1220, deposit);
    }
}
