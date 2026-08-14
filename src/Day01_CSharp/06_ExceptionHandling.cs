namespace Day01_CSharp;

/// <summary>
/// GÜN 1 - BÖLÜM 6: Exception Handling (Hata Yönetimi) ve Best Practices
/// </summary>
public static class ExceptionHandlingTutorial
{
    public static void Run()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("  6. EXCEPTION HANDLING (HATA YÖNETİMİ)");
        Console.WriteLine("=======================================================\n");
        Console.ResetColor();

        TemelTryCatchFinally();
        CatchSiralamasiVeFiltreleme();
        ThrowVsThrowExFarki();
        CustomExceptionKullanimi();
    }

    /// <summary>
    /// 6.1 Temel try-catch-finally Yapısı
    /// </summary>
    private static void TemelTryCatchFinally()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 6.1 try - catch - finally Akışı ---");
        Console.ResetColor();

        try
        {
            Console.WriteLine("1. try bloğu başladı.");
            int a = 10;
            int b = 0;
            int sonuc = a / b; // DivideByZeroException fırlatır!
            Console.WriteLine($"Sonuç: {sonuc}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"2. catch bloğu yakaladı: {ex.Message}");
        }
        finally
        {
            // Hata olsa da olmasa da finally bloğu MUTLAKA çalışır!
            // Veritabanı, dosya veya network bağlantılarını kapatmak (dispose) için idealdir.
            Console.WriteLine("3. finally bloğu her zaman çalışır (Kaynak temizliği / Cleanup).\n");
        }
    }

    /// <summary>
    /// 6.2 Catch Blok Sıralaması ve Exception Filters ('when')
    /// </summary>
    private static void CatchSiralamasiVeFiltreleme()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 6.2 Sıralama ve Exception Filters (when Koşulu) ---");
        Console.ResetColor();

        int httpKod = 404;

        try
        {
            SimuleApiIstegi(httpKod);
        }
        // Exception filter: Sadece HTTP 404 olduğunda bu catch'e gir!
        catch (ApiException ex) when (ex.StatusCode == 404)
        {
            Console.WriteLine($"[Filtrelendi] 404 Not Found Hatası: {ex.Message}");
        }
        catch (ApiException ex) when (ex.StatusCode == 500)
        {
            Console.WriteLine($"[Filtrelendi] 500 Sunucu Hatası: {ex.Message}");
        }
        catch (ApiException ex)
        {
            Console.WriteLine($"[Genel Api Hatası]: Kod={ex.StatusCode}, Mesaj={ex.Message}");
        }
        catch (Exception ex)
        {
            // Genel Exception HER ZAMAN en sonda olmalıdır!
            Console.WriteLine($"[Beklenmeyen Hata]: {ex.Message}");
        }
        Console.WriteLine();
    }

    private static void SimuleApiIstegi(int statusCode)
    {
        if (statusCode != 200)
        {
            throw new ApiException(statusCode, $"Servis {statusCode} durum kodu ile başarısız oldu.");
        }
    }

    /// <summary>
    /// 6.3 'throw;' vs 'throw ex;' - Mülakatların ve Prod Hatalarının Vazgeçilmezi!
    /// </summary>
    private static void ThrowVsThrowExFarki()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 6.3 ÇOK ÖNEMLİ: 'throw;' vs 'throw ex;' ---");
        Console.ResetColor();

        Console.WriteLine("KURAL: Bir hatayı yakalayıp tekrar fırlatırken ASLA 'throw ex;' yazmayın!");
        Console.WriteLine("  - 'throw ex;' -> Orijinal Stack Trace'i (hatanın asıl kaynak satırını) SIFIRLAR.");
        Console.WriteLine("  - 'throw;'    -> Orijinal Stack Trace'i KORUR, hatanın nereden doğduğunu gösterir.\n");

        try
        {
            MetotA();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Yakalanan Stack Trace (throw; ile korundu):\n{ex.StackTrace?.Trim()}\n");
        }
    }

    private static void MetotA()
    {
        try
        {
            MetotB();
        }
        catch (Exception)
        {
            // Loglama yapıldıktan sonra...
            // throw ex; // <-- YANLIŞ! Stack trace'i sıfırlar
            throw;       // <-- DOĞRU! Stack trace'i korur
        }
    }

    private static void MetotB()
    {
        throw new InvalidOperationException("MetotB içinde kritik bir hata oluştu!");
    }

    /// <summary>
    /// 6.4 Custom (Özel) Exception Sınıfı Tanımlama
    /// </summary>
    private static void CustomExceptionKullanimi()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 6.4 Custom Exception Tanımlama ---");
        Console.ResetColor();

        try
        {
            BakiyeKontrol(100m, 250m);
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine($"Özel Hata Yakalandı: {ex.Message}");
            Console.WriteLine($"Mevcut Bakiye: {ex.CurrentBalance:C2}, İstenen: {ex.RequestedAmount:C2}\n");
        }
    }

    private static void BakiyeKontrol(decimal mevcut, decimal cekilmekIstenen)
    {
        if (cekilmekIstenen > mevcut)
        {
            throw new InsufficientBalanceException("Hesabınızda yeterli bakiye bulunmamaktadır.", mevcut, cekilmekIstenen);
        }
    }
}

// -------------------------------------------------------------
// ÖZEL EXCEPTION SINIFLARI
// -------------------------------------------------------------

public class ApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public class InsufficientBalanceException(string message, decimal currentBalance, decimal requestedAmount) : Exception(message)
{
    public decimal CurrentBalance { get; } = currentBalance;
    public decimal RequestedAmount { get; } = requestedAmount;
}
