// 主題 3：參數怎麼傳進方法

public class PriceTag
{
    public decimal Price { get; set; }
}

public static class T03_Parameters
{
    // 一般的參數：方法拿到的是一份「複製品」。
    private static void AddOne(int number)
    {
        number++;
    }

    // ref：方法拿到的是「同一個變數」，改了外面也會變。
    private static void AddOneRef(ref int number)
    {
        number++;
    }

    // 參數是物件（參考型別）：複製的是「指向物件的位置」，所以改物件的內容，外面看得到。
    private static void RaisePrice(PriceTag tag)
    {
        tag.Price += 100;
    }

    // 但是讓參數指向另一個新物件，外面的變數不受影響。
    private static void Replace(PriceTag tag)
    {
        tag = new PriceTag { Price = 9999 };
    }

    // out：用來多回傳一個值。方法裡一定要給它值。
    private static bool TryDivide(int a, int b, out int result)
    {
        if (b == 0)
        {
            result = 0;
            return false;
        }

        result = a / b;
        return true;
    }

    // params：可以傳任意個數的引數。
    private static int Sum(params int[] numbers)
    {
        int total = 0;
        foreach (int n in numbers)
        {
            total += n;
        }

        return total;
    }

    // 預設值：呼叫時可以不給。
    private static string Greet(string name, string greeting = "你好")
    {
        return $"{greeting}，{name}";
    }

    public static void Run()
    {
        int x = 10;
        AddOne(x);
        Console.WriteLine($"AddOne 之後：{x}");          // 先猜

        AddOneRef(ref x);
        Console.WriteLine($"AddOneRef 之後：{x}");       // 先猜

        PriceTag tag = new PriceTag { Price = 500 };
        RaisePrice(tag);
        Console.WriteLine($"RaisePrice 之後：{tag.Price}");   // 先猜

        Replace(tag);
        Console.WriteLine($"Replace 之後：{tag.Price}");      // 先猜

        if (TryDivide(10, 2, out int answer))
        {
            Console.WriteLine($"10 / 2 = {answer}");
        }

        if (!TryDivide(10, 0, out int _))
        {
            Console.WriteLine("不能除以 0");
        }

        // 你已經用過的 out：int.TryParse、dictionary.TryGetValue、_cache.TryGetValue。
        bool ok = int.TryParse("abc", out int parsed);
        Console.WriteLine($"TryParse: {ok}, {parsed}");

        Console.WriteLine(Sum(1, 2, 3));
        Console.WriteLine(Sum());

        Console.WriteLine(Greet("小美"));
        Console.WriteLine(Greet("小美", "早安"));

        // 具名引數：指定要給哪一個參數，順序可以不同。
        Console.WriteLine(Greet(greeting: "晚安", name: "小美"));
    }
}
