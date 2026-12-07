// 主題 4：擴充方法

// 擴充方法讓你幫「別人寫的型別」加上新方法，不用改它的原始碼。
// 三個條件：放在 static 類別裡、方法本身是 static、第一個參數前面加 this。
public static class TextExtensions
{
    public static bool IsBlank(this string? text)
    {
        return string.IsNullOrWhiteSpace(text);
    }

    public static string Truncate(this string text, int maxLength)
    {
        if (text.Length <= maxLength)
        {
            return text;
        }

        return text.Substring(0, maxLength) + "…";
    }
}

public static class NumberExtensions
{
    public static bool IsBetween(this decimal value, decimal min, decimal max)
    {
        return value >= min && value <= max;
    }

    // 第一個參數可以是介面，這樣所有實作它的型別都能用。LINQ 的 Where、Select 就是這樣來的。
    public static decimal SumOfSquares(this IEnumerable<decimal> numbers)
    {
        decimal total = 0;
        foreach (decimal n in numbers)
        {
            total += n * n;
        }

        return total;
    }
}

public static class T04_ExtensionMethods
{
    public static void Run()
    {
        string title = "這是一個非常非常長的商品名稱";

        // 用起來就像是 string 本來就有這個方法。
        Console.WriteLine(title.Truncate(6));
        Console.WriteLine("   ".IsBlank());

        // 其實跟直接呼叫靜態方法是同一件事，只是寫法比較順：
        Console.WriteLine(TextExtensions.Truncate(title, 6));

        decimal price = 590;
        Console.WriteLine(price.IsBetween(500, 1000));

        List<decimal> numbers = new List<decimal> { 1, 2, 3 };
        Console.WriteLine(numbers.SumOfSquares());

        // 先猜：text 是 null，下面這行會不會當掉？一般的實例方法呢？
        string? text = null;
        Console.WriteLine(text.IsBlank());

        // 你已經用過的擴充方法：Where、Select、ToList、FirstOrDefault（LINQ 全部都是），
        // 還有 builder.Services.AddDbContext、app.MapControllers、User.GetUserId()。
    }
}
