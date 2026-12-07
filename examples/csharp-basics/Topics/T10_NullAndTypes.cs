// 主題 10：null 的處理，以及 class、record、struct 的差別

public class PointClass
{
    public int X { get; set; }
    public int Y { get; set; }
}

// record：主要用來裝資料。兩個 record 只要內容一樣就算相等。
public record PointRecord(int X, int Y);

// struct：實值型別。指定給另一個變數時，整個複製一份。
public struct PointStruct
{
    public int X;
    public int Y;
}

public static class T10_NullAndTypes
{
    private static string? FindName(int id)
    {
        return id == 1 ? "小美" : null;
    }

    public static void Run()
    {
        Console.WriteLine("一、null");

        // string? 的問號：這個變數可能是 null。
        string? name = FindName(2);

        // ?.  如果 name 是 null，整個結果就是 null，不會當掉。
        // ??  左邊是 null 的話，用右邊的值。
        int length = name?.Length ?? 0;
        Console.WriteLine($"  長度：{length}");

        string display = name ?? "（沒有名字）";
        Console.WriteLine($"  顯示：{display}");

        // ??=  如果是 null 才指定。
        name ??= "預設名稱";
        Console.WriteLine($"  現在是：{name}");

        // !  告訴編譯器「我保證這裡不是 null」。它只是讓警告消失，如果真的是 null，執行時一樣會當掉。
        // string risky = FindName(2)!;
        // Console.WriteLine(risky.Length);

        Console.WriteLine("二、相等");

        PointClass c1 = new PointClass { X = 1, Y = 2 };
        PointClass c2 = new PointClass { X = 1, Y = 2 };
        PointRecord r1 = new PointRecord(1, 2);
        PointRecord r2 = new PointRecord(1, 2);
        PointStruct s1 = new PointStruct { X = 1, Y = 2 };
        PointStruct s2 = new PointStruct { X = 1, Y = 2 };

        // 先猜：三行各是 True 還是 False？
        Console.WriteLine($"  class：{c1 == c2}");
        Console.WriteLine($"  record：{r1 == r2}");
        Console.WriteLine($"  struct：{s1.Equals(s2)}");

        Console.WriteLine("三、指定給另一個變數");

        PointClass c3 = c1;
        c3.X = 99;
        Console.WriteLine($"  class：c1.X = {c1.X}");      // 先猜

        PointStruct s3 = s1;
        s3.X = 99;
        Console.WriteLine($"  struct：s1.X = {s1.X}");     // 先猜

        // record 預設不能改。要「改」就用 with 產生一份新的。
        PointRecord r3 = r1 with { X = 99 };
        Console.WriteLine($"  record：r1 = {r1}，r3 = {r3}");
    }
}
