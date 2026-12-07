# Bug 4（困難）：沒有商品的分類從報表消失，數字也不對

## 錯誤回報

> 營運部：我要一份「每個分類有幾個上架中的商品」，沒有商品的分類也要列出來，顯示 0。
> 第一版：新開的「季節限定」分類還沒有商品，報表裡找不到它。
> 工程師改了第二版之後，「季節限定」出現了，但是顯示 1，不是 0。

## 準備

先新增一個沒有商品的分類：

```sql
INSERT INTO Categories (Name) VALUES (N'季節限定');
```

## 第一版

```sql
SELECT c.Name, COUNT(*) AS ActiveProductCount
FROM Categories AS c
LEFT JOIN Products AS p ON p.CategoryId = c.Id
WHERE p.IsActive = 1
GROUP BY c.Name;
```

## 第二版

```sql
SELECT c.Name, COUNT(*) AS ActiveProductCount
FROM Categories AS c
LEFT JOIN Products AS p ON p.CategoryId = c.Id AND p.IsActive = 1
GROUP BY c.Name;
```

## 你要交的東西

1. 第一版：「季節限定」為什麼消失？
2. 第二版：為什麼是 1？
3. 正確的第三版。
4. 另外想一想：如果某個分類有商品，但全部都下架了，三個版本各會顯示什麼？實際做一次驗證你的答案。
