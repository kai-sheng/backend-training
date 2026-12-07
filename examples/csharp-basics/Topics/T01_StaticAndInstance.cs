// 主題 1：一般方法（實例方法）與靜態方法

public class Counter
{
    // static：屬於「類別」本身，全部的 Counter 共用同一個。
    public static int TotalCreated = 0;

    // 沒有 static：屬於「每一個物件」，每個 Counter 各有自己的一份。
    public int Count = 0;

    public Counter()
    {
        TotalCreated++;
    }

    // 實例方法：要先 new 出一個物件，才能透過那個物件呼叫。它可以使用這個物件自己的資料（Count）。
    public void Increase()
    {
        Count++;
    }

    // 靜態方法：直接用類別名稱呼叫，不需要物件。它碰不到 Count，因為它不知道是「哪一個」物件的 Count。
    public static int Add(int a, int b)
    {
        return a + b;
    }
}

public static class T01_StaticAndInstance
{
    public static void Run()
    {
        Counter a = new Counter();
        Counter b = new Counter();

        a.Increase();
        a.Increase();
        b.Increase();

        // 先猜：下面四行各印出什麼？
        Console.WriteLine($"a.Count = {a.Count}");
        Console.WriteLine($"b.Count = {b.Count}");
        Console.WriteLine($"Counter.TotalCreated = {Counter.TotalCreated}");
        Console.WriteLine($"Counter.Add(2, 3) = {Counter.Add(2, 3)}");

        // 把下面兩行的註解拿掉，讀編譯器的錯誤訊息：
        // Counter.Increase();     // 用類別名稱呼叫實例方法
        // a.Add(1, 2);            // 用物件呼叫靜態方法

        // 你已經用過的靜態方法：Console.WriteLine、int.Parse、Math.Round、string.IsNullOrWhiteSpace。
        // 你已經用過的實例方法：books.Add(...)、name.Trim()、price.ToString()。
    }
}
