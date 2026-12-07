# 第 3 週 Bug 1：商品列表越來越慢

## 錯誤回報

> 營運：商品列表原本很快，商品變多之後每次都要等好幾秒。DBA 說這支 API 每呼叫一次，資料庫就收到 201 條查詢。

## 有問題的程式

```csharp
app.MapGet("/products", async (EcommerceDbContext db) =>
{
    List<Product> products = await db.Products.ToListAsync();
    List<object> result = new List<object>();

    foreach (Product product in products)
    {
        Category? category = await db.Categories.FirstOrDefaultAsync(c => c.Id == product.CategoryId);
        result.Add(new { product.Id, product.Name, CategoryName = category?.Name });
    }

    return result;
});
```

## 你要交的東西

1. 201 這個數字是怎麼來的？
2. 修正後的程式，以及它送出幾條 SQL。
3. 這種問題有個名字，查出來。之後怎麼在開發時就發現它？
