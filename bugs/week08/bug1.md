# 第 8 週 Bug 1：取消訂單後庫存數字不對

## 錯誤回報

> 倉管：系統顯示某商品庫存 15 個，實際盤點只有 10 個。查了紀錄，有一張買 5 個的訂單被客人和客服各按了一次取消。另外有的訂單取消了，庫存卻完全沒加回去。

## 有問題的程式

```csharp
[HttpPost("{id}/cancel")]
public async Task<IActionResult> Cancel(int id)
{
    Order? order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id);
    if (order == null) return NotFound();

    foreach (OrderItem item in order.Items)
    {
        Product product = await _db.Products.FirstAsync(p => p.Id == item.ProductId);
        product.Stock += item.Quantity;
    }
    await _db.SaveChangesAsync();

    order.Status = OrderStatus.Cancelled;
    await _db.SaveChangesAsync();

    return NoContent();
}
```

## 你要交的東西

1. 「庫存完全沒加回去」的原因（提示：`order.Items` 裡有東西嗎？）。
2. 「加了兩次」的原因。
3. 這段程式還缺了哪些檢查？至少兩項。
4. 修正後的程式。
