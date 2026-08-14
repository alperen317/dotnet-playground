namespace Day01_CSharp;

using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// GÜN 1 - BÖLÜM 8: Dependency Injection (DI) & Inversion of Control (IoC) Mantığı
/// </summary>
public static class DependencyInjectionTutorial
{
    public static void Run()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("  8. DEPENDENCY INJECTION (DI) VE YAŞAM DÖNGÜLERİ");
        Console.WriteLine("=======================================================");
        Console.WriteLine("DI (Bağımlılık Enjeksiyonu), sınıfların ihtiyaç duyduğu bağımlılıkları");
        Console.WriteLine("kendilerinin 'new'lemek yerine dışarıdan almasını (IoC) sağlar.\n");
        Console.ResetColor();

        SikiBagimlilikVsGevsekBagimlilik();
        ServiceLifetimeDemonstration();
    }

    /// <summary>
    /// 8.1 Sıkı Bağımlılık (Tight Coupling) vs Gevşek Bağımlılık (Loose Coupling)
    /// </summary>
    private static void SikiBagimlilikVsGevsekBagimlilik()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 8.1 Neden Dependency Injection? ---");
        Console.ResetColor();

        // KÖTÜ YAKLAŞIM (Tight Coupling):
        // class OrderService { private SqlOrderRepo repo = new SqlOrderRepo(); }
        // Problem: Test yazamazsınız, repo'yu MongoDB ile değiştirmek için tüm OrderService'i değiştirmeniz gerekir.

        // İYİ YAKLAŞIM (Loose Coupling with DI):
        // OrderService sadece IOrderRepository arayüzünü bilir. Hangi veritabanının çalıştığını DI Container çözer.
        IOrderRepository repo = new InMemoryOrderRepository();
        var orderService = new OrderService(repo);
        orderService.CreateOrder("ORD-2026-001", 1500m);
        Console.WriteLine();
    }

    /// <summary>
    /// 8.2 .NET Service Lifetimes: Transient vs Scoped vs Singleton
    /// </summary>
    private static void ServiceLifetimeDemonstration()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 8.2 .NET Servis Yaşam Döngüleri (Lifetimes) ---");
        Console.ResetColor();

        Console.WriteLine("1. Transient : Her istendiğinde YENİ bir nesne üretilir.");
        Console.WriteLine("2. Scoped    : Aynı Scope (Örn: Bir HTTP isteği) boyunca AYNI nesne, farklı Scope'ta YENİ nesne üretilir.");
        Console.WriteLine("3. Singleton : Uygulama ayağa kalktığında 1 KERE üretilir ve uygulama kapanana kadar AYNI nesne kullanılır.\n");

        // 1. DI Container (IoC Konfigürasyonu) Kurulumu
        var services = new ServiceCollection();

        services.AddTransient<ITransientService, SampleService>();
        services.AddScoped<IScopedService, SampleService>();
        services.AddSingleton<ISingletonService, SampleService>();

        var serviceProvider = services.BuildServiceProvider();

        // 2. Birinci Scope (Örn: HTTP Request 1)
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(">> --- SCOPE 1 (Örn: Web Request 1 Başladı) --- <<");
        Console.ResetColor();

        using (var scope1 = serviceProvider.CreateScope())
        {
            var transient1 = scope1.ServiceProvider.GetRequiredService<ITransientService>();
            var transient2 = scope1.ServiceProvider.GetRequiredService<ITransientService>();

            var scoped1 = scope1.ServiceProvider.GetRequiredService<IScopedService>();
            var scoped2 = scope1.ServiceProvider.GetRequiredService<IScopedService>();

            var singleton1 = scope1.ServiceProvider.GetRequiredService<ISingletonService>();

            Console.WriteLine($"Scope 1 - Transient 1 ID: {transient1.Id}");
            Console.WriteLine($"Scope 1 - Transient 2 ID: {transient2.Id} (FARKLI - Her talepte yeni nesne!)");
            Console.WriteLine($"Scope 1 - Scoped 1 ID   : {scoped1.Id}");
            Console.WriteLine($"Scope 1 - Scoped 2 ID   : {scoped2.Id} (AYNI - Aynı scope içindeler)");
            Console.WriteLine($"Scope 1 - Singleton ID  : {singleton1.Id}");
        }

        Console.WriteLine();

        // 3. İkinci Scope (Örn: HTTP Request 2)
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(">> --- SCOPE 2 (Örn: Web Request 2 Başladı) --- <<");
        Console.ResetColor();

        using (var scope2 = serviceProvider.CreateScope())
        {
            var transient = scope2.ServiceProvider.GetRequiredService<ITransientService>();
            var scoped = scope2.ServiceProvider.GetRequiredService<IScopedService>();
            var singleton2 = scope2.ServiceProvider.GetRequiredService<ISingletonService>();

            Console.WriteLine($"Scope 2 - Transient ID  : {transient.Id} (YENİ)");
            Console.WriteLine($"Scope 2 - Scoped ID     : {scoped.Id} (YENİ SCOPE -> YENİ NESNE)");
            Console.WriteLine($"Scope 2 - Singleton ID  : {singleton2.Id} (SCOPE DEĞİŞSE BİLE AYNI NESNE!)");
        }
        Console.WriteLine();
    }
}

// -------------------------------------------------------------
// SERVİS VE REPOSITORY MODELLERİ
// -------------------------------------------------------------

public interface IOrderRepository
{
    void Save(string orderId, decimal total);
}

public class InMemoryOrderRepository : IOrderRepository
{
    public void Save(string orderId, decimal total)
    {
        Console.WriteLine($"[InMemoryRepo] Sipariş kaydedildi -> No: {orderId}, Tutar: {total:C2}");
    }
}

public class OrderService(IOrderRepository repository)
{
    private readonly IOrderRepository _repository = repository;

    public void CreateOrder(string orderId, decimal total)
    {
        Console.WriteLine($"[OrderService] Sipariş işleniyor...");
        _repository.Save(orderId, total);
    }
}

// Lifetime Arayüzleri
public interface ITransientService { Guid Id { get; } }
public interface IScopedService { Guid Id { get; } }
public interface ISingletonService { Guid Id { get; } }

public class SampleService : ITransientService, IScopedService, ISingletonService
{
    public Guid Id { get; } = Guid.NewGuid();
}
