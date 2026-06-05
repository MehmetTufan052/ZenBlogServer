# ZenBlogServer Proje Egitim Notlari

Bu not, projeyi sonradan tekrar okuyup hatirlamak ve egitim amacli kullanmak icin hazirlandi. Anlatim, projenin su anki hali uzerinden yapilmistir.

## 1. Proje Nedir?

Bu repo, `.NET 9` ile yazilmis bir `ASP.NET Core Web API` projesidir. Amac, bir blog sistemi icin backend tarafini katmanli bir yapiyla kurmaktir.

Su anda proje tam bir urun haline gelmis degil. Ama temel iskelet kurulmus:

- Domain entity'leri tanimlanmis
- Entity Framework Core ile veritabani katmani hazirlanmis
- Generic Repository ve Unit of Work mantigi eklenmis
- API katmani ayaga kaldirilmis
- Ilk migration olusturulmus

Yani bu repo, blog uygulamasinin backend tarafi icin "saglam temel atilmis bir baslangic proje yapisi" durumunda.

## 2. Hangi Mimari Kullaniliyor?

Bu proje klasik tek katmanli bir yapiyla degil, katmanli ve temiz bagimlilik mantigiyla kurulmus.

En dogru tanim su olur:

- `Clean Architecture`
- `Onion Architecture`
- `Layered Architecture`

Bu uc kavramin kesistigi bir yapi kullaniliyor. Pratikte su mantik uygulanmis:

- En icte `Domain` var
- Onun disinda `Application` var
- Onun disinda `Persistence / Infrastructure` var
- En dista `API / Presentation` var

Yani bagimliliklar distan ice dogru akiyor.

### Mantik su:

- `Domain`, kimseye bagli olmaz
- `Application`, `Domain`'e bagli olur
- `Persistence`, `Application`'daki interface'leri uygular
- `API`, gerekli servisleri dis katmanlardan toplar ve uygulamayi ayaga kaldirir

Bu sayede kod daha bakimli, test edilebilir ve buyumeye uygun olur.

## 3. Solution Yapisi

Solution dosyasi: `ZenBlogServer.sln`

Solution 3 ana klasore ayrilmis:

- `Core`
- `Infrastructure`
- `Presentation`

Alt projeler:

### Core

#### `Core/ZenBlog.Domain`
Bu katman, sistemin en temel is modellerini tutar.

Burada sunlar var:

- `BaseEntity`
- `Blog`
- `Category`
- `ContactInfo`
- `Message`
- `Social`

Bu katmanin gorevi:

- veritabanindan bagimsiz sekilde is varliklarini tanimlamak
- sistemin temel kavramlarini tutmak

#### `Core/ZenBlog.Application`
Bu katman, uygulamanin kurallarini ve soyutlamalarini tasimak icin kullanilir.

Su anda burada ozellikle persistence contract'lari var:

- `IRepository<TEntity>`
- `IUnitOfWork`

Bu katmanin gorevi:

- "veriye nasil ulasilacak" degil, "hangi operasyonlara ihtiyac var" sorusunu tanimlamak
- interface'leri tutarak somut teknolojiden bagimsiz kalmak

Yani burada SQL Server, EF Core gibi teknolojilerden bahsedilmez. Sadece ihtiyac duyulan soyut davranislar tanimlanir.

### Infrastructure

#### `Infrastructure/ZenBlog.Persistence`
Bu katman, veri erisiminin gercekten yapildigi yerdir.

Burada sunlar var:

- `AppDbContext`
- `GenericRepository`
- `UnitOfWork`
- `ServiceRegistrations`
- `Migrations`

Bu katmanin gorevi:

- `Application` katmanindaki interface'leri gercekleştirmek
- EF Core ile SQL Server baglantisini kurmak
- entity'leri tabloya cevirmek
- migration yonetmek

#### `Infrastructure/ZenBlog.Infrastructure`
Bu proje su anda bos gorunuyor. Muhtemelen ileride e-posta, dosya servisi, harici API entegrasyonu, cache gibi teknik servisler icin ayrilmis.

