# Application Extensions ve AddApplication Ders Notu

Bu not, `ZenBlogServer` projesinde `Application` katmani icin yazilan `Extensions`, `ServiceRegistrations` ve `AddApplication()` yapisinin mantigini tekrar etmek icin hazirlandi.

Ozellikle su konulara odaklanir:

- neden `AddApplication()` yazilir
- neden `IServiceCollection` extension method kullanilir
- neden `Program.cs` sade tutulmak istenir
- `AddAutoMapper(...)` neden burada yer alir
- `Assembly.GetExecutingAssembly()` ile `typeof(...).Assembly` farki nedir

## 1. Neden `AddApplication()` Yaziyoruz?

`Program.cs` dosyasi, uygulamanin baslangic noktasi oldugu icin zamanla cok fazla servis kaydi ile dolabilir.

Ornek olarak su yapilar tek tek `Program.cs` icine yazilabilir:

- `AddAutoMapper(...)`
- `AddMediatR(...)`
- `AddValidatorsFromAssembly(...)`
- `AddDbContext(...)`
- `AddScoped(...)`

Ama proje buyudukce bu goruntu karmasik hale gelir.

Bu yuzden temiz bir yaklasim olarak her katman kendi servis kaydini kendi icinde toplar.

Yani mantik su olur:

- `Application` katmani kendi servislerini bilir
- `Persistence` katmani kendi servislerini bilir
- `Program.cs` sadece bu katmanlari cagirir

Boylece `Program.cs` su hale gelir:

```csharp
builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);
```

Bu yapi daha sade, daha okunabilir ve daha bakim dostudur.

## 2. `AddApplication()` Ne Is Yapiyor?

Bu metot, `Application` katmanina ait dependency injection kayitlarini tek yerde toplar.

Yani bu metodun anlami sudur:

"Application katmaninin calismasi icin gerekli servisleri burada register et."

Ornegin burada su servisler bulunabilir:

- AutoMapper
- MediatR
- FluentValidation
- pipeline behavior yapilari

Yani `AddApplication()` bir is mantigi sinifi degil, bir servis kayit toplama noktasidir.

## 3. Neden `static class` Kullaniyoruz?

Genelde yapi su sekilde olur:

```csharp
public static class ServiceRegistrations
{
    public static void AddApplication(this IServiceCollection services)
    {
    }
}
```

Burada `ServiceRegistrations` sinifinin `static` olma sebebi, bu siniftan nesne uretilmeyecek olmasidir.

Bu sinifin gorevi:

- yardimci bir metot barindirmak
- servis kayitlarini tek yerde toplamak

Yani bu sinif, "arac sinif" gibi dusunulebilir.

## 4. Neden `this IServiceCollection services` Yaziyoruz?

Buradaki en onemli konu extension method mantigidir.

Su yapi:

```csharp
public static void AddApplication(this IServiceCollection services)
```

`IServiceCollection` icin bir extension method yazar.

Bu sayede metodu su sekilde kullanabiliriz:

```csharp
builder.Services.AddApplication();
```

Eger `this` ile extension yazmasaydik, metodu daha klasik sekilde cagirmamiz gerekirdi.

Ama extension method sayesinde daha dogal ve okunabilir bir kullanim ortaya cikar.

Yani mantik sunudur:

- `builder.Services` bir `IServiceCollection` nesnesidir
- sen ona yeni bir davraniş ekliyorsun
- bu davranis da `AddApplication()` oluyor

## 5. Neden `Program.cs` Icine Yazmak Yerine Buraya Tasiyoruz?

Buradaki temel amac, baslangic dosyasini sade tutmaktir.

`Program.cs` icinde tum detaylar yer aldiginda:

- okunabilirlik azalir
- hangi katmanin ne ekledigi karisir
- yeni servis eklemek zorlasir
- bakim maliyeti artar

Ama servis kayitlari katman bazli ayrildiginda:

- `Application` kendi isini bilir
- `Persistence` kendi isini bilir
- `Program.cs` sadece orkestrasyon yapar

Burada `Program.cs` detay bilen yer degil, sadece sistemi ayaga kaldiran yer haline gelir.

Bu da katmanli mimariyle uyumludur.

## 6. Neden `AddAutoMapper(...)` Application Katmaninda?

Bu cok mantikli bir tercihtir.

Cunku senin `CategoryMappingProfile` gibi mapping profillerin `Application` katmaninda bulunuyor.

Yani AutoMapper'a soyle diyorsun:

"Git, bu katmandaki mapping profile siniflarini bul ve sisteme ekle."

