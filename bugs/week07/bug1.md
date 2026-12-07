# 第 7 週 Bug 1：庫存扣了，訂單卻不見了

## 錯誤回報

> 客服：客人說下單時畫面顯示錯誤，他就沒再買了。但我們盤點發現那個商品的庫存少了 2 個，系統裡也找不到對應的訂單。

## 有問題的程式

```csharp
foreach (OrderItemRequest item in request.Items)
{
    Product product = await _db.Products.FirstAsync(p => p.Id == item.ProductId);
    product.Stock -= item.Quantity;
    await _db.SaveChangesAsync();

    order.Items.Add(new OrderItem { ProductId = product.Id, UnitPrice = product.Price, Quantity = item.Quantity });
}

order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);
_db.Orders.Add(order);
await _db.SaveChangesAsync();
```

## 你要交的東西

1. 客人看到的「錯誤」可能是哪些情況造成的？至少列三種。
2. 為什麼庫存少了但沒有訂單？
3. 這段程式還有另外兩個問題（跟庫存檢查和找不到商品有關），找出來。
4. 修正後的程式。
