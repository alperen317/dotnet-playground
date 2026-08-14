namespace Day01_CSharp;

/// <summary>
/// GÜN 1 - BÖLÜM 1: C# Syntax ve Temel Yapılar
/// </summary>
public static class SyntaxBasics
{
    public static void Run()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("  1. C# SYNTAX TEMELLERİ & MODERN ÖZELLİKLER");
        Console.WriteLine("=======================================================\n");
        Console.ResetColor();

        DeğişkenlerVeTipler();
        RefLocalsVeRefKavrami();
        NullableTiplerVeNullGuvenligi();
        StringInterpolationVeVerbatim();
        ModernPatternMatchingVeSwitch();
    }

    /// <summary>
    /// 1.1 Değişkenler, Değer Tipleri (Value Types) ve Referans Tipleri (Reference Types)
    /// </summary>
    private static void DeğişkenlerVeTipler()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 1.1 Değişkenler ve Tip Güvenliği (Type Safety) ---");
        Console.ResetColor();

        // 1. Açık Tip Tanımı (Explicit Typing)
        int sayi = 42;
        double ondalik = 3.14159;
        decimal para = 199.99m; // Finansal ve hassas hesaplamalarda 'm' son ekiyle decimal kullanılır!
        bool aktifMi = true;
        char karakter = 'A';
        string metin = "Merhaba .NET!";

        Console.WriteLine($"Açık Tipler: int={sayi}, double={ondalik}, decimal={para:C2}, bool={aktifMi}, char='{karakter}', string=\"{metin}\"");

        // 2. Tip Çıkarımı (Type Inference - 'var')
        // 'var' tipi dinamik yapmaz; derleyici tipi atanan değerden anlar (Statically Typed).
        var dinamikGorunenAmaStatik = 100; // int olarak belirlendi
        Console.WriteLine($"'var' ile tanımlanan değişken tipi: {dinamikGorunenAmaStatik.GetType().Name}, Değer: {dinamikGorunenAmaStatik}");
        // dinamikGorunenAmaStatik = "metin"; // DERLEME HATASI VERİR!

        // 3. Değer Tipleri (Stack) vs Referans Tipleri (Heap)
        // Value types: int, double, bool, struct -> belleğin Stack alanında değerin kendisi tutulur.
        // Reference types: string, class, array, object -> Heap alanında nesne, Stack'te adresi (pointer) tutulur.
        int a = 10;
        int b = a; // Değer kopyalanır
        b = 20;
        Console.WriteLine($"Value Type: a={a}, b={b} (a değişmedi, çünkü kopyalandı)");

        int[] dizi1 = [1, 2, 3]; // C# 12+ Collection Expression syntax
        int[] dizi2 = dizi1; // Referans kopyalandı, aynı adresi gösteriyorlar!
        dizi2[0] = 999;
        Console.WriteLine($"Reference Type: dizi1[0]={dizi1[0]}, dizi2[0]={dizi2[0]} (İkisi de 999 oldu!)\n");
    }

    /// <summary>
    /// 1.2 'ref' Kavramı: Value Type'ları Referans/Pointer Gibi Kullanma (Ref Locals & Ref Params)
    /// </summary>
    private static void RefLocalsVeRefKavrami()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 1.2 'ref' Değişkenler (Ref Locals) ile Değer Değiştirme ---");
        Console.ResetColor();

        // 1. Ref Local: 'b', 'a' değişkeninin bellekteki adresine bağlanır!
        int a = 10;
        ref int b = ref a; // b artık a'nın bellekteki adresini (referansını) tutar.

        b = 20; // b üzerinden değer değiştirildiğinde 'a' da değişir!
        Console.WriteLine($"Ref Local Sonucu: a={a}, b={b} (İkisi de 20 oldu!)");

        // 2. Metotlara 'ref' Parametresi Gönderme
        int sayi = 50;
        DegeriRefIleGuncelle(ref sayi);
        Console.WriteLine($"Metot Sonrası: sayi={sayi} (100 oldu!)\n");
    }

    private static void DegeriRefIleGuncelle(ref int x)
    {
        x = 100; // x'e atanan değer çağıran yerdeki orijinal değişkene yansır.
    }

    /// <summary>
    /// 1.2 Nullable Tipler ve Modern Null Güvenliği (Null Safety Operators)
    /// </summary>
    private static void NullableTiplerVeNullGuvenligi()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 1.2 Nullable Tipler ve Null Operatörleri (?, ??, ??=, ?.) ---");
        Console.ResetColor();

        // C#'ta varsayılan olarak değer tipleri null olamaz. Nullable yapmak için '?' konur:
        int? nullableSayi = null;
        Console.WriteLine($"nullableSayi null mı? {nullableSayi == null}, Değeri: {nullableSayi.GetValueOrDefault(-1)}");

        // Nullable Reference Types: C# 8+ ile string? gibi tiplerle olası NullReferenceException'ların önüne geçilir.
        string? kullaniciAdi = null;

        // 1. Null-Conditional Operator (?.) -> Değer null ise hata vermez, null döner.
        int? uzunluk = kullaniciAdi?.Length;
        Console.WriteLine($"kullaniciAdi?.Length: {(uzunluk.HasValue ? uzunluk.Value.ToString() : "null")}");

        // 2. Null-Coalescing Operator (??) -> Sol taraf null ise sağdaki varsayılan değeri ver.
        string gorunenAd = kullaniciAdi ?? "Misafir Kullanıcı";
        Console.WriteLine($"kullaniciAdi ?? 'Misafir': {gorunenAd}");

        // 3. Null-Coalescing Assignment (??=) -> Değişken null ise ata, değilse dokunma.
        string? ayar = null;
        ayar ??= "Varsayılan Tema";
        Console.WriteLine($"ayar ??= : {ayar}");
        ayar ??= "İkinci Tema"; // ayar zaten dolu olduğu için değişmez
        Console.WriteLine($"ayar tekrar atanınca: {ayar}\n");
    }

    /// <summary>
    /// 1.3 String Interpolation, Raw String Literals ve Formatlama
    /// </summary>
    private static void StringInterpolationVeVerbatim()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 1.3 String İşlemleri, Interpolation ve Raw Strings ---");
        Console.ResetColor();

        string ad = "Alperen";
        decimal bakiye = 1250.75m;
        DateTime tarih = DateTime.Now;

        // 1. String Interpolation ($) ve Format Belirteçleri
        string mesaj = $"Merhaba {ad}, Güncel Bakiye: {bakiye:C2}, Tarih: {tarih:dd.MM.yyyy HH:mm}";
        Console.WriteLine(mesaj);

        // 2. Verbatim String (@) -> Kaçış karakterlerini (\n, \t) yok sayar, dosya yollarında mükemmeldir.
        string dosyaYolu = @"C:\Users\Documents\Projects\test.txt";
        Console.WriteLine($"Verbatim Yol: {dosyaYolu}");

        // 3. Raw String Literals (C# 11+ üç tırnak \"\"\") -> Kaçış karakteri gerekmeden JSON/SQL yazımı.
        string json = """
        {
            "user": "Alperen",
            "role": "Admin",
            "active": true
        }
        """;
        Console.WriteLine($"Raw String JSON:\n{json}\n");
    }

    /// <summary>
    /// 1.4 Modern Pattern Matching ve Switch Expressions (C# 8 - 12+)
    /// </summary>
    private static void ModernPatternMatchingVeSwitch()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 1.4 Modern Switch Expression & Pattern Matching ---");
        Console.ResetColor();

        // 1. Geleneksel switch yerine Switch Expression
        int gunNo = 3;
        string gunAdi = gunNo switch
        {
            1 => "Pazartesi",
            2 => "Salı",
            3 => "Çarşamba",
            4 => "Perşembe",
            5 => "Cuma",
            6 or 7 => "Hafta Sonu",
            _ => "Geçersiz Gün" // '_' varsayılan (default) durumdur.
        };
        Console.WriteLine($"Gün {gunNo}: {gunAdi}");

        // 2. Relational & Logical Patterns (Sayı aralıkları kontrolü)
        int sicaklik = 24;
        string havaDurumu = sicaklik switch
        {
            < 0 => "Dondurucu Soğuk",
            >= 0 and < 15 => "Serin",
            >= 15 and <= 25 => "İdeal / Ilık",
            > 25 and < 35 => "Sıcak",
            _ => "Aşırı Sıcak"
        };
        Console.WriteLine($"Sıcaklık {sicaklik}°C -> {havaDurumu}");

        // 3. Type Pattern Matching ('is' ile tip ve değer kontrolü)
        object veri = "Modern C# Öğreniyoruz";
        if (veri is string s && s.StartsWith("Modern"))
        {
            Console.WriteLine($"'is' Pattern ile yakalandı: Uzunluk={s.Length}, Metin: '{s}'");
        }
        Console.WriteLine();
    }
}
