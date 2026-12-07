# 第 3 週 Bug 3：批次調整庫存，做到一半失敗

## 錯誤回報

> 倉管：我一次送 50 個商品的進貨數量，第 30 個的商品編號打錯了，API 回了錯誤。結果前 29 個已經加了庫存，我不知道哪些有加、哪些沒有，重送又怕加兩次。

## 有問題的程式

```csharp
app.MapPost("/products/stock/batch", async (List<StockChange> changes, EcommerceDbContext db) =>
{
    foreach (StockChange change in changes)
    {
        Product? product = await db.Products.FirstOrDefaultAsync(p => p.Id == change.ProductId);
        if (product == null)
        {
            return Results.NotFound(new { message = $"找不到商品 {change.ProductId}" });
        }

        product.Stock += change.Delta;
        await db.SaveChangesAsync();
    }

    return Results.NoContent();
});
```

## 你要交的東西

1. 原因。
2. 修正成「全部成功或全部不做」，寫出兩種做法。
3. 修正前後各送出幾次寫入？
4. 倉管擔心的「重送會不會加兩次」，你的修正解決了嗎？沒有的話還缺什麼？（第 10 週會處理）
