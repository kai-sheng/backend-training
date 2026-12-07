# 第 7 週 Bug 3：金額差了幾分錢，還有人用 1 元買到商品

## 錯誤回報

> 會計：有些訂單的總金額跟明細加起來差 0.01 元。另外有一張訂單，三個商品總金額是 1 元。

## 有問題的程式

```csharp
public class OrderRequest
{
    public List<OrderItemRequest> Items { get; set; } = new();
    public double Total { get; set; }
}

// 下單
double subtotal = 0;
foreach (var item in request.Items)
{
    Product product = await _db.Products.FirstAsync(p => p.Id == item.ProductId);
    subtotal += (double)product.Price * item.Quantity * 1.05;
}

order.Total = (decimal)request.Total;
```

## 你要交的東西

1. 差 0.01 元的原因。自己寫幾行程式重現 `double` 的誤差。
2. 1 元訂單的原因。
3. 修正後的程式。
4. 含稅金額的四捨五入，應該每一項各自進位，還是加總之後再進位？兩種結果會不一樣，寫個例子。