Yani su an sistemde aktif bir rol oynamiyor ama mimari olarak yer acilmis.

### Presentation

#### `Presentation/ZenBlog.API`
Bu katman, uygulamanin disa acilan yuzudur.

Burada sunlar var:

- `Program.cs`
- controller'lar
- `appsettings`
- `launchSettings`

Bu katmanin gorevi:

- HTTP isteklerini almak
- servisleri DI container'a eklemek
- uygulamayi ayaga kaldirmak
- API endpoint'lerini expose etmek

## 4. Katmanlar Arasi Bagimlilik Mantigi

Projede referanslar su sekilde kurulmus:

- `ZenBlog.Application` -> `ZenBlog.Domain`
- `ZenBlog.Persistence` -> `ZenBlog.Application`
- `ZenBlog.API` -> `ZenBlog.Application`
- `ZenBlog.API` -> `ZenBlog.Persistence`

Bu cok onemli cunku mimarinin omurgasi burada.

### Neden boyle?

API katmani direkt entity yazabilir, veritabaniyla konusabilir gibi gorunse de bu uzun vadede daginiklik olusturur.

Buradaki kurgu sunu hedefliyor:

1. Is modeli `Domain`'de dursun
2. Soyut veri contract'lari `Application`'da dursun
3. Gercek EF Core kodu `Persistence`'ta dursun
4. API sadece servisleri kullanip istegi disari acsin

Bu duzen buyudukce cok fayda saglar.

## 5. Domain Katmani Ne Ise Yariyor?

Domain katmanindaki temel sinif `BaseEntity`.

### `BaseEntity`

Tum entity'lerde ortak alanlar burada:

- `Id`
- `CreatedAt`
- `UpdatedAt`

Bu sayede her tabloda ortak bir temel model kullaniliyor.

### `Blog`

Blog yazisini temsil eder:

- `Title`
- `CoverImage`
- `BlogImage`
- `Description`
- `CategoryId`
- `Category`

Burada `CategoryId` foreign key, `Category` ise navigation property mantiginda kullaniliyor.

### `Category`

Blog kategorilerini tutar:

- `CategoryName`
- `Blogs`

Yani bir kategoriye birden fazla blog baglanabilir. Bu da bire-cok iliskiyi gosterir.

### `ContactInfo`

Iletisim sayfasinda kullanilabilecek sabit bilgileri tutar:

- adres
- e-posta
- telefon
- harita linki

### `Message`

Iletisim formundan gelen mesajlar icin dusunulmus:

- gonderen adi
- e-posta
- konu
- mesaj icerigi
- okunma durumu

### `Social`

Sosyal medya baglantilari icin dusunulmus:

- baslik
- url
- icon

## 6. Application Katmani Ne Ise Yariyor?

Bu katmanda su anda en onemli nokta interface'lerin tutulmasi.

### `IRepository<TEntity>`

Bu interface su operasyonlari tanimliyor:

- tum kayitlari getirme
- sorgu uretme
- id ile getirme
- filtre ile tek kayit getirme
- ekleme
- guncelleme
- silme

Bu yapi sunu saglar:

- ust katmanlar EF Core'a dogrudan baglanmaz
- veri erisim detaylari degistiginde ust katmanlar daha az etkilenir

### `IUnitOfWork`

Su anda sadece:

- `SaveChangesAsync()`

metodunu iceriyor.

Mantik olarak repository'lerle yapilan operasyonlarin tek transaction mantigi altinda kaydedilmesi amaclanir.

Su an sade bir hali var ama ileride transaction, rollback, birden fazla repository koordinasyonu gibi konularla buyuyebilir.

## 7. Persistence Katmani Ne Ise Yariyor?

Bu proje veri tarafinin somut uygulamasi.

### `AppDbContext`

EF Core'un ana sinifi.

Burada su `DbSet`'ler tanimli:

- `Blogs`
- `Categories`
- `ContactInfos`
- `Messages`
- `Socials`

