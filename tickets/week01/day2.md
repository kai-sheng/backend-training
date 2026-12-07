# 第 1 週第 2 天作業：Product 類別與商品清單

開始之前，先完成範例 [`day2-class-and-list`](../../examples/week01/day2-class-and-list/) 裡 README 的所有問題。

作業分四個難度，由上往下做。**簡單和普通都完成，今天才算過關。**
每一項驗收都要實際發請求確認，結果一樣才能打勾。把每個驗收用的請求都存進你專案的 `.http` 檔。

## 簡單（必做）

1. 建立 `Product` 類別，放在獨立的檔案 `Product.cs`：

   | 屬性 | 型別 | 說明 |
   | --- | --- | --- |
   | Id | 整數 | 商品編號 |
   | Name | 文字 | 商品名稱 |
   | Category | 文字 | 分類 |
   | Price | 金額 | 價格 |
   | Stock | 整數 | 庫存數量 |

2. 在 `Program.cs` 建立一個商品清單，放 5 筆商品。
3. `GET /products` 改成回傳整個清單。昨天用來放名稱、分類、價格的變數可以刪掉了。

**驗收**

- [ ] `GET /products` 回傳 5 筆商品，每筆有 id、name、category、price、stock
- [ ] price 用的是 decimal

## 普通（必做）

1. 商品增加到 10 筆，至少 3 種分類，至少 2 筆庫存是 0。
2. `Product` 加兩個屬性：`IsActive`（是否上架，布林）和 `CreatedAt`（建立時間，`DateTime`）。10 筆裡至少 1 筆是未上架。
3. `GET /products/count`：回傳商品總筆數。
4. `GET /shop` 的「商品總數」改成從清單取得，不再是寫死的數字。

**驗收**

- [ ] `GET /products` 回傳 10 筆，每筆多了 isActive 和 createdAt
- [ ] `GET /products/count` 回傳 10
- [ ] 在清單裡多加一筆商品，`/products/count` 和 `/shop` 的數字都自動變成 11

## 困難（時間夠就要做）

`GET /products/stats`：回傳整間店的統計。

```json
{ "productCount": 10, "totalStock": 87, "totalStockValue": 152340, "outOfStockCount": 2 }
```

- `totalStock`：所有商品的庫存加總。
- `totalStockValue`：每個商品的「價格 × 庫存」加總。
- `outOfStockCount`：庫存是 0 的商品有幾筆。

這題需要把清單裡的每一筆拿出來算，寫法第 4 天才會教，今天請自己查資料。先用紙筆算出正確答案，再跟程式的結果對。

**驗收**

- [ ] 四個數字都跟你用紙筆算的一樣
- [ ] 改掉某一筆商品的庫存，統計結果跟著變

## 挑戰（選做，需要自己查資料）

1. `GET /categories`：回傳所有分類，分類名稱不能重複，每個分類要帶出它有幾筆商品。

   ```json
   [ { "name": "電腦周邊", "productCount": 4 }, { "name": "生活用品", "productCount": 3 } ]
   ```

2. `GET /products` 回傳的每一筆多一個欄位 `stockValue`（價格 × 庫存）。`Product` 類別本身不要加這個屬性，請研究怎麼在回傳的時候組出新的形狀。

**驗收**

- [ ] `GET /categories` 沒有重複的分類，各分類筆數加起來等於商品總數
- [ ] `GET /products` 每筆都有 stockValue，而且 `Product.cs` 裡沒有這個屬性

## 收工前

用自己的話回答：類別和物件差在哪裡？`List<Product>` 的角括號裡為什麼要寫 Product？資料放在清單裡，程式重開之後還在嗎？
