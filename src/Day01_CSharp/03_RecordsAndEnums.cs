namespace Day01_CSharp;

/// <summary>
/// GÜN 1 - BÖLÜM 3: Records ve Enums (Modern C# Veri Modelleri & Numaralandırmalar)
/// </summary>
public static class RecordsAndEnums
{
    public static void Run()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("  3. RECORD & ENUM DERİNLEMESİNE İNCELEME");
        Console.WriteLine("=======================================================\n");
        Console.ResetColor();

        RecordVeValueEquality();
        WithExpressionVeImmutability();
        EnumKullanimiVeParsing();
        FlagsEnumBitwiseIslemleri();
    }

    /// <summary>
    /// 3.1 Record Nedir? Class ile Farkı: Değer Eşitliği (Value Equality)
    /// </summary>
    private static void RecordVeValueEquality()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 3.1 Record vs Class: Referans Eşitliği vs Değer Eşitliği ---");
        Console.ResetColor();

        // 1. İki farklı Class nesnesi (İçerikleri aynı olsa da referansları farklıdır)
        var classUser1 = new NormalUserClass(1, "Alperen");
        var classUser2 = new NormalUserClass(1, "Alperen");
        Console.WriteLine($"Class Eşitliği (classUser1 == classUser2): {classUser1 == classUser2} (Çünkü farklı bellek adresleri!)");

        // 2. İki farklı Record nesnesi (İçerikleri aynıysa eşittir!)
        var recordUser1 = new UserRecord(1, "Alperen", "alp@example.com");
        var recordUser2 = new UserRecord(1, "Alperen", "alp@example.com");
        Console.WriteLine($"Record Eşitliği (recordUser1 == recordUser2): {recordUser1 == recordUser2} (Değer tabanlı eşitlik!)");

        // 3. Otomatik ToString() formatlama
        Console.WriteLine($"Record ToString() Çıktısı: {recordUser1}");
        Console.WriteLine();
    }

    /// <summary>
    /// 3.2 Immutability (Değişmezlik) ve 'with' İfadesi (Non-destructive Mutation)
    /// </summary>
    private static void WithExpressionVeImmutability()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 3.2 'with' Expression ile Güvenli Klonlama ---");
        Console.ResetColor();

        var originalProduct = new ProductRecord(101, "Laptop", 35000m, "Elektronik");
        
        // originalProduct'ı bozmadan, sadece fiyatı güncellenmiş yeni bir kopyasını oluşturuyoruz:
        var discountedProduct = originalProduct with { Price = 29999m };

        Console.WriteLine($"Orijinal Ürün: {originalProduct.Name} - Fiyat: {originalProduct.Price:C2}");
        Console.WriteLine($"İndirimli Kopya: {discountedProduct.Name} - Fiyat: {discountedProduct.Price:C2}");
        Console.WriteLine($"Orijinal değişti mi? {originalProduct.Price == 35000m} (Hayır, Record'lar varsayılan olarak immutable'dır!)");
        Console.WriteLine();
    }

    /// <summary>
    /// 3.3 Enum Tanımları, Dönüşümler ve Pattern Matching
    /// </summary>
    private static void EnumKullanimiVeParsing()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 3.3 Enum Kullanımı, Sayısal Değerler ve Parsing ---");
        Console.ResetColor();

        SiparisDurumu durum = SiparisDurumu.Kargoda;
        Console.WriteLine($"Durum: {durum} | Sayısal Karşılığı (int): {(int)durum}");

        // String'den Enum'a Güvenli Dönüşüm (Enum.TryParse)
        string gelenMetin = "TeslimEdildi";
        if (Enum.TryParse<SiparisDurumu>(gelenMetin, out var parsedDurum))
        {
            Console.WriteLine($"Başarıyla parse edildi: {parsedDurum}");
        }

        // Enum ile Switch Pattern Matching
        string durumMesaji = durum switch
        {
            SiparisDurumu.Hazirlaniyor => "Siparişiniz depoda paketleniyor.",
            SiparisDurumu.Kargoda => "Kargo kuryeye teslim edildi.",
            SiparisDurumu.TeslimEdildi => "Sipariş teslim edildi, afiyet olsun/güle güle kullanın!",
            SiparisDurumu.IptalEdildi => "Sipariş iptal edildi, para iadesi başlatıldı.",
            _ => "Bilinmeyen durum."
        };
        Console.WriteLine($"Durum Açıklaması: {durumMesaji}\n");
    }

    /// <summary>
    /// 3.4 [Flags] Enum ve Bitwise (Bit Düzeyinde) Yetkilendirme
    /// </summary>
    private static void FlagsEnumBitwiseIslemleri()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 3.4 [Flags] Enum ile Çoklu Yetki / Bayrak Yönetimi ---");
        Console.ResetColor();

        // Birden çok yetkiyi '|' (OR) operatörü ile birleştiriyoruz:
        KullaniciYetkisi yetkiler = KullaniciYetkisi.Okuma | KullaniciYetkisi.Yazma;
        Console.WriteLine($"Mevcut Yetkiler: {yetkiler} (Değer: {(int)yetkiler})");

        // HasFlag ile yetki kontrolü:
        bool yazabilirMi = yetkiler.HasFlag(KullaniciYetkisi.Yazma);
        bool silebilirMi = yetkiler.HasFlag(KullaniciYetkisi.Silme);
        Console.WriteLine($"Yazma yetkisi var mı? {yazabilirMi}");
        Console.WriteLine($"Silme yetkisi var mı? {silebilirMi}");

        // Yetki ekleme (+ Silme yetkisi ekleyelim)
        yetkiler |= KullaniciYetkisi.Silme;
        Console.WriteLine($"Silme yetkisi eklendi: {yetkiler}");

        // Yetki çıkarma (- Yazma yetkisini çıkaralım)
        yetkiler &= ~KullaniciYetkisi.Yazma;
        Console.WriteLine($"Yazma yetkisi çıkarıldı: {yetkiler}\n");
    }
}

// -------------------------------------------------------------
// MODEL VE ENUM TANIMLARI
// -------------------------------------------------------------

public class NormalUserClass(int id, string name)
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;
}

/// <summary>
/// Positional Record: Constructor, Get/Init Property'ler, Value Equality, GetHashCode, ToString otomatik üretilir!
/// </summary>
public record UserRecord(int Id, string Name, string Email);

public record ProductRecord(int Id, string Name, decimal Price, string Category);

public enum SiparisDurumu
{
    Hazirlaniyor = 10,
    Kargoda = 20,
    TeslimEdildi = 30,
    IptalEdildi = 40
}

/// <summary>
/// [Flags] enum bitwise (1, 2, 4, 8, 16, ...) değerler almalıdır (2'nin kuvvetleri).
/// </summary>
[Flags]
public enum KullaniciYetkisi
{
    None = 0,
    Okuma = 1 << 0,     // 1 (0001)
    Yazma = 1 << 1,     // 2 (0010)
    Silme = 1 << 2,     // 4 (0100)
    Yonetici = 1 << 3   // 8 (1000)
}