Bu ne demek?

EF Core bu entity'leri tablo olarak algilar ve migration uretir.

### `GenericRepository<TEntity>`

Bu sinif, `IRepository<TEntity>` interface'inin gercek uygulamasi.

Yaptigi sey:

- EF Core `DbSet<TEntity>` uzerinden temel CRUD islerini yapmak

Su an icinde:

- `CreateAsync`
- `Delete`
- `GetAllAsync`
- `GetByIdAsync`
- `GetSingleAsync`
- `Update`

metotlari var.

### Onemli not

`GetQuery()` metodu henuz tamamlanmamis ve `NotImplementedException` firlatiyor.

Bu, su demek:

- mimari dusunulmus
- ama butun detaylar henuz tamamlanmamis

Yani proje gelisim asamasinda.

### `UnitOfWork`

Bu sinif `IUnitOfWork` interface'ini uygular ve `AppDbContext.SaveChangesAsync()` cagirir.

Su an minimal bir Unit of Work uygulanmis.

### `ServiceRegistrations`

Burasi dependency injection icin cok onemli.

`AddPersistence(...)` extension metodu icinde:

- `AppDbContext` SQL Server ile ekleniyor
- `IUnitOfWork -> UnitOfWork`
- `IRepository<> -> GenericRepository<>`

eslestirmeleri yapiliyor.

Yani API katmani sadece `builder.Services.AddPersistence(builder.Configuration);` diyerek persistence servislerini topluca sisteme ekliyor.

Bu, temiz bir registration yaklasimidir.

## 8. Veritabani Tarafi Nasil Kurulmus?

Projede `Entity Framework Core` kullaniliyor.

Kullanilan saglayici:

- `Microsoft.EntityFrameworkCore.SqlServer`

Yani veritabani olarak `SQL Server` dusunulmus.

### Migration durumu

Projede ilk migration mevcut:

- `mig_initial`

Bu migration su tablolari olusturuyor:

- `Categories`
- `Blogs`
- `ContactInfos`
- `Messages`
- `Socials`

Ek olarak:

- `Blogs` tablosu `Categories` tablosuna `CategoryId` ile bagli
- yani bire-cok iliski kurulmus

### Baglanti string'i nerede?

`appsettings.json` icinde connection string yok.

Buna karsilik `ZenBlog.API.csproj` icinde `UserSecretsId` tanimli.
Gercek baglanti bilgisi `User Secrets` icinde tutuluyor.

Su anda tespit edilen deger:

`ConnectionStrings:SqlConnection = Server=DESKTOP-MO1FN9D\SQL2019; initial catalog=ZenBlogDb;integrated security=true; trustServerCertificate=true`

Bu yaklasim ozellikle gelistirme ortaminda hassas bilgileri repoya yazmamak icin kullanilir.

## 9. API Katmani Nasil Calisiyor?

Uygulama giris noktasi `Presentation/ZenBlog.API/Program.cs`.

Burada su adimlar var:

1. `WebApplication.CreateBuilder(args)` ile builder olusturuluyor
2. `AddPersistence(builder.Configuration)` ile persistence servisleri ekleniyor
3. `AddControllers()` ile controller destegi ekleniyor
4. `AddOpenApi()` ile OpenAPI destegi ekleniyor
5. `Build()` ile app olusturuluyor
6. Development ortaminda `MapOpenApi()` cagriliyor
7. `UseHttpsRedirection()` aktif
8. `UseAuthorization()` aktif
9. `MapControllers()` ile endpoint'ler baglaniyor
10. `Run()` ile uygulama baslatiliyor

### Dikkat edilmesi gereken nokta

Su an gercek blog endpoint'leri yok.
Controller tarafinda sadece varsayilan ornek controller var:

- `WeatherForecastController`

Bu da bize su bilgiyi verir:

- iskelet kurulmus
- ama asıl business endpoint'leri henuz gelistirilme asamasinda

## 10. Bu Projede Su Anda Ne Var, Ne Yok?

