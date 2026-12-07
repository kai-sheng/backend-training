# 第 5 週 Bug 2：會員資料 API 洩漏了不該給的欄位

## 錯誤回報

> 前端：`GET /users/me` 的回應裡有 `passwordHash`、`failedLoginCount` 這些欄位，這樣正常嗎？

## 有問題的程式

```csharp
[HttpGet("me")]
[Authorize]
public async Task<User?> GetMe()
{
    int userId = User.GetUserId();
    return await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
}
```

## 你要交的東西

1. 原因。
2. 修正後的程式。
3. 雜湊值不是原始密碼，洩漏出去有什麼關係？
4. 你的專案裡還有哪些地方可能有同樣的問題？怎麼一次檢查完？
