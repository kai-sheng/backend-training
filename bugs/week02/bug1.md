# Bug 1：報表的商品數量暴增

## 錯誤回報

> 行銷部：我要一份「商品名稱和分類名稱」的清單。資料庫明明只有 200 個商品，這份清單卻有 1600 列，每個商品都重複出現，而且分類都不一樣。

## 有問題的 SQL

```sql
SELECT p.Name AS ProductName, c.Name AS CategoryName
FROM Products AS p, Categories AS c
ORDER BY p.Name;
```

## 你要交的東西

1. 原因：為什麼是 1600 列？這個數字怎麼來的？
2. 修正後的 SQL，以及它回傳幾列。
3. 以後怎麼在交出報表之前就發現這種錯誤？
