# 第 3 週 Bug 2：API 偶爾回傳奇怪的東西

## 錯誤回報

> 前端：新增商品的 API 有時候回 201 但資料庫沒有資料；另一支查詢 API 回傳的 JSON 裡不是商品，而是一堆看不懂的欄位（`isCompleted`、`status`、`result`）。

## 有問題的程式

```csharp
app.MapPost("/products", async (ProductRequest request, EcommerceDbContext db) =>
{
    Product product = new Product { Name = request.Name, Price = request.Price, CategoryId = request.CategoryId };
    db.Products.Add(product);
    db.SaveChangesAsync();
    return Results.Created($"/products/{product.Id}", product);
});

app.MapGet("/products/first", (EcommerceDbContext db) =>
{
    var product = db.Products.FirstOrDefaultAsync();
    return Results.Ok(product);
});
```

## 你要交的東西

1. 兩支 API 各自的原因。
2. 修正後的程式。
3. 第一支為什麼是「有時候」沒有資料，不是每次？
4. 編譯器其實有給提示，是什麼？
