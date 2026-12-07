# 第 10 週 Bug 1：測試單獨跑會過，一起跑就失敗

## 錯誤回報

> 同事：我寫的測試一個一個跑都是綠的，全部一起跑就有幾個紅的，而且每次紅的不一樣。

## 有問題的程式

```csharp
public class OrderServiceTests
{
    private static readonly EcommerceDbContext Db = new EcommerceDbContext(
        new DbContextOptionsBuilder<EcommerceDbContext>().UseInMemoryDatabase("test-db").Options);

    public OrderServiceTests()
    {
        if (!Db.Products.Any())
        {
            Db.Products.Add(new Product { Id = 1, Name = "滑鼠", Price = 590, Stock = 3 });
            Db.SaveChanges();
        }
    }

    [Fact]
    public async Task 下單成功_庫存減少()
    {
        await new OrderService(Db).CreateAsync(1, Request((1, 2)));
        Assert.Equal(1, Db.Products.Single().Stock);
    }

    [Fact]
    public async Task 庫存不足_下單失敗()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            new OrderService(Db).CreateAsync(1, Request((1, 4))));
    }

    [Fact]
    public async Task 買剛好的數量_庫存歸零()
    {
        await new OrderService(Db).CreateAsync(1, Request((1, 3)));
        Assert.Equal(0, Db.Products.Single().Stock);
    }
}
```

## 你要交的東西

1. 原因。
2. 為什麼每次失敗的測試不一樣？
3. 修正後的寫法。
4. 一個好的測試應該具備什麼性質，才不會發生這種事？
