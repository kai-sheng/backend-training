// 主題 7：繼承、virtual、override、abstract、sealed

// abstract 類別：不能直接 new，只能被繼承。它可以同時放「大家都一樣的程式」和「一定要各自實作的方法」。
public abstract class Shape
{
    public string Name { get; }

    protected Shape(string name)
    {
        Name = name;
    }

    // abstract 方法：沒有內容，繼承的類別一定要實作。
    public abstract double Area();

    // virtual 方法：有預設的內容，繼承的類別「可以」改寫，也可以不改。
    public virtual string Describe()
    {
        return $"{Name}，面積 {Area():F2}";
    }
}

public class Circle : Shape
{
    public double Radius { get; }

    // : base("圓形") 的意思是呼叫父類別的建構式。
    public Circle(double radius) : base("圓形")
    {
        Radius = radius;
    }

    // override：改寫父類別的方法。
    public override double Area()
    {
        return Math.PI * Radius * Radius;
    }
}

// sealed：不准再被繼承。
public sealed class Square : Shape
{
    public double Side { get; }

    public Square(double side) : base("正方形")
    {
        Side = side;
    }

    public override double Area()
    {
        return Side * Side;
    }

    public override string Describe()
    {
        // base.Describe() 是呼叫父類別原本的版本。
        return base.Describe() + $"，邊長 {Side}";
    }
}

public static class T07_Inheritance
{
    public static void Run()
    {
        // 變數的型別是 Shape，但實際的物件是 Circle 和 Square。
        List<Shape> shapes = new List<Shape> { new Circle(1), new Square(2) };

        // 同一行程式，對不同的物件會執行不同的版本。這叫做「多型」。
        foreach (Shape shape in shapes)
        {
            Console.WriteLine(shape.Describe());
        }

        // 把下面兩行的註解各自拿掉，讀錯誤訊息：
        // Shape s = new Shape("不知道什麼形狀");
        // public class BigSquare : Square { }    // 這行要搬到類別外面才能試

        // 介面和抽象類別的差別：
        //   介面只說「要有哪些方法」，通常不放共用的程式，一個類別可以實作很多個。
        //   抽象類別可以放共用的程式和資料（像這裡的 Name 和 Describe），但一個類別只能繼承一個。
    }
}
