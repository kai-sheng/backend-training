# Bug 2：分類均價報表跑不出來

## 錯誤回報

> 同事：我想看每個分類的平均價格，順便列出商品名稱，可是這段 SQL 一執行就報錯。

## 有問題的 SQL

```sql
SELECT c.Name AS CategoryName, p.Name AS ProductName, AVG(p.Price) AS AveragePrice
FROM Products AS p
INNER JOIN Categories AS c ON p.CategoryId = c.Id
GROUP BY c.Name;
```

## 你要交的東西

1. 執行它，把錯誤訊息用自己的話翻譯一次。
2. 原因：資料庫為什麼不知道該怎麼做？
3. 同事的需求其實有兩種可能的意思。寫出這兩種意思，並各寫一段正確的 SQL。
