# 第 1 週第 1 天：建立專案，回傳一筆商品

## 開始之前

先完成範例 [`day1-hello-api`](../../examples/week01/day1-hello-api/) 裡 README 的所有問題。

## 目標

建立你自己的電商 API 專案，讓它跑起來，並回傳一筆商品資料。

## 需求

1. 用 Visual Studio 建立新專案，範本選「ASP.NET Core 空白」，專案名稱 `EcommerceApi`。
2. 新增 `GET /products`，回傳一筆你自己決定的商品，包含四個欄位：編號、名稱、分類、價格。
3. 商品的名稱、分類、價格要先放在變數裡，再組成回傳的資料。

回應範例：

```json
{
  "id": 1,
  "name": "無線滑鼠",
  "category": "電腦周邊",
  "price": 590
}
```

## 驗收標準

每一項都要實際發請求確認，結果一樣才能打勾。

- [ ] 專案可以執行，沒有錯誤
- [ ] 用瀏覽器打開 `/products` 看得到 JSON
- [ ] JSON 裡有 id、name、category、price 四個欄位
- [ ] 改掉變數的值再執行，回傳的內容會跟著變

## 提示

- 專案建立後，Visual Studio 給你的 `Program.cs` 裡可能已經有一行 `app.MapGet("/", ...)`，可以把它改掉。
- 想固定網址的 port，可以參考範例資料夾裡的 `Properties/launchSettings.json`。

## 完成之後

用自己的話回答：瀏覽器、你的程式、JSON，這三者之間發生了什麼事？寫在今天的筆記裡。
