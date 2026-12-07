// 主題 11：集合

public static class T11_Collections
{
    public static void Run()
    {
        Console.WriteLine("一、陣列：大小固定");
        int[] scores = new int[3];
        scores[0] = 90;
        scores[1] = 75;
        scores[2] = 60;
        Console.WriteLine($"  有 {scores.Length} 個，第一個是 {scores[0]}");
        // scores[3] = 100;   // 把註解拿掉：超出範圍會發生什麼事？

        Console.WriteLine("二、List：大小可以變，照順序放，可以重複");
        List<string> cart = new List<string> { "滑鼠", "鍵盤" };
        cart.Add("滑鼠");
        cart.Remove("鍵盤");
        Console.WriteLine($"  {string.Join(", ", cart)}（共 {cart.Count} 個）");
        Console.WriteLine($"  有沒有滑鼠：{cart.Contains("滑鼠")}");

        Console.WriteLine("三、Dictionary：用「鍵」找「值」，鍵不能重複");
        Dictionary<string, int> stock = new Dictionary<string, int>
        {
            ["滑鼠"] = 5,
            ["鍵盤"] = 0,
        };
        stock["螢幕"] = 2;
        stock["滑鼠"] = stock["滑鼠"] - 1;
        Console.WriteLine($"  滑鼠剩 {stock["滑鼠"]}");

        // 鍵不存在的時候直接取值會當掉，所以用 TryGetValue。
        if (stock.TryGetValue("耳機", out int quantity))
        {
            Console.WriteLine($"  耳機剩 {quantity}");
        }
        else
        {
            Console.WriteLine("  沒有耳機這個商品");
        }

        foreach (KeyValuePair<string, int> pair in stock)
        {
            Console.WriteLine($"  {pair.Key}：{pair.Value}");
        }

        Console.WriteLine("四、HashSet：不會重複，沒有順序，找東西很快");
        HashSet<string> tags = new HashSet<string> { "熱銷", "新品" };
        bool added = tags.Add("熱銷");
        Console.WriteLine($"  再加一次熱銷，成功嗎：{added}，現在有 {tags.Count} 個");

        // 要找「某個東西在不在裡面」：
        //   List 要從頭一個一個比，有一百萬筆就可能要比一百萬次。
        //   HashSet 和 Dictionary 幾乎是一次就找到。

        Console.WriteLine("五、IEnumerable：所有「可以用 foreach 跑的東西」的共同介面");
        PrintAll(scores);
        PrintAll(cart);
        PrintAll(tags);
    }

    // 參數寫 IEnumerable<T>，陣列、List、HashSet 都可以傳進來。
    private static void PrintAll<T>(IEnumerable<T> items)
    {
        Console.WriteLine($"  {string.Join(" | ", items)}");
    }
}
