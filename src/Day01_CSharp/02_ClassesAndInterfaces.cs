namespace Day01_CSharp;

/// <summary>
/// GÜN 1 - BÖLÜM 2: Sınıflar (Class), Arayüzler (Interface) ve Nesne Yönelimli Programlama (OOP)
/// </summary>
public static class ClassesAndInterfaces
{
    public static void Run()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("  2. CLASS, INTERFACE & OOP TEMELLERİ");
        Console.WriteLine("=======================================================\n");
        Console.ResetColor();

        ClassKavramiVeProperties();
        PrimaryConstructorsModernSyntax();
        PolymorphismVeInheritance();
        InterfaceVeContractMantigi();
    }

    /// <summary>
    /// 2.1 Properties, Get/Set, Init-Only Properties
    /// </summary>
    private static void ClassKavramiVeProperties()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 2.1 Class ve Property Türleri ({ get; set; }, { get; init; }) ---");
        Console.ResetColor();

        var hesap = new BankaHesabi("TR123456", "Alperen Aslan", 1000m);
        hesap.ParaYatir(500m);
        hesap.ParaCek(200m);

        Console.WriteLine($"Hesap No: {hesap.Iban}, Sahip: {hesap.HesapSahibi}, Bakiye: {hesap.Bakiye:C2}");
        // hesap.Iban = "TR999"; // DERLEME HATASI! 'init' olduğu için sadece nesne oluşturulurken set edilebilir.
        Console.WriteLine();
    }

    /// <summary>
    /// 2.2 C# 12+ Primary Constructors (Birincil Yapıcılar)
    /// </summary>
    private static void PrimaryConstructorsModernSyntax()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 2.2 Modern C# 12+ Primary Constructor Kullanımı ---");
        Console.ResetColor();

        // Geleneksel constructor yerine sınıf başlığında parametre tanımlama:
        var urun = new ModernUrun(101, "Mekanik Klavye", 2499.50m);
        Console.WriteLine(urun.BilgiVer());
        Console.WriteLine();
    }

    /// <summary>
    /// 2.3 Kalıtım (Inheritance) ve Çok Biçimlilik (Polymorphism)
    /// </summary>
    private static void PolymorphismVeInheritance()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 2.3 Kalıtım, Abstract Class ve Virtual/Override ---");
        Console.ResetColor();

        // Polimorfizm: Üst sınıf veya abstract referans üzerinden alt sınıf metodunu çağırma
        List<OdemeYontemi> odemeler =
        [
            new KrediKartiOdeme("1234-5678-9012-3456"),
            new KriptoOdeme("0x71C...9B1")
        ];

        foreach (var odeme in odemeler)
        {
            odeme.Ode(750m);
        }
        Console.WriteLine();
    }

    /// <summary>
    /// 2.4 Interface (Arayüz) Mantığı ve Bağımlılıkları Soyutlama
    /// </summary>
    private static void InterfaceVeContractMantigi()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 2.4 Interface: Sözleşme Tabanlı Programlama (Loose Coupling) ---");
        Console.ResetColor();

        // Interface bir sözleşmedir (Contract). Hangi metotların olacağını söyler, nasıl yapılacağını (implementasyon) sınıfa bırakır.
        INotificationService bildirim = new EmailNotificationService();
        bildirim.Send("alperen@example.com", "Hoş Geldiniz!", "C# Eğitimi başarıyla başladı.");

        // Default interface method örneği:
        bildirim.Log("E-posta başarıyla iletildi.");
        Console.WriteLine();
    }
}

// -------------------------------------------------------------
// ÖRNEK SINIF VE INTERFACE TANIMLARI
// -------------------------------------------------------------

public class BankaHesabi
{
    // 'init' -> Nesne ilk initialize edilirken atanabilir, sonradan değiştirilemez (Immutable property).
    public string Iban { get; init; }
    
    // Standart get/set
    public string HesapSahibi { get; set; }

    // private set -> Sadece bu sınıfın içindeki metotlar bakiyeyi değiştirebilir (Encapsulation / Kapsülleme).
    public decimal Bakiye { get; private set; }

    public BankaHesabi(string iban, string hesapSahibi, decimal baslangicBakiyesi)
    {
        Iban = iban;
        HesapSahibi = hesapSahibi;
        Bakiye = baslangicBakiyesi;
    }

    public void ParaYatir(decimal tutar)
    {
        if (tutar <= 0) throw new ArgumentException("Tutar 0'dan büyük olmalıdır.");
        Bakiye += tutar;
        Console.WriteLine($"[Banka] {tutar:C2} yatırıldı. Güncel Bakiye: {Bakiye:C2}");
    }

    public void ParaCek(decimal tutar)
    {
        if (tutar > Bakiye) throw new InvalidOperationException("Yetersiz bakiye!");
        Bakiye -= tutar;
        Console.WriteLine($"[Banka] {tutar:C2} çekildi. Kalan Bakiye: {Bakiye:C2}");
    }
}

/// <summary>
/// C# 12 Primary Constructor: Parametreler doğrudan sınıf isminden sonra verilir.
/// Boilerplate (gereksiz kurucu metot kodlarını) yok eder!
/// </summary>
public class ModernUrun(int id, string ad, decimal fiyat)
{
    public int Id { get; } = id;
    public string Ad { get; set; } = ad;
    public decimal Fiyat { get; set; } = fiyat;

    public string BilgiVer() => $"Ürün #{Id}: {Ad} - {Fiyat:C2}";
}

/// <summary>
/// Abstract Base Class: Tek başına new'lenemez, miras alınmalıdır.
/// </summary>
public abstract class OdemeYontemi
{
    public abstract void Ode(decimal tutar);
}

public class KrediKartiOdeme(string kartNo) : OdemeYontemi
{
    public override void Ode(decimal tutar)
    {
        Console.WriteLine($"[Kredi Kartı: **** {kartNo[^4..]}] {tutar:C2} tahsil edildi.");
    }
}

public class KriptoOdeme(string cuzdanAdresi) : OdemeYontemi
{
    public override void Ode(decimal tutar)
    {
        Console.WriteLine($"[Kripto Cüzdan: {cuzdanAdresi}] {tutar:C2} değerinde transfer onaylandı.");
    }
}

/// <summary>
/// Interface örneği ve C# 8+ Default Interface Method
/// </summary>
public interface INotificationService
{
    void Send(string recipient, string title, string body);

    // Default Interface Method (Varsayılan gövdeli metot - isteğe bağlı override edilebilir)
    void Log(string message)
    {
        Console.WriteLine($"[Varsayılan Bildirim Logu]: {message}");
    }
}

public class EmailNotificationService : INotificationService
{
    public void Send(string recipient, string title, string body)
    {
        Console.WriteLine($"[Email Gönderildi] Kime: {recipient} | Konu: {title} | Mesaj: {body}");
    }
}
