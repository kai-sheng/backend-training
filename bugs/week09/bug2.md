# 第 9 週 Bug 2：有時候 500，有時候什麼都沒發生

## 錯誤回報

> 測試：查不存在的訂單，有時候得到 500。另外取消訂單時如果資料庫剛好有問題，API 回 204 成功，但訂單其實沒有被取消。

## 有問題的程式

```csharp
public async Task<Order?> GetAsync(int id)
{
    return await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
}

public async Task CancelAsync(int id)
{
    try
    {
        Order? order = await GetAsync(id);
        order!.Status = OrderStatus.Cancelled;
        await _db.SaveChangesAsync();
    }
    catch (Exception)
    {
        // 忽略錯誤
    }
}

// Controller
[HttpGet("{id}")]
public async Task<OrderResponse> GetById(int id)
{
    Order? order = await _orders.GetAsync(id);
    return ToResponse(order!);
}
```

## 你要交的東西

1. 500 的原因。
2. 「回 204 但沒有取消」的原因。
3. 空的 `catch` 為什麼危險？它把哪些問題藏起來了？
4. 修正後的程式。
5. `!`（驚嘆號）在這裡做了什麼？它有讓程式變安全嗎？