### Su anda var

- Katmanli mimari
- Domain entity'leri
- EF Core DbContext
- SQL Server entegrasyonu
- Generic repository
- Unit of Work
- Dependency Injection kayitlari
- Ilk migration
- API ayaga kalkis yapisi
- OpenAPI destegi

### Su anda eksik veya henuz baslangic seviyesinde

- Gercek blog/category/message/social controller'lari
- Service katmani veya use-case siniflari
- DTO / ViewModel yapilari
- Validation
- AutoMapper benzeri mapping yapisi
- Exception handling middleware
- Logging / auditing detaylari
- Authentication / authorization kurallari
- Test projeleri
- `GetQuery()` implementasyonu
- `Infrastructure` projesinde aktif servisler

Yani su anki haliyle proje "kurumsal yapiya uygun bir baslangic backend iskeleti" diyebiliriz.

## 11. Proje Nasil Kurulmus?

Asagidaki kurulum mantigi izlenmis gorunuyor:

### 1. Solution olusturulmus

Bir ana solution altinda projeler ayri ayri acilmis:

- Domain
- Application
- Persistence
- Infrastructure
- API

### 2. Katman referanslari verilmis

Her proje yalnizca ihtiyac duydugu katmani referansliyor.

Bu en kritik kurulum adimlarindan biri.

### 3. Entity'ler tanimlanmis

Blog sisteminde kullanilacak temel tablolar once `Domain` katmaninda modellenmis.

### 4. Application contract'lari yazilmis

Repository ve Unit of Work interface'leri eklenmis.

### 5. EF Core entegre edilmis

`Persistence` projesine:

- SQL Server provider
- EF Core tools

paketleri eklenmis.

### 6. DbContext yazilmis

Entity'ler `DbSet` olarak tanimlanmis.

### 7. Generic repository ve unit of work yazilmis

Soyut veri contract'larinin somut karsiligi hazirlanmis.

### 8. DI registration eklenmis

Bir extension method ile servis kayitlari merkezilestirilmis.

### 9. API baslangic yapisi baglanmis

`Program.cs` icinde persistence katmani sisteme eklenmis.

### 10. Migration alinmis

Entity'lerden veritabani semasi uretilmis.

### 11. Baglanti bilgisi User Secrets'a alinmis

Bu, guvenlik ve temiz repo yonetimi acisindan dogru bir adim.

## 12. Projeyi Lokalde Nasil Calistirirsin?

Bu repo icin mantikli kurulum adimi su sekilde:

### Gereksinimler

- `.NET 9 SDK`
- `SQL Server`
- Gerekirse `Entity Framework CLI`

Bu makinede `dotnet --version` sonucu:

- `9.0.314`

### Adim 1: User Secrets icine connection string gir

API projesinde `UserSecretsId` tanimli oldugu icin connection string'i oraya koyman gerekir.

Ornek komut:

```powershell
dotnet user-secrets set "ConnectionStrings:SqlConnection" "Server=SUNUCUADI;Initial Catalog=ZenBlogDb;Integrated Security=true;TrustServerCertificate=true" --project Presentation\ZenBlog.API\ZenBlog.API.csproj
```

Eger mevcut makinedeki ayari kullanacaksan bunun su anda tanimli oldugu goruldu:

```text
Server=DESKTOP-MO1FN9D\SQL2019; initial catalog=ZenBlogDb;integrated security=true; trustServerCertificate=true
```

### Adim 2: Migration'lari veritabanina uygula

Eger veritabani henuz olusmadiysa su komut mantiklidir:

```powershell
dotnet ef database update --project Infrastructure\ZenBlog.Persistence\ZenBlog.Persistence.csproj --startup-project Presentation\ZenBlog.API\ZenBlog.API.csproj
```

### Adim 3: API'yi calistir

```powershell
dotnet run --project Presentation\ZenBlog.API\ZenBlog.API.csproj
```

### Adim 4: Test et

Launch settings'e gore uygulama su adreslerden acilabilir:

