# Depo Ürün – Kutu – Sevkiyat Takip Uygulaması

Bu proje, depo operasyonunu simüle eden küçük ölçekli bir takip sistemidir.  
Ürünlerin kutulara atanması, kutu durumlarının yönetilmesi ve sevkiyat sürecinin izlenmesi amaçlanmıştır.

Uygulama, katmanlı mimari yapıda geliştirilmiş olup Windows Forms istemcisi üzerinden Web API ile haberleşmektedir.

---

## 🏗️ Proje Yapısı

Proje katmanlı mimari prensiplerine uygun olarak aşağıdaki yapıda geliştirilmiştir:

- **WarehouseTracker.API (Controller Katmanı)**  
  API katmanıdır. HTTP isteklerini karşılayan controller’ları içerir.  
  Gelen istekleri Business (Service) katmanına iletir ve sonuçları istemciye döner.

- **WarehouseTracker.Business (Service Katmanı)**  
  İş kurallarının ve uygulama mantığının bulunduğu katmandır.  
  Validasyonlar, operasyonlar ve iş akışları burada yönetilir.  
  Data (Repository) katmanını kullanarak veri işlemlerini gerçekleştirir.

- **WarehouseTracker.Data (Repository & DbContext Katmanı)**  
  Veri erişim katmanıdır.  
  Entity Framework Core kullanılarak veritabanı işlemleri gerçekleştirilir.  
  Repository pattern uygulanarak veri erişimi soyutlanmıştır.  
  Ayrıca DbContext ve SeedData yapıları bu katmanda yer alır.

- **WarehouseTracker.Entities (Entity / DTO / Enum Katmanı)**  
  Veri modellerinin bulunduğu katmandır.  
  - Entity sınıfları (Product, Box)  
  - DTO yapıları (ProductDto, BoxDto vb.)  
  - Enum tanımları (BoxStatus)  
  bu katmanda yer almaktadır.

- **WarehouseTracker.WinForms (UI Katmanı)**  
  Kullanıcı arayüzünü içeren katmandır.  
  Tüm veri işlemleri doğrudan veritabanı yerine Web API üzerinden gerçekleştirilir.  
  API ile iletişim `ApiClient` aracılığıyla sağlanmaktadır.

---

## 🛠️ Kullanılan Teknolojiler

- **C#** – Uygulama geliştirme dili
- **.NET (Core / .NET 10)** – Uygulama platformu
- **ASP.NET Core Web API** – Backend servis katmanı
- **Windows Forms** – Masaüstü kullanıcı arayüzü
- **Entity Framework Core** – ORM ve veri erişim yönetimi
- **SQL Server** – Veritabanı
- **Swagger (Swashbuckle)** – API endpointlerini test etmek ve dokümante etmek için kullanılmıştır

---

## ▶️ Uygulamanın Çalıştırılması

Uygulama aşağıdaki adımlar ile çalıştırılabilir:

1. Proje Visual Studio ile açılır.

2. Öncelikle **WarehouseTracker.API** projesi çalıştırılır.

3. Uygulama ilk açıldığında:
   - Veritabanı otomatik oluşturulur.
   - Gerekli tablolar oluşturulur.
   - Seed (örnek) veriler yüklenir.

4. Daha sonra Visual Studio üzerinde, çalıştırma butonunun sol tarafında bulunan proje seçim alanından  
   **Başlangıç projelerini yapılandır (Set Startup Projects)** seçilir.

5. Açılan ekranda:
   - **WarehouseTracker.API** ve **WarehouseTracker.WinForms** projeleri seçilir.
   - Her iki proje için de **Başlat(Start)** seçeneği işaretlenir.

6. Proje çalıştırılır.

7. Kullanıcı arayüzü üzerinden sistem doğrudan test edilebilir.

---

## ⚙️ Varsayımlar

- Bir ürün aynı anda yalnızca bir kutuya atanabilir.
- Bir kutu birden fazla ürün içerebilir.
- Kutu durumları aşağıdaki değerlerden biri olabilir:
  - Koli Tamam
  - Koli Hazır
  - Koli Sevk Edilmiş
- Tüm veri işlemleri API üzerinden yapılmaktadır.  
  WinForms uygulaması doğrudan veritabanı ile iletişim kurmaz.

---

## ⚠️ Bilinen Eksikler / Geliştirme Önerileri

- Yeni ürün ekleme ve yeni kutu oluşturma işlemleri arayüz üzerinden yapılmamaktadır.  
  (Veritabanı üzerinden eklenebilir, yapı genişletmeye uygundur.)

- Kutu durumlarının ekranda daha kullanıcı dostu şekilde gösterimi iyileştirilebilir.

- Arayüz tarafında kullanıcı deneyimi geliştirilebilir.

---

## 🎯 Genel Not

Bu proje, teknik case kapsamında istenilen gereksinimleri karşılayacak şekilde  
küçük, sade ve bakım yapılabilir bir yapı hedeflenerek geliştirilmiştir.

Uygulama uçtan uca çalışmakta olup:
- WinForms (UI) → API (Controller) → Business (Service) → Data (Repository) → Database (SQL Server) akışı sağlanmaktadır.

Tüm işlemler kullanıcı arayüzünden başlatılmakta ve veritabanına kadar doğru şekilde yansımaktadır.