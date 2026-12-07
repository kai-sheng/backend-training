# 第 4 週 Bug 1：分頁的總筆數不對，而且翻頁會漏資料

## 錯誤回報

> 前端：搜尋「滑鼠」有 12 個結果，可是 API 的 total 永遠是 200，頁碼列顯示 20 頁。另外有使用者說翻頁時有的商品會消失，重新整理又出現在別頁。

## 有問題的程式

```csharp
[HttpGet]
public async Task<PagedResult<ProductResponse>> GetAll(string? keyword, int page = 1, int pageSize = 10)
{
    int total = await _db.Products.CountAsync();

    IQueryable<Product> query = _db.Products.Skip((page - 1) * pageSize).Take(pageSize);

    if (!string.IsNullOrWhiteSpace(keyword))
    {
        query = query.Where(p => p.Name.Contains(keyword));
    }

    List<ProductResponse> items = await query
        .Select(p => new ProductResponse(p.Id, p.Name, p.Price))
        .ToListAsync();

    return new PagedResult<ProductResponse> { Items = items, Total = total, Page = page, PageSize = pageSize };
}
```

## 你要交的東西

1. 這段程式有三個問題，全部找出來。
2. 各自會造成什麼現象？
3. 修正後的程式。
4. 「翻頁時商品會消失」為什麼不是每次都發生？
