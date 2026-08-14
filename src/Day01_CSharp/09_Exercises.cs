namespace Day01_CSharp;

/// <summary>
/// GÜN 1: Pratik Alıştırmalar ve Görevler (Hands-on Practice)
/// </summary>
public static class Exercises
{
    public static async Task RunAsync()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("  GÜN 1 - PRATİK ALIŞTIRMALAR VE ÇÖZÜMLERİ");
        Console.WriteLine("=======================================================\n");
        Console.ResetColor();

        Alistirma1_RecordVePatternMatching();
        Alistirma2_LinqIleRaporlama();
        await Alistirma3_AsyncParalelHesaplama();
    }

    /// <summary>
    /// GÖREV 1: Record, Pattern Matching & Nullable
    /// Bir banka işlemi record'u oluşturup türüne göre (Yatırma, Çekme, Transfer) komisyon hesaplama
    /// </summary>
    private static void Alistirma1_RecordVePatternMatching()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- Alıştırma 1: Record & Pattern Matching ---");
        Console.ResetColor();

        List<Islem> islemler =
        [
            new("TR1", IslemTuru.Yatirma, 1000m),
            new("TR2", IslemTuru.Cekme, 500m),
            new("TR3", IslemTuru.EftHavale, 2500m),
            new("TR4", IslemTuru.KriptoTransfer, 10000m)
        ];

        foreach (var islem in islemler)
        {
            decimal komisyon = islem.Tur switch
            {
                IslemTuru.Yatirma => 0m,
                IslemTuru.Cekme => 5m,
                IslemTuru.EftHavale => islem.Tutar * 0.005m, // %0.5
                IslemTuru.KriptoTransfer when islem.Tutar > 5000m => 25m,
                IslemTuru.KriptoTransfer => 10m,
                _ => 0m
            };

            Console.WriteLine($"İşlem: {islem.Tur,-15} | Tutar: {islem.Tutar,8:C2} | Komisyon: {komisyon:C2}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// GÖREV 2: LINQ ile E-Ticaret Veri Analizi
    /// </summary>
    private static void Alistirma2_LinqIleRaporlama()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- Alıştırma 2: LINQ ile Veri Analizi ---");
        Console.ResetColor();

        List<MusteriSiparis> siparisler =
        [
            new("Alperen", "Elektronik", 4500m, true),
            new("Zeynep", "Kitap", 350m, true),
            new("Alperen", "Elektronik", 1200m, true),
            new("Can", "Giyim", 850m, false), // Onaylanmamış
            new("Zeynep", "Elektronik", 9500m, true),
            new("Mert", "Giyim", 1600m, true)
        ];

        // 1. Sadece onaylı siparişlerden en çok harcama yapan müşteriyi bul:
        var enCokHarcayan = siparisler
            .Where(s => s.Onaylandi)
            .GroupBy(s => s.MusteriAdi)
            .Select(g => new { Musteri = g.Key, ToplamHarcama = g.Sum(x => x.Tutar) })
            .OrderByDescending(x => x.ToplamHarcama)
            .FirstOrDefault();

        Console.WriteLine($"En Çok Harcama Yapan Müşteri: {enCokHarcayan?.Musteri} ({enCokHarcayan?.ToplamHarcama:C2})");

        // 2. Kategori bazlı toplam ciro:
        var kategoriCiro = siparisler
            .Where(s => s.Onaylandi)
            .GroupBy(s => s.Kategori)
            .Select(g => new { Kategori = g.Key, Ciro = g.Sum(x => x.Tutar) });

        Console.WriteLine("Kategori Ciroları:");
        foreach (var kc in kategoriCiro)
        {
            Console.WriteLine($"  - {kc.Kategori,-12}: {kc.Ciro:C2}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// GÖREV 3: Async/Await ile Paralel İşlem Simülasyonu
    /// </summary>
    private static async Task Alistirma3_AsyncParalelHesaplama()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- Alıştırma 3: Async/Await & Task.WhenAll ---");
        Console.ResetColor();

        Console.WriteLine("3 Farklı kaynaktan stok durumu sorgulanıyor...");

        var t1 = DepoSorgulaAsync("İstanbul Depo", 250);
        var t2 = DepoSorgulaAsync("Ankara Depo", 180);
        var t3 = DepoSorgulaAsync("İzmir Depo", 310);

        var sonuclar = await Task.WhenAll(t1, t2, t3);
        int toplamStok = sonuclar.Sum();

        Console.WriteLine($"Tüm depolar sorgulandı! Toplam Mevcut Stok: {toplamStok} adet\n");
    }

    private static async Task<int> DepoSorgulaAsync(string depoAdi, int delayMs)
    {
        await Task.Delay(delayMs);
        int stok = Random.Shared.Next(20, 100);
        Console.WriteLine($"  [✓] {depoAdi} yanıt verdi: {stok} adet");
        return stok;
    }
}

public enum IslemTuru { Yatirma, Cekme, EftHavale, KriptoTransfer }
public record Islem(string Id, IslemTuru Tur, decimal Tutar);
public record MusteriSiparis(string MusteriAdi, string Kategori, decimal Tutar, bool Onaylandi);