- `http://localhost:5251`
- `https://localhost:7054`

Mevcut ornek endpoint:

- `/weatherforecast`

Ornek:

- `https://localhost:7054/weatherforecast`

## 13. Teknik Olarak Veri Akisi Nasil Olacak?

Bu sistemin hedeflenen veri akis modeli buyuk ihtimalle su:

1. Istek API'ye gelir
2. Controller istegi alir
3. Gerekirse Application katmanindaki servis/use-case cagrilir
4. O servis `IRepository` veya `IUnitOfWork` kullanir
5. Somut implementation `Persistence` katmaninda calisir
6. EF Core SQL Server ile konusur
7. Sonuc tekrar API uzerinden istemciye doner

Su an bu zincirin:

- entity
- repository
- dbcontext
- DI
- API bootstrap

parcalari hazir.

Ama controller -> service -> use-case zinciri henuz tam kurulmus degil.

## 14. Bu Yapinin Avantajlari Neler?

Bu mimarinin tercih edilme sebepleri:

- Kodun katmanlara ayrilmasi
- Sorumluluklarin netlesmesi
- Veritabani detaylarinin ust katmanlardan soyutlanmasi
- Buyudukce kodun daha rahat yonetilmesi
- Test yazmanin kolaylasmasi
- Yeni teknoloji eklemenin daha kontrollu olmasi

Ozellikle orta ve buyuk projelerde bu ayrim cok fayda saglar.

## 15. Bu Yapida Dikkat Edilmesi Gerekenler

Su anki yapida ileride dikkat edilmesi gereken noktalar:

- `GenericRepository.GetQuery()` tamamlanmali
- Nullable warning veren metotlar gozden gecirilmeli
- Entity alanlari icin validation eklenmeli
- `CreatedAt` ve `UpdatedAt` otomatik set mekanizmasi dusunulebilir
- API icin gercek endpoint'ler yazilmali
- DTO katmani eklenmeli
- Application icine service/use-case mantigi eklenmeli
- Hata yonetimi merkezi hale getirilmeli
- Authentication ve authorization eklenmeli
- Test projeleri eklenmeli

## 16. Mevcut Durumun Ozet Yorumu

Bu proje su an "tamamlanmis blog backend'i" degil.

Ama cok daha degerli bir noktada:

- dogru mimari yon secilmis
- katmanlar ayrilmis
- veri modeli kurulmus
- persistence altyapisi hazirlanmis
- API ayaga kaldirilmis

Yani bundan sonraki asama artik "iskeleti kurmak" degil, bu iskeletin icini is kurallariyla doldurmak olacak.

Kisaca:

- Mimari dogru
- Kurulum mantigi temiz
- Proje genislemeye uygun
- Ama business taraf henuz baslangic asamasinda

## 17. Bu Notu Nasil Kullanmalisin?

Projeye tekrar dondugunde bu sirayla okumak faydali olur:

1. Once solution yapisina bak
2. Sonra `Domain` entity'lerini incele
3. Sonra `Application` interface'lerini oku
4. Sonra `Persistence` icindeki `DbContext`, `Repository`, `UnitOfWork` koduna bak
5. En son `Program.cs` ve controller tarafina gec

Bu sirayla okursan proje kafanda daha net oturur.

## 18. Dogrulanan Teknik Bilgiler

Bu not hazirlanirken projede sunlar dogrudan kontrol edildi:

- Solution yapisi mevcut
- Projeler `net9.0`
- SQL Server provider kullaniliyor
- User Secrets icinde `SqlConnection` tanimli
- Ilk migration mevcut
- `dotnet build ZenBlogServer.sln` basarili

Build sirasinda gozlenen uyarilar:

- `GenericRepository.cs` icinde iki adet nullable uyari var
- Hata yok, build basarili

---

Bu not, projenin su anki halinin egitim dokumani olarak dusunulmelidir. Proje buyudukce bu dosyayi da guncelleyip ikinci bir versiyon cikarmak cok faydali olur.
