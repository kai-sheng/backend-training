// 主題 9：例外處理與 using

public class OutOfStockException : Exception
{
    public OutOfStockException(string message) : base(message)
    {
    }
}

// 實作 IDisposable 的類別，代表它用完之後需要「收尾」（關閉檔案、歸還連線）。
public class DemoResource : IDisposable
{
    public DemoResource()
    {
        Console.WriteLine("  資源：開啟");
    }

    public void Use()
    {
        Console.WriteLine("  資源：使用中");
    }

    public void Dispose()
    {
        Console.WriteLine("  資源：關閉");
    }
}

public static class T09_Exceptions
{
    private static void Buy(int stock, int quantity)
    {
        if (quantity > stock)
        {
            // throw：丟出例外。這個方法到這裡就結束了，後面的程式不會執行。
            throw new OutOfStockException($"庫存只有 {stock}，不能買 {quantity}");
        }

        Console.WriteLine("  購買成功");
    }

    private static void BuyAndLog(int stock, int quantity)
    {
        try
        {
            Buy(stock, quantity);
        }
        catch (OutOfStockException)
        {
            Console.WriteLine("  （記下一筆紀錄，然後把例外原封不動往外丟）");

            // 只寫 throw：把同一個例外繼續往外丟，保留它原本是在哪一行發生的。
            throw;
        }
    }

    public static void Run()
    {
        Console.WriteLine("一、try / catch / finally");
        try
        {
            int number = int.Parse("abc");
            Console.WriteLine("這一行不會執行");
        }
        catch (FormatException ex)
        {
            // 只接住自己知道怎麼處理的那一種例外。
            Console.WriteLine($"  格式錯誤：{ex.Message}");
        }
        finally
        {
            // 不管有沒有例外，finally 都會執行。
            Console.WriteLine("  finally 一定會執行");
        }

        Console.WriteLine("二、自訂例外，一層一層往外傳");
        try
        {
            BuyAndLog(stock: 1, quantity: 3);
        }
        catch (OutOfStockException ex)
        {
            Console.WriteLine($"  最外層接到：{ex.Message}");
        }

        Console.WriteLine("三、catch 的順序：先猜會進哪一個");
        try
        {
            Buy(stock: 0, quantity: 1);
        }
        catch (OutOfStockException)
        {
            Console.WriteLine("  進了 OutOfStockException");
        }
        catch (Exception)
        {
            Console.WriteLine("  進了 Exception");
        }

        Console.WriteLine("四、using：離開大括號時自動呼叫 Dispose，就算中間發生例外也一樣");
        try
        {
            using (DemoResource resource = new DemoResource())
            {
                resource.Use();
                throw new InvalidOperationException("使用到一半出錯了");
            }
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("  例外被接住了。注意資源有沒有關閉？");
        }

        // 不要這樣寫：catch (Exception) { }  ← 把所有錯誤吞掉，出事了也沒人知道。
    }
}
