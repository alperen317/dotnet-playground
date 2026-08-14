using Day01_CSharp;

Console.OutputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("===================================================================");
    Console.WriteLine("        🚀 .NET & C# PLAYGROUND - GÜN 1: C# DERİNLEMESİNE");
    Console.WriteLine("===================================================================");
    Console.ResetColor();
    Console.WriteLine("Lütfen çalıştırmak istediğiniz konuyu seçin:\n");
    Console.WriteLine("  [1] C# Syntax, Tipler, Nullable & Pattern Matching");
    Console.WriteLine("  [2] Class, Interface, Encapsulation & Polymorphism");
    Console.WriteLine("  [3] Record, Enum, Immutability & [Flags]");
    Console.WriteLine("  [4] Generics & Generic Constraints (where T : ...)");
    Console.WriteLine("  [5] LINQ (Filtering, Projection, GroupBy, Pagination)");
    Console.WriteLine("  [6] Exception Handling (try-catch, throw vs throw ex, Custom Ex)");
    Console.WriteLine("  [7] Asynchronous Programming (Task, async/await, CancellationToken)");
    Console.WriteLine("  [8] Dependency Injection (DI Mantığı & Transient/Scoped/Singleton)");
    Console.WriteLine("  [9] 🎯 Gün 1 Pratik Alıştırmaları (Hands-on Practice)");
    Console.WriteLine("  [A] Hepsini Sırayla Çalıştır (Tüm Gün 1 Müfredatı)");
    Console.WriteLine("  [0] Çıkış");
    Console.Write("\nSeçiminiz: ");

    var secim = Console.ReadLine()?.Trim().ToUpperInvariant();

    if (secim == "0")
    {
        Console.WriteLine("İyi çalışmalar! Kodlamaya devam! 👋");
        break;
    }

    Console.Clear();

    switch (secim)
    {
        case "1":
            SyntaxBasics.Run();
            break;
        case "2":
            ClassesAndInterfaces.Run();
            break;
        case "3":
            RecordsAndEnums.Run();
            break;
        case "4":
            Generics.Run();
            break;
        case "5":
            LinqTutorial.Run();
            break;
        case "6":
            ExceptionHandlingTutorial.Run();
            break;
        case "7":
            await AsyncAwaitTaskTutorial.RunAsync();
            break;
        case "8":
            DependencyInjectionTutorial.Run();
            break;
        case "9":
            await Exercises.RunAsync();
            break;
        case "A":
            SyntaxBasics.Run();
            ClassesAndInterfaces.Run();
            RecordsAndEnums.Run();
            Generics.Run();
            LinqTutorial.Run();
            ExceptionHandlingTutorial.Run();
            await AsyncAwaitTaskTutorial.RunAsync();
            DependencyInjectionTutorial.Run();
            await Exercises.RunAsync();
            break;
        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Geçersiz seçim! Lütfen menüdeki seçeneklerden birini girin.");
            Console.ResetColor();
            break;
    }

    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("\nMenüye dönmek için herhangi bir tuşa basın...");
    Console.ResetColor();
    Console.ReadKey();
    Console.Clear();
}
