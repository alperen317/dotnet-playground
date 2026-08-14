namespace Day01_CSharp;

using System.Diagnostics;

/// <summary>
/// GÜN 1 - BÖLÜM 7: Asynchronous Programming (Task, async / await, CancellationToken)
/// </summary>
public static class AsyncAwaitTaskTutorial
{
    public static async Task RunAsync()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("  7. ASYNC / AWAIT & TASK PROGRAMLAMA");
        Console.WriteLine("=======================================================");
        Console.WriteLine("Asenkron programlama, I/O operasyonlarında (Veritabanı, HTTP,");
        Console.WriteLine("Dosya) thread'leri BLOKE ETMEDEN verimli kullanmayı sağlar.\n");
        Console.ResetColor();

        await TemelAsyncAwait();
        await ParalelGorevlerWhenAll();
        await HizliYarisiWhenAny();
        await CancellationTokenIleIptal();
        AsyncAntiPatternler();
    }

    /// <summary>
    /// 7.1 Temel async ve await Akışı
    /// </summary>
    private static async Task TemelAsyncAwait()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 7.1 Temel async / await ve Thread Davranışı ---");
        Console.ResetColor();

        Console.WriteLine($"[Thread #{Environment.CurrentManagedThreadId}] Veri çekme isteği gönderiliyor...");
        
        string veri = await VeriGetirSimulasyonuAsync("https://api.example.com/users");
        
        Console.WriteLine($"[Thread #{Environment.CurrentManagedThreadId}] Gelen Veri: {veri}\n");
    }

    private static async Task<string> VeriGetirSimulasyonuAsync(string url)
    {
        // Thread.Sleep(1000) thread'i kilitler (BLOKE EDER)!
        // Task.Delay(1000) ise thread'i serbest bırakır (NON-BLOCKING), süre bitince bir thread geri alır.
        await Task.Delay(500); 
        return $"{url} -> [200 OK - 5 Kullanıcı]";
    }

    /// <summary>
    /// 7.2 Task.WhenAll ile Eşzamanlı (Concurrent) Görevleri Çalıştırma
    /// </summary>
    private static async Task ParalelGorevlerWhenAll()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 7.2 Task.WhenAll ile Paralel I/O İstekleri ---");
        Console.ResetColor();

        var sw = Stopwatch.StartNew();

        // 3 farklı servisten aynı anda veri çekelim (Seri çağrılsaydı 300+300+300 = 900ms sürerdi)
        Task<string> taskHava = ServisSorgulaAsync("Hava Durumu", 300);
        Task<string> taskDoviz = ServisSorgulaAsync("Döviz Kurları", 300);
        Task<string> taskHaber = ServisSorgulaAsync("Son Haberler", 300);

        // Üç görevin de bitmesini eşzamanlı bekliyoruz:
        string[] sonuclar = await Task.WhenAll(taskHava, taskDoviz, taskHaber);

        sw.Stop();
        foreach (var sonuc in sonuclar)
        {
            Console.WriteLine($"  * {sonuc}");
        }
        Console.WriteLine($"Toplam Geçen Süre: {sw.ElapsedMilliseconds} ms (Eşzamanlı çalıştığı için ~300ms!)\n");
    }

    private static async Task<string> ServisSorgulaAsync(string servisAdi, int delayMs)
    {
        await Task.Delay(delayMs);
        return $"{servisAdi} verisi hazır ({delayMs}ms)";
    }

    /// <summary>
    /// 7.3 Task.WhenAny (İlk biten görevi alma - Örn: En hızlı DNS veya Cache)
    /// </summary>
    private static async Task HizliYarisiWhenAny()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 7.3 Task.WhenAny ile İlk Tamamlanan Görevi Yakalama ---");
        Console.ResetColor();

        var sunucu1 = SunucuPingAsync("Sunucu A (Avrupa)", 400);
        var sunucu2 = SunucuPingAsync("Sunucu B (Türkiye)", 150);
        var sunucu3 = SunucuPingAsync("Sunucu C (ABD)", 600);

        Task<string> ilkBitenTask = await Task.WhenAny(sunucu1, sunucu2, sunucu3);
        string kazanan = await ilkBitenTask;

        Console.WriteLine($"İlk Yanıt Veren: {kazanan}\n");
    }

    private static async Task<string> SunucuPingAsync(string ad, int pingMs)
    {
        await Task.Delay(pingMs);
        return $"{ad} [Ping: {pingMs}ms]";
    }

    /// <summary>
    /// 7.4 CancellationToken ile İptal Edilebilir Asenkron İşlemler
    /// </summary>
    private static async Task CancellationTokenIleIptal()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 7.4 CancellationToken ile İşlemi İptal Etme ---");
        Console.ResetColor();

        // 300 ms sonra otomatik iptal sinyali gönderecek bir token oluşturuyoruz:
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));

        try
        {
            Console.WriteLine("Uzun süren dosya indirme işlemi başladı (1000 ms sürecek)...");
            await DosyaIndirAsync("https://files.com/huge.zip", cts.Token);
            Console.WriteLine("İndirme tamamlandı.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("[İPTAL EDİLDİ]: Zaman aşımına uğradı ve CancellationToken ile güvenle durduruldu!\n");
        }
    }

    private static async Task DosyaIndirAsync(string url, CancellationToken cancellationToken)
    {
        for (int i = 1; i <= 10; i++)
        {
            // Her adımda iptal istendi mi kontrol ediyoruz:
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(100, cancellationToken);
            Console.Write(".");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// 7.5 Async Anti-Pattern'ler ve Kaçınılması Gereken Hatalar
    /// </summary>
    private static void AsyncAntiPatternler()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 7.5 Asenkron Programlama Altın Kuralları & Anti-Pattern'ler ---");
        Console.ResetColor();

        Console.WriteLine("1. 'async void' YERİNE her zaman 'async Task' kullanın!");
        Console.WriteLine("   (async void sadece UI Event Handler'larda kullanılır; hata fırlatılırsa catch edilemez ve uygulamayı çökertebilir).");
        Console.WriteLine("2. '.Result' veya '.Wait()' KULLANMAYIN! (Sync-over-async deadlock oluşturur). Her zaman 'await' kullanın.");
        Console.WriteLine("3. CPU-bound (yoğun matematik/döngü) işler için Task.Run(...) tercih edilir; I/O işler için Task.Run gereksizdir.");
        Console.WriteLine();
    }
}
