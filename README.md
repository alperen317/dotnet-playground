# 🚀 .NET Playground & Modern C# Öğrenme Rehberi

Bu repo, sıfırdan ileri seviyeye adım adım **Modern .NET ve C#** ekosistemini pratik yaparak öğrenmek için hazırlanmış interaktif bir çalışma alanıdır.

---

## 📅 Yol Haritası (Curriculum)

| Gün | Konu Başlığı | Durum |
| :--- | :--- | :--- |
| **Gün 1** | **Modern C# Derinlemesine (Syntax, OOP, Records, Generics, LINQ, Async/Await, DI)** | ✅ **Tamamlandı** |
| **Gün 2** | *ASP.NET Core Minimal APIs & RESTful API Mimarisi* | ⏳ Sırada |
| **Gün 3** | *Entity Framework Core & Veritabanı Yönetimi* | ⏳ Planlandı |
| **Gün 4** | *Clean Architecture, CQRS & MediatR* | ⏳ Planlandı |
| **Gün 5** | *Unit Testing (xUnit, Moq, FluentAssertions)* | ⏳ Planlandı |
| **Gün 6** | *Microservices Temelleri & Event-Driven (.NET + RabbitMQ/Kafka)* | ⏳ Planlandı |

---

## 📘 Gün 1: Modern C# ve İleri Seviye Temeller

Gün 1 kapsamında hazırlanan konular, açıklamaları ve kaynak kod dosyaları:

### 1. [C# Syntax & Tipler](file:///C:/Users/alperen.aslan/Desktop/Work/dotnet-playground/src/Day01_CSharp/01_SyntaxBasics.cs)
* **Value Types (Stack) vs Reference Types (Heap)** farkları.
* **Nullable Reference Types (`string?`)** ve Null Güvenliği (`?.`, `??`, `??=`).
* **Modern Switch Expressions & Pattern Matching** (`is`, aralık kontrolleri `<, >=, and, or`).
* **String Interpolation & Raw String Literals (`"""..."""`)**.

### 2. [Class, Interface & OOP](file:///C:/Users/alperen.aslan/Desktop/Work/dotnet-playground/src/Day01_CSharp/02_ClassesAndInterfaces.cs)
* **Properties:** `{ get; set; }`, `{ get; init; }` (immutable özellikler) ve Encapsulation (`private set`).
* **C# 12+ Primary Constructors:** Sınıf başlığında constructor tanımlama.
* **Kalıtım (Inheritance) & Polimorfizm:** `abstract`, `virtual`, `override`.
* **Interface Mantığı:** Gevşek bağlılık (Loose Coupling) ve C# 8+ Default Interface Methods.

### 3. [Record & Enum](file:///C:/Users/alperen.aslan/Desktop/Work/dotnet-playground/src/Day01_CSharp/03_RecordsAndEnums.cs)
* **Record vs Class:** Referans Eşitliği vs Değer Eşitliği (Value-based Equality).
* **Positional Records & Immutability:** `public record User(int Id, string Name);`
* **Non-destructive Mutation:** `with` ifadesi ile güvenli kopya oluşturma.
* **Enums & `[Flags]` Enum:** Bitwise operasyonlar (`|`, `&`, `~`, `HasFlag`) ile çoklu yetkilendirme.

### 4. [Generics & Constraints](file:///C:/Users/alperen.aslan/Desktop/Work/dotnet-playground/src/Day01_CSharp/04_Generics.cs)
* **Neden Generics?** Boxing/Unboxing performans maliyetini önleme ve Compile-time Type Safety.
* **Generic Metotlar ve Sınıflar:** `ServiceResult<T>` pattern.
* **Generic Kısıtlamalar (Constraints):** `where T : class`, `where T : struct`, `where T : new()`, `where T : IEntity`.

### 5. [LINQ (Language Integrated Query)](file:///C:/Users/alperen.aslan/Desktop/Work/dotnet-playground/src/Day01_CSharp/05_Linq.cs)
* **Deferred Execution (Ertelenmiş Çalışma)** vs **Immediate Execution (`ToList()`, `Count()`)**.
* **Filtreleme & Sıralama:** `Where`, `OrderBy`, `ThenBy`, `FirstOrDefault`, `Any`, `All`.
* **Dönüştürme & Düzleştirme:** `Select`, `SelectMany`.
* **Gruplama & Agregasyon:** `GroupBy`, `Sum`, `Average`, `Count`, `Max`.
* **Sayfalama & Paketleme:** `Skip`, `Take`, `Chunk`.

### 6. [Exception Handling (Hata Yönetimi)](file:///C:/Users/alperen.aslan/Desktop/Work/dotnet-playground/src/Day01_CSharp/06_ExceptionHandling.cs)
* **`try - catch - finally`** çalışma akışı ve kaynak temizliği.
* **Catch Sıralaması:** Özelden genele hata yakalama.
* **Exception Filters:** `catch (ApiException ex) when (ex.StatusCode == 404)`.
* **Kritik Kural:** `throw;` (Stack Trace'i korur) vs `throw ex;` (Stack Trace'i sıfırlar).
* **Custom (Özel) Exception** sınıfları oluşturma.

### 7. [Async / Await & Task](file:///C:/Users/alperen.aslan/Desktop/Work/dotnet-playground/src/Day01_CSharp/07_AsyncAwaitTask.cs)
* **Neden Asenkron?** I/O işlemlerinde ThreadPool thread'lerini bloklamama mantığı.
* **`Task` & `Task<T>`** kavramları ve `async / await` State Machine arkası.
* **Eşzamanlı Paralel İstekler:** `Task.WhenAll` ve `Task.WhenAny`.
* **İptal Yönetimi:** `CancellationTokenSource` & `CancellationToken`.
* **Async Anti-Pattern'ler:** `async void` tehlikesi ve `.Result` / `.Wait()` kilitlenmeleri (Deadlock).

### 8. [Dependency Injection (DI) Mantığı](file:///C:/Users/alperen.aslan/Desktop/Work/dotnet-playground/src/Day01_CSharp/08_DependencyInjection.cs)
* **Inversion of Control (IoC)** ve Bağımlılıkları Dışarıdan Alma (Dependency Inversion).
* **Sıkı Bağımlılık (Tight Coupling)** vs **Gevşek Bağımlılık (Loose Coupling)**.
* **Servis Yaşam Döngüleri (Lifetimes):**
  * 🟡 **Transient (`AddTransient`):** Her talepte YENİ bir nesne örneği.
  * 🟢 **Scoped (`AddScoped`):** Aynı HTTP isteği / Scope içinde TEK bir örnek, yeni istekte YENİ örnek.
  * 🔵 **Singleton (`AddSingleton`):** Uygulama ömrü boyunca TEK bir ortak örnek.

### 9. [🎯 Gün 1 Pratik Alıştırmalar](file:///C:/Users/alperen.aslan/Desktop/Work/dotnet-playground/src/Day01_CSharp/09_Exercises.cs)
* Gerçek senaryolarla Banka komisyon hesaplama (Record + Pattern Matching).
* E-Ticaret sipariş analizi (LINQ GroupBy & Aggregations).
* Dağıtık depo stok sorgusu (Async/Await & `Task.WhenAll`).

---

## 🏃‍♂️ Projeyi Çalıştırma

Terminalden projeyi başlatarak interaktif konsol menüsüne erişebilirsiniz:

```bash
dotnet run --project src/Day01_CSharp
```

Menüden istediğiniz modülün numarasını (1-9) seçebilir veya `A` yazarak tüm Gün 1 müfredatının çıktısını sırayla izleyebilirsiniz.
