# 第 7 週 Bug 2：舊訂單的金額變了

## 錯誤回報

> 會計：上個月的營收報表，這個月重跑一次數字不一樣。查了一下，是行銷這個月把幾個商品調漲了。

## 有問題的程式

```csharp
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
}

// 計算訂單金額
decimal total = order.Items.Sum(i => i.Product!.Price * i.Quantity);
```

## 你要交的東西

1. 原因。
2. 修正後的設計（實體和計算方式）。
3. 已經存在的舊訂單，金額資料已經遺失了，可以怎麼補救？有哪些資料來源可以用？
4. 除了價格，還有哪些商品資料也應該在下單時保留下來？
