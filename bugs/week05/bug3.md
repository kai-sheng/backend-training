# 第 5 週 Bug 3：過期的 token 還是可以用

## 錯誤回報

> 測試：token 的有效時間設定是 30 分鐘，可是我昨天拿到的 token 今天還能用。

## 有問題的程式

```csharp
options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = false,
    ValidateAudience = false,
    ValidateLifetime = false,
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = key,
    ClockSkew = TimeSpan.FromDays(1),
};
```

## 你要交的東西

1. 這段設定有哪些問題？每一個各代表什麼風險？
2. 修正後的設定。
3. `ClockSkew` 是做什麼用的？合理的值大概是多少？
4. 怎麼測試「過期的 token 會被拒絕」，不用真的等 30 分鐘？
