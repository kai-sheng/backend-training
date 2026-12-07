// C# 語言專題的範例。每個主題一個檔案，放在 Topics 資料夾。
// 用法：在這個資料夾的終端機輸入 dotnet run -- 3 ，就會執行第 3 個主題。

string topic = args.Length > 0 ? args[0] : "";

switch (topic)
{
    case "1": T01_StaticAndInstance.Run(); break;
    case "2": T02_Modifiers.Run(); break;
    case "3": T03_Parameters.Run(); break;
    case "4": T04_ExtensionMethods.Run(); break;
    case "5": T05_Delegates.Run(); break;
    case "6": T06_Events.Run(); break;
    case "7": T07_Inheritance.Run(); break;
    case "8": T08_Generics.Run(); break;
    case "9": T09_Exceptions.Run(); break;
    case "10": T10_NullAndTypes.Run(); break;
    case "11": T11_Collections.Run(); break;
    case "12": await T12_Async.RunAsync(); break;
    default:
        Console.WriteLine("請指定主題編號 1 到 12，例如：dotnet run -- 1");
        break;
}
