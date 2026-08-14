namespace Day01_CSharp;

/// <summary>
/// GÜN 1 - BÖLÜM 5: LINQ (Language Integrated Query)
/// </summary>
public static class LinqTutorial
{
    public static void Run()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("  5. LINQ (LANGUAGE INTEGRATED QUERY)");
        Console.WriteLine("=======================================================");
        Console.WriteLine("LINQ, koleksiyonlar, veritabanları ve XML üzerinde SQL benzeri");
        Console.WriteLine("sorgular yazmamızı sağlayan güçlü bir C# özelliğidir.\n");
        Console.ResetColor();

        // Örnek Veri Seti
        List<Product> urunler =
        [
            new(1, "Laptop", "Elektronik", 32000m, 15),
            new(2, "Kablosuz Mouse", "Elektronik", 650m, 80),
            new(3, "Mekanik Klavye", "Elektronik", 2400m, 35),
            new(4, "Çalışma Masası", "Mobilya", 4500m, 10),
            new(5, "Ergonomik Sandalye", "Mobilya", 7200m, 0), // Stokta yok
            new(6, "Kahve Makinesi", "Mutfak", 3800m, 22),
            new(7, "Termos Bardak", "Mutfak", 450m, 50),
            new(8, "Monitör 27 inç", "Elektronik", 8900m, 18)
        ];

