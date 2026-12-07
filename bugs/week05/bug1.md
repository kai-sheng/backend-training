# 第 5 週 Bug 1：金鑰被 commit 進 repo

## 錯誤回報

> 資安：我們的公開 repo 裡有 JWT 的簽章金鑰和資料庫密碼。已經有人用自己簽的 token 以管理員身分登入了。

## 有問題的程式

```csharp
// Program.cs
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("my-super-secret-key-1234567890abcd"));

// appsettings.json（已 commit）
// "ConnectionStrings": { "Default": "Server=prod-db;User Id=sa;Password=P@ssw0rd!2026" }
```

## 你要交的東西

1. 有了金鑰，攻擊者為什麼能以管理員身分登入？一步一步寫出來。
2. 現在立刻要做的事，依優先順序列出。
3. 把那幾行刪掉再 commit 一次，為什麼不夠？
4. 之後怎麼防止再發生？
