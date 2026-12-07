// 主題 6：事件

// 事件發生時要傳給訂閱者的資料。
public class OrderStatusChangedEventArgs : EventArgs
{
    public int OrderId { get; }
    public string From { get; }
    public string To { get; }

    public OrderStatusChangedEventArgs(int orderId, string from, string to)
    {
        OrderId = orderId;
        From = from;
        To = to;
    }
}

public class DemoOrder
{
    public int Id { get; }
    public string Status { get; private set; } = "待付款";

    // 事件：「狀態改變的時候，我會通知所有登記過的人」。
    // 訂單不需要知道誰在聽、聽到之後要做什麼。
    // EventHandler<T> 是內建的委派，長相是 (object? sender, T e)。
    public event EventHandler<OrderStatusChangedEventArgs>? StatusChanged;

    public DemoOrder(int id)
    {
        Id = id;
    }

    public void ChangeStatus(string newStatus)
    {
        string oldStatus = Status;
        Status = newStatus;

        // 觸發事件。?. 的意思是：有人訂閱才呼叫，沒有人訂閱就什麼都不做。
        StatusChanged?.Invoke(this, new OrderStatusChangedEventArgs(Id, oldStatus, newStatus));
    }
}

public static class T06_Events
{
    private static void SendEmail(object? sender, OrderStatusChangedEventArgs e)
    {
        Console.WriteLine($"  [寄信] 訂單 {e.OrderId} 已變更為 {e.To}");
    }

    private static void WriteLog(object? sender, OrderStatusChangedEventArgs e)
    {
        Console.WriteLine($"  [紀錄] 訂單 {e.OrderId}：{e.From} → {e.To}");
    }

    public static void Run()
    {
        DemoOrder order = new DemoOrder(1001);

        // += 訂閱：把方法登記上去。可以登記很多個。
        order.StatusChanged += SendEmail;
        order.StatusChanged += WriteLog;
        order.StatusChanged += (sender, e) => Console.WriteLine($"  [lambda] 我也收到了：{e.To}");

        Console.WriteLine("付款：");
        order.ChangeStatus("已付款");

        // -= 取消訂閱。
        order.StatusChanged -= SendEmail;

        // 先猜：這一次會印出幾行？
        Console.WriteLine("出貨：");
        order.ChangeStatus("已出貨");

        // 事件和委派的差別：事件只能在宣告它的類別裡面觸發。把下面這行的註解拿掉看看：
        // order.StatusChanged?.Invoke(order, new OrderStatusChangedEventArgs(1, "a", "b"));

        // 想一想：如果不用事件，ChangeStatus 裡面就得直接寫「寄信」和「寫紀錄」的程式。
        // 之後要再加「通知倉庫」，就得回來改 DemoOrder。用事件的話，DemoOrder 完全不用動。
    }
}