        DeferredExecutionMantigi(urunler);
        TemelFiltrelemeVeSiralama(urunler);
        ProjeksiyonVeSelectMany();
        GruplamaVeAgregasyon(urunler);
        SayfalamaVeChunking(urunler);
    }

    /// <summary>
    /// 5.1 Deferred (Ertelenmiş) vs Immediate (Anında) Execution
    /// </summary>
    private static void DeferredExecutionMantigi(List<Product> urunler)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 5.1 Deferred (Ertelenmiş) vs Immediate (Anında) Execution ---");
        Console.ResetColor();

        // LINQ sorgusu yazıldığında hemen ÇALIŞMAZ (Deferred Execution).
        // Yalnızca foreach ile dönüldüğünde veya ToList(), ToArray(), Count() çağrıldığında çalışır!
        var sorgu = urunler.Where(u => u.Price > 5000); // Sorgu tanımlandı, henüz çalışmadı!

        Console.WriteLine("Sorgu tanımlandı...");
        // Listeye yeni bir pahalı ürün ekleyelim:
        urunler.Add(new Product(9, "Tablet Pro", "Elektronik", 18500m, 12));

        // Şimdi sorguyu ToList() ile çalıştırıyoruz:
        var sonuc = sorgu.ToList(); // Immediate execution burada gerçekleşti
        Console.WriteLine($"Fiyatı > 5000 olan ürün sayısı: {sonuc.Count} (Yeni eklenen tablet de dahil edildi!)");
        Console.WriteLine();
    }

    /// <summary>
    /// 5.2 Filtreleme (Where) ve Sıralama (OrderBy, ThenBy)
    /// </summary>
    private static void TemelFiltrelemeVeSiralama(List<Product> urunler)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 5.2 Where, OrderBy, ThenBy, FirstOrDefault, Any, All ---");
        Console.ResetColor();

        // Stokta olan, Elektronik kategorisindeki ürünleri fiyata göre pahalıdan ucuza sırala:
        var filtrelenmis = urunler
            .Where(p => p.Stock > 0 && p.Category == "Elektronik")
            .OrderByDescending(p => p.Price)
            .ThenBy(p => p.Name)
            .ToList();

        Console.WriteLine("Stoktaki Elektronik Ürünler (Pahalıdan Ucuza):");
        foreach (var p in filtrelenmis)
        {
            Console.WriteLine($"  - {p.Name} | {p.Price:C2} | Stok: {p.Stock}");
        }

        // Any() & All()
        bool stoktaOlmayanVarMi = urunler.Any(p => p.Stock == 0);
        bool hepsiPahaliMi = urunler.All(p => p.Price > 100);
        Console.WriteLine($"Stokta tükenmiş ürün var mı? {stoktaOlmayanVarMi}");
        Console.WriteLine($"Tüm ürünlerin fiyatı > 100 TL mi? {hepsiPahaliMi}");

        // FirstOrDefault()
        var enPahaliUrun = urunler.OrderByDescending(p => p.Price).FirstOrDefault();
        Console.WriteLine($"En pahalı ürün: {enPahaliUrun?.Name} ({enPahaliUrun?.Price:C2})\n");
    }

    /// <summary>
    /// 5.3 Projeksiyon (Select) ve Düzleştirme (SelectMany)
    /// </summary>
    private static void ProjeksiyonVeSelectMany()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 5.3 Select (Dönüştürme) & SelectMany (Listelerin Listesini Düzleştirme) ---");
        Console.ResetColor();

        List<Department> departmanlar =
        [
            new("Yazılım", ["Alperen", "Can", "Zeynep"]),
            new("Tasarım", ["Elif", "Burak"]),
            new("Pazarlama", ["Selin", "Mert", "Deniz"])
        ];

        // 1. Select: Departman isimlerini alıyoruz
        var isimler = departmanlar.Select(d => d.Name).ToList();
        Console.WriteLine($"Departmanlar: {string.Join(", ", isimler)}");

        // 2. SelectMany: Tüm departmanlardaki çalışanları tek bir düz List<string> haline getirir
        var tumCalisanlar = departmanlar.SelectMany(d => d.Employees).ToList();
        Console.WriteLine($"Şirketteki Tüm Çalışanlar ({tumCalisanlar.Count} kişi): {string.Join(", ", tumCalisanlar)}\n");
    }

    /// <summary>
    /// 5.4 Gruplama (GroupBy) ve Agregasyon (Sum, Average, Count)
    /// </summary>
    private static void GruplamaVeAgregasyon(List<Product> urunler)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 5.4 GroupBy & Agregasyon Fonksiyonları (Sum, Avg, Count) ---");
        Console.ResetColor();

        // Kategoriye göre gruplayalım
        var kategoriGruplari = urunler
            .GroupBy(p => p.Category)
            .Select(g => new
            {
                KategoriAdi = g.Key,
                UrunSayisi = g.Count(),
                ToplamStok = g.Sum(p => p.Stock),
                OrtalamaFiyat = g.Average(p => p.Price),
                EnPahaliFiyat = g.Max(p => p.Price)
            })
            .OrderByDescending(k => k.UrunSayisi);

        foreach (var grup in kategoriGruplari)
        {
            Console.WriteLine($"Kategori: [{grup.KategoriAdi}]");
            Console.WriteLine($"  - Çeşit Sayısı: {grup.UrunSayisi}, Toplam Stok: {grup.ToplamStok}");
            Console.WriteLine($"  - Ort. Fiyat: {grup.OrtalamaFiyat:C2}, Max Fiyat: {grup.EnPahaliFiyat:C2}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// 5.5 Sayfalama (Pagination: Skip & Take) ve C# Chunking
    /// </summary>
    private static void SayfalamaVeChunking(List<Product> urunler)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- 5.5 Sayfalama (Skip/Take) & Chunk (.NET 6+) ---");
        Console.ResetColor();

        int pageSize = 3;
        int pageNumber = 2; // 2. Sayfayı istiyoruz

        var sayfa2 = urunler
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        Console.WriteLine($"Sayfa {pageNumber} (Sayfa Boyutu: {pageSize}):");
        foreach (var p in sayfa2)
        {
            Console.WriteLine($"  * #{p.Id} - {p.Name} ({p.Price:C2})");
        }

        // Chunk: Listeyi 3'erli paketlere bölmek
        Console.WriteLine("\nChunk(3) ile gruplar:");
        int chunkIndex = 1;
        foreach (var chunk in urunler.Chunk(3))
        {
            Console.WriteLine($"  Paket {chunkIndex++}: {string.Join(", ", chunk.Select(x => x.Name))}");
        }
        Console.WriteLine();
    }
}

public record Product(int Id, string Name, string Category, decimal Price, int Stock);
public record Department(string Name, List<string> Employees);
