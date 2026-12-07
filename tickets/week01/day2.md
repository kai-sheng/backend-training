# 第 1 週第 2 天：Product 類別與商品清單

## 開始之前

先完成範例 [`day2-class-and-list`](../../examples/week01/day2-class-and-list/) 裡 README 的所有問題。

## 目標

把商品變成一個類別，並讓 API 回傳多筆商品。

## 需求

1. 建立 `Product` 類別，放在獨立的檔案 `Product.cs`，包含五個屬性：

   | 屬性 | 型別 | 說明 |
   | --- | --- | --- |
   | Id | 整數 | 商品編號 |
   | Name | 文字 | 商品名稱 |
   | Category | 文字 | 分類 |
   | Price | 金額 | 價格 |
   | Stock | 整數 | 庫存數量 |

2. 在 `Program.cs` 建立一個商品清單，裡面放 5 筆商品，至少包含 2 種分類，其中至少 1 筆庫存是 0。
3. `GET /products` 改成回傳整個清單。

## 驗收標準

每一項都要實際發請求確認，結果一樣才能打勾。

- [ ] `GET /products` 回傳 5 筆商品
- [ ] 每一筆都有 id、name、category、price、stock
- [ ] price 用的是 decimal，不是 int 或 double
- [ ] 昨天的變數（名稱、分類、價格）已經刪掉，沒有殘留用不到的程式

## 提示

- 型別要選哪一個，對照範例的 `Book.cs`。
- 金額為什麼不用 double？這題可以問 AI 家教，請它舉一個算錯的例子。

## 完成之後

用自己的話解釋：類別和物件差在哪裡？`List<Product>` 的角括號裡為什麼要寫 Product？