Bu yuzden `AddAutoMapper(...)` kaydini `AddApplication()` icinde yapmak mantiklidir.

Cunku mapping konusu bu projede `Application` katmaninin sorumlulugu altinda yer aliyor.

## 7. `services.AddAutoMapper(Assembly.GetExecutingAssembly())` Ne Demek?

Bu yapi sunu soyler:

"Su anda calisan assembly icindeki AutoMapper profile siniflarini tara."

Eger bu kod `ZenBlog.Application` icindeki `ServiceRegistrations` sinifinda yaziliyorsa, cogu durumda `ZenBlog.Application` assembly'si taranir.

Bu durumda `CategoryMappingProfile` gibi siniflar bulunabilir.

Yani senin yazdigin kullanim mantik olarak dogrudur ve bu projede buyuk ihtimalle calisir.

## 8. `typeof(ServiceRegistrations).Assembly` Ile Farki Nedir?

Alternatif olarak su kullanim da vardir:

```csharp
services.AddAutoMapper(typeof(ServiceRegistrations).Assembly);
```

Bu ifade daha acik bir niyet tasir.

Burada sistem su mesaji alir:

"Git, `ServiceRegistrations` sinifinin bulundugu assembly'yi tara."

Bu yaklasim genelde daha okunabilir kabul edilir.

Cunku kodu okuyan kisi direkt hangi assembly'nin tarandigini daha rahat anlar.

## 9. Hangisi Daha Iyi?

Senin senaryonda su iki kullanim da ayni sonucu verebilir:

```csharp
services.AddAutoMapper(Assembly.GetExecutingAssembly());
```

ve

```csharp
services.AddAutoMapper(typeof(ServiceRegistrations).Assembly);
```

Cunku ikisi de muhtemelen `ZenBlog.Application` assembly'sine isaret eder.

Ama pratikte bircok kisi ikinci kullanimı daha guvenli ve daha acik bulur.

Sebebi:

- niyeti daha nettir
- hangi assembly'nin tarandigi daha belirgindir
- okuyan kisi daha az kafa karisikligi yasar

Yani sonuc olarak:

- `GetExecutingAssembly()` yanlis degil
- `typeof(ServiceRegistrations).Assembly` daha acik bir ifade olabilir

## 10. Bu Yapinin Category Feature Ile Baglantisi Nedir?

Sen `Categories` feature'inda bir `CategoryMappingProfile` yazdin.

Bu profile'in calisabilmesi icin AutoMapper'in bunu bulmasi gerekir.

Iste `AddApplication()` icindeki `AddAutoMapper(...)` kaydi bu noktada devreye girer.

Yani akista su olur:

1. uygulama ayaga kalkar
2. `Program.cs`, `AddApplication()` metodunu cagirir
3. `AddApplication()` icinde AutoMapper register edilir
4. `Application` assembly'sindeki profile'lar taranir
5. `CategoryMappingProfile` bulunur
6. handler icinde `_mapper` kullanildiginda mapping calisir

Bu yuzden bu extension yapisi sadece duzen icin degil, ayni zamanda feature'larin saglikli calismasi icin de onemlidir.

## 11. Kafada Tek Cumlelik Ozet

`AddApplication()` metodu, `Application` katmanina ait servis kayitlarini tek yerde toplayip `Program.cs` dosyasini sade tutmak icin yazilir.

AutoMapper kaydi da burada yapilir cunku mapping profile siniflari bu katmanda bulunur.

`Assembly.GetExecutingAssembly()` kullanimi calisabilir; ancak `typeof(ServiceRegistrations).Assembly` kullanimi hangi assembly'nin tarandigini daha acik gosterdigi icin daha okunabilir bir tercihtir.

## 12. Ezberlik Kisa Ozet

- `AddApplication()` = Application katmaninin servis kayit noktasi
- `static class` = nesne uretmeden yardimci metot tutmak icin
- `this IServiceCollection` = extension method yazip `builder.Services.AddApplication()` diyebilmek icin
- `Program.cs` = detay degil, orkestrasyon noktasi
- `AddAutoMapper(...)` = mapping profile siniflarini sisteme tanitmak icin
- `Assembly.GetExecutingAssembly()` = calisan assembly'yi alir
- `typeof(ServiceRegistrations).Assembly` = belirtilen sinifin bulundugu assembly'yi alir

## 13. Son Yorum

Bu yapiyi ogrenirken asil mantik su olmali:

Sen sadece kodu kisaltmiyorsun.
Aslinda katman sorumluluklarini da daha duzgun ayiriyorsun.

Yani bu islem sadece goruntu temizligi degil.
Ayni zamanda mimari duzen kurma isidir.
