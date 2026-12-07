// 主題 12：async / await 再深入一點

using System.Diagnostics;

public static class T12_Async
{
    // 模擬一個需要等待的工作（查資料庫、呼叫別的服務）。
    private static async Task<int> FetchAsync(string name, int milliseconds)
    {
        Console.WriteLine($"  {name} 開始");
        await Task.Delay(milliseconds);
        Console.WriteLine($"  {name} 完成");
        return milliseconds;
    }

    public static async Task RunAsync()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        Console.WriteLine("一、一個做完再做下一個");
        int a = await FetchAsync("A", 1000);
        int b = await FetchAsync("B", 1000);
        Console.WriteLine($"  總共 {stopwatch.ElapsedMilliseconds} 毫秒");   // 先猜大概多少

        stopwatch.Restart();

        Console.WriteLine("二、兩個一起開始，再一起等");
        // 沒有寫 await，所以拿到的是 Task（「這件事正在進行中」的憑證），不是結果。
        Task<int> taskA = FetchAsync("A", 1000);
        Task<int> taskB = FetchAsync("B", 1000);

        // 等兩個都完成。
        int[] results = await Task.WhenAll(taskA, taskB);
        Console.WriteLine($"  總共 {stopwatch.ElapsedMilliseconds} 毫秒");   // 先猜大概多少

        Console.WriteLine("三、忘記 await");
        Task<int> forgotten = FetchAsync("C", 500);
        // 先猜：下面這行印出的是數字嗎？
        Console.WriteLine($"  沒有 await：{forgotten}");
        Console.WriteLine($"  有 await：{await forgotten}");

        // 注意：
        //   1. 同一個 DbContext 不能同時跑兩個查詢，所以第二種寫法不能直接套在同一個 DbContext 上。
        //   2. 不要用 .Result 或 .Wait() 去「硬等」一個 Task，在某些環境會讓程式卡死。一律用 await。
        //   3. async 方法的回傳型別用 Task 或 Task<T>，不要用 void（事件處理除外）。
        Console.WriteLine($"  （{a + b + results.Sum()}）");
    }
}
