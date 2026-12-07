// 主題 5：把方法當成參數傳遞（委派、Func、Action、lambda）

// 委派（delegate）是一種型別，它描述「方法的長相」：收什麼參數、回傳什麼。
// 這一個的意思是：收一個 decimal、回傳一個 decimal 的方法。
public delegate decimal DiscountRule(decimal price);

public static class T05_Delegates
{
    // 這個方法的第二個參數不是資料，是「一個方法」。怎麼折扣由呼叫的人決定。
    private static decimal ApplyDiscount(decimal price, DiscountRule rule)
    {
        return rule(price);
    }

    private static decimal TenPercentOff(decimal price)
    {
        return price * 0.9m;
    }

    private static decimal Minus100(decimal price)
    {
        return price - 100;
    }

    // 自己寫一個簡化版的 Where：條件是呼叫的人傳進來的方法。
    private static List<int> Filter(List<int> numbers, Func<int, bool> condition)
    {
        List<int> result = new List<int>();
        foreach (int n in numbers)
        {
            if (condition(n))
            {
                result.Add(n);
            }
        }

        return result;
    }

    public static void Run()
    {
        // 傳方法的名字進去（後面沒有括號，因為不是要呼叫它，是要把它交出去）。
        Console.WriteLine(ApplyDiscount(1000, TenPercentOff));
        Console.WriteLine(ApplyDiscount(1000, Minus100));

        // lambda：不另外取名字，當場寫一個方法。箭頭左邊是參數，右邊是回傳值。
        Console.WriteLine(ApplyDiscount(1000, price => price / 2));

        // 不用自己宣告 delegate，內建的就夠用了：
        //   Func<輸入, 輸出>：有回傳值
        //   Action<輸入>：沒有回傳值
        Func<decimal, decimal> half = price => price / 2;
        Func<int, int, int> add = (a, b) => a + b;
        Action<string> print = message => Console.WriteLine($"[訊息] {message}");

        Console.WriteLine(half(1000));
        Console.WriteLine(add(2, 3));
        print("Action 沒有回傳值");

        // 方法可以存在變數裡，也可以之後再換成別的。
        DiscountRule rule = TenPercentOff;
        Console.WriteLine(rule(500));
        rule = Minus100;
        Console.WriteLine(rule(500));

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
        List<int> even = Filter(numbers, n => n % 2 == 0);
        Console.WriteLine(string.Join(", ", even));

        // 現在回頭看這一行：Where 的參數就是一個 Func<int, bool>。
        // 你從第 1 週第 3 天就一直在「把方法當參數傳」了。
        Console.WriteLine(string.Join(", ", numbers.Where(n => n > 3)));

        // lambda 可以用到外面的變數（閉包）。先猜：下面印出什麼？
        int threshold = 2;
        Func<int, bool> biggerThan = n => n > threshold;
        threshold = 4;
        Console.WriteLine(string.Join(", ", Filter(numbers, biggerThan)));
    }
}
