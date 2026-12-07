# 第 6 週 Bug 1：權限的三個漏洞

## 錯誤回報

> 外部通報：貴站有三個權限問題。一、沒登入也能刪除分類。二、任何買家都能看全站會員名單。三、買家可以調整商品庫存。

## 有問題的程式

```csharp
[ApiController]
[Route("categories")]
public class CategoriesController : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CategoryRequest request) { /* ... */ }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) { /* ... */ }
}

[ApiController]
[Route("users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<List<UserResponse>> GetAll() { /* ... */ }
}

[ApiController]
[Route("products")]
[Authorize]
public class ProductsController : ControllerBase
{
    [HttpPatch("{id}/stock")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> AdjustStock(int id, StockRequest request) { /* ... */ }
}
```

## 你要交的東西

1. 三個問題各自的原因。
2. 修正後的程式。
3. 第三個問題跟通報的描述不完全一樣，實際的行為是什麼？試了才知道。
4. 有什麼做法可以讓「忘了加」變成預設安全，不是預設公開？
