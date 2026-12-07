// 主題 2：修飾詞與封裝

public class BankAccount
{
    // private：只有這個類別裡面的程式可以碰。外面不能直接改餘額，只能透過下面的方法。
    private decimal _balance;

    // readonly：只能在宣告時或建構式裡給值，之後不能再改。
    private readonly DateTime _openedAt = DateTime.Now;

    // const：編譯時就固定的常數，永遠不會變。
    public const decimal MinimumDeposit = 1;

    // 只有 get 的屬性：外面可以讀，不能寫。
    public string Owner { get; }

    // 外面可以讀餘額，但是沒有任何方式可以直接設定它。
    public decimal Balance => _balance;

    // public：任何地方都可以用。
    public BankAccount(string owner)
    {
        Owner = owner;
    }

    public void Deposit(decimal amount)
    {
        if (amount < MinimumDeposit)
        {
            throw new ArgumentException($"每次至少存入 {MinimumDeposit} 元");
        }

        _balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount > _balance)
        {
            throw new InvalidOperationException("餘額不足");
        }

        _balance -= amount;
    }

    // protected：這個類別和「繼承它的類別」可以用，外面不行。
    protected decimal CalculateFee(decimal amount)
    {
        return amount * 0.01m;
    }

    // internal：同一個專案裡都可以用，別的專案不行。
    internal string Describe()
    {
        return $"{Owner} 的帳戶，{_openedAt:yyyy-MM-dd} 開戶，餘額 {_balance}";
    }
}

public static class T02_Modifiers
{
    public static void Run()
    {
        BankAccount account = new BankAccount("小美");
        account.Deposit(1000);
        account.Withdraw(300);

        Console.WriteLine(account.Balance);
        Console.WriteLine(account.Describe());

        // 把下面每一行的註解各自拿掉，讀編譯器的錯誤訊息。每一行各是被哪個修飾詞擋下來的？
        // account._balance = 1000000;
        // account.Balance = 1000000;
        // account.Owner = "別人";
        // account.CalculateFee(100);
        // BankAccount.MinimumDeposit = 0;

        // 想一想：如果 _balance 是 public，「餘額不足不能提款」這條規則還守得住嗎？
        // 把資料藏起來、只開放安全的操作方式，叫做「封裝」。
    }
}
