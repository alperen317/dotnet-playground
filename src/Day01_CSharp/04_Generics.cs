namespace Day01_CSharp;

/// <summary>
/// GÜN 1 - BÖLÜM 4: Generic Tipler ve Kısıtlamalar (Generic Constraints)
/// </summary>
public static class Generics
{
    public static void Run()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("  4. GENERICS (GENELLEYİCİLER) & TIP GÜVENLİĞİ");
        Console.WriteLine("=======================================================");
        Console.WriteLine("Neden Generics? Boxing/Unboxing performans kaybını önler");
        Console.WriteLine("ve tip güvenliğini (Compile-time Type Safety) sağlar.\n");
        Console.ResetColor();

        GenericMetotOrnegi();
        GenericSonucTipiOrnegi();
        GenericRepositoryVeKisitlamalar();
    }

    /// <summary>
    /// 4.1 Generic Metotlar ve Tip Çıkarımı
    /// </summary>
    private static void GenericMetotOrnegi()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 4.1 Generic Metotlar ---");
        Console.ResetColor();

        int x = 10, y = 20;
        Console.WriteLine($"Önce: x={x}, y={y}");
        TakasEt(ref x, ref y);
        Console.WriteLine($"Sonra: x={x}, y={y}");

        string ad1 = "Ahmet", ad2 = "Mehmet";
        Console.WriteLine($"Önce: ad1={ad1}, ad2={ad2}");
        TakasEt(ref ad1, ref ad2);
        Console.WriteLine($"Sonra: ad1={ad1}, ad2={ad2}\n");
    }

    private static void TakasEt<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    /// <summary>
    /// 4.2 Generic Response / Result Wrapper (Sektör Standardı Pattern)
    /// </summary>
    private static void GenericSonucTipiOrnegi()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 4.2 Generic Result<T> Pattern ---");
        Console.ResetColor();

        // Başarılı senaryo: Veri döner
        var basariliSonuc = ServiceResult<string>.Success("Kullanıcı profili yüklendi.");
        Console.WriteLine($"Başarılı mı? {basariliSonuc.IsSuccess}, Veri: {basariliSonuc.Data}");

        // Hatalı senaryo: Hata mesajı döner
        var hataliSonuc = ServiceResult<List<int>>.Failure("Veritabanı bağlantısı koptu.");
        Console.WriteLine($"Başarılı mı? {hataliSonuc.IsSuccess}, Hata: {hataliSonuc.ErrorMessage}\n");
    }

    /// <summary>
    /// 4.3 Generic Constraints (Kısıtlamalar: where T : ...)
    /// </summary>
    private static void GenericRepositoryVeKisitlamalar()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 4.3 Generic Kısıtlamalar (where T : class, IEntity, new()) ---");
        Console.ResetColor();

        var musteriRepo = new InMemoryRepository<Musteri>();
        musteriRepo.Add(new Musteri { Id = 1, AdSoyad = "Alperen Aslan" });
        musteriRepo.Add(new Musteri { Id = 2, AdSoyad = "Zeynep Kaya" });

        var musteri = musteriRepo.GetById(1);
        Console.WriteLine($"Bulunan Müşteri: ID={musteri?.Id}, AdSoyad={musteri?.AdSoyad}");
        Console.WriteLine($"Toplam Kayıt Sayısı: {musteriRepo.Count()}\n");
    }
}

// -------------------------------------------------------------
// GENERIC MODEL VE YAPILAR
// -------------------------------------------------------------

/// <summary>
/// Tüm API ve Servis yanıtlarında standart dönmek için kullanılan Generic Result nesnesi
/// </summary>
public class ServiceResult<T>
{
    public bool IsSuccess { get; init; }
    public T? Data { get; init; }
    public string? ErrorMessage { get; init; }

    public static ServiceResult<T> Success(T data) => new() { IsSuccess = true, Data = data };
    public static ServiceResult<T> Failure(string errorMessage) => new() { IsSuccess = false, ErrorMessage = errorMessage };
}

public interface IEntity
{
    int Id { get; set; }
}

public class Musteri : IEntity
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
}

/// <summary>
/// Generic Constraints (Kısıtlamalar):
/// where T : class        -> T mutlaka bir referans tipi olmalı (int, double verilemez)
/// where T : IEntity      -> T mutlaka IEntity arayüzünü uygulamalı
/// where T : new()        -> T parametresiz constructor'a sahip olmalı (new T() yapılabilir)
/// </summary>
public class InMemoryRepository<T> where T : class, IEntity, new()
{
    private readonly List<T> _items = [];

    public void Add(T entity)
    {
        _items.Add(entity);
        Console.WriteLine($"[Repo] {typeof(T).Name} kaydedildi (Id: {entity.Id})");
    }

    public T? GetById(int id)
    {
        return _items.Find(x => x.Id == id);
    }

    public int Count() => _items.Count;
}
