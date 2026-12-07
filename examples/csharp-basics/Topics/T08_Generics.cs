// 主題 8：泛型

// <T> 是一個「之後再決定」的型別。用的時候才說是什麼。
public class Box<T>
{
    public T Value { get; }

    public Box(T value)
    {
        Value = value;
    }

    public override string ToString()
    {
        return $"Box 裡面裝著 {Value}（型別是 {typeof(T).Name}）";
    }
}

public static class T08_Generics
{
    // 泛型方法：同一段程式可以用在任何型別上。
    private static T FirstOrFallback<T>(List<T> items, T fallback)
    {
        if (items.Count == 0)
        {
            return fallback;
        }

        return items[0];
    }

    // where 是限制條件：T 必須是「可以比大小的」型別，這樣才能呼叫 CompareTo。
    private static T Max<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) >= 0 ? a : b;
    }

    public static void Run()
    {
        Box<int> numberBox = new Box<int>(42);
        Box<string> textBox = new Box<string>("哈囉");

        Console.WriteLine(numberBox);
        Console.WriteLine(textBox);

        // 沒有泛型的話，就得寫 IntBox、StringBox、ProductBox……每種型別一個類別。

        Console.WriteLine(FirstOrFallback(new List<string>(), "沒有資料"));
        Console.WriteLine(FirstOrFallback(new List<int> { 7, 8 }, 0));

        Console.WriteLine(Max(3, 9));
        Console.WriteLine(Max("apple", "banana"));

        // 把下面這行的註解拿掉：Box<int> 沒有實作 IComparable，所以不符合限制。
        // Console.WriteLine(Max(numberBox, numberBox));

        // 你已經用過的泛型：List<Product>、Dictionary<string, int>、Task<int>、
        // DbSet<Product>、ActionResult<T>、PagedResult<T>、ILogger<OrderService>。
    }
}
