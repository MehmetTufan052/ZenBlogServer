# Minimal API ve Endpoint Registration Ders Notu

Bu not, `ZenBlogServer` projesinde `API` katmaninda kurulan `Minimal API`, `Endpoint Registration`, `MapGroup`, `CategoryEndpoints` ve `IMediator` kullanimini tekrar etmek icin hazirlandi.

Ozellikle su yapilar anlatilir:

- `app.MapGroup("/api").RegisterEndpoints();`
- `EndpointRegistrations`
- `CategoryEndpoints`
- `MapGroup`
- `MapGet`
- endpoint icinde `IMediator` kullanimi
- `Results.Ok(...)` ve `Results.BadRequest(...)`

## 1. Bu Yapi Neden Kuruldu?

API katmaninda klasik yontemlerden biri controller yazmaktir.

Yani su tarz yapilar:

- `CategoriesController`
- `BlogsController`
- `MessagesController`

Ama bu projede buna alternatif olarak `Minimal API` yaklasimi kullanilmaya baslanmis.

Bu yaklasimda `[ApiController]` ve action metotlari yazmak yerine endpoint'ler dogrudan kodla tanimlanir.

Yani controller sinifi yerine dogrudan route tanimi yapilir.

Bu yaklasimin amaci:

- daha sade endpoint tanimi yapmak
- gereksiz controller kalabaligini azaltmak
- endpoint'leri entity bazli ayri dosyalarda toplamak
- yine de duzenli bir yapiyi korumak

## 2. `app.MapGroup("/api").RegisterEndpoints();` Ne Yapiyor?

Bu satir cok kritik bir noktadir.

Mantik su:

```csharp
app.MapGroup(prefix: "/api")
   .RegisterEndpoints();
```

Burada iki sey ayni anda yapiliyor:

### 1. `MapGroup("/api")`

Bu kisim tum endpoint'ler icin ortak bir ana route alani aciyor.

Yani artik bu grubun altina baglanacak endpoint'ler `/api` ile baslayacak.

Ornek:

- `/api/categories`
- `/api/blogs`
- `/api/messages`

### 2. `RegisterEndpoints()`

Bu kisim da toplu endpoint kaydini calistiriyor.

Yani "git, bu projede tanimladigim tum endpoint dosyalarini bu route grubuna bagla" demis oluyorsun.

Kisaca:

- `MapGroup("/api")` = ana route koridoru
- `RegisterEndpoints()` = bu koridora baglanacak endpoint'leri topluca ekleyen sistem

## 3. `EndpointRegistrations` Sinifi Nedir?

Dosya:
`Presentation/ZenBlog.API/Endpoints/Registration/EndpointRegistrations.cs`

Bu sinif bir merkez toplama noktasi gibidir.

Icerisinde genelde su mantik olur:

```csharp
public static class EndpointRegistrations
{
    public static void RegisterEndpoints(this IEndpointRouteBuilder app)
    {
        app.RegisterCategoryEndpoints();
    }
}
```

Buradaki temel amac:

- butun endpoint dosyalarini tek tek `Program.cs` icine yazmamak
- endpoint kayitlarini merkezden yonetmek

Ileride buraya su satirlar eklenebilir:

- `app.RegisterBlogEndpoints();`
- `app.RegisterContactInfoEndpoints();`
- `app.RegisterMessageEndpoints();`
- `app.RegisterSocialEndpoints();`

Yani bu sinifin gorevi sunudur:

"Tum endpoint modullerini tek noktadan uygulamaya bagla."

## 4. `CategoryEndpoints` Sinifi Nedir?

Dosya:
`Presentation/ZenBlog.API/Endpoints/CategoryEndpoints.cs`

Bu sinif sadece `Category` entity'sine ait endpoint'leri tutar.

Yani category ile ilgili tum HTTP tanimlari burada toplanir.

Bu cok duzenli bir yaklasimdir cunku:

- category endpoint'leri bir dosyada kalir
- blog endpoint'leri ayri dosyada kalir
- message endpoint'leri ayri dosyada kalir

Boylece controller'larin daiginikligi yerine endpoint bazli ama moduler bir yapi kurulur.

## 5. `RegisterCategoryEndpoints(this IEndpointRouteBuilder app)` Neden Boyle Yaziliyor?

Bu yapi bir extension method'dur.

Ornek mantik:

```csharp
public static void RegisterCategoryEndpoints(this IEndpointRouteBuilder app)
```

Buradaki `this IEndpointRouteBuilder app` ifadesi sayesinde bu metot su sekilde cagrilabilir:

```csharp
app.RegisterCategoryEndpoints();
```

Bu da kodu daha okunabilir hale getirir.

Yani `IEndpointRouteBuilder`, endpoint mapleme yapisinin temel arabirimidir.

Bu arabirim uzerinden:

- `MapGroup`
- `MapGet`
- `MapPost`
- `MapPut`
- `MapDelete`

gibi islemler yapilabilir.

## 6. `var categories = app.MapGroup("/categories").WithTags("Categories");` Ne Demek?

Bu satir category endpoint'leri icin ortak bir alt grup olusturur.

Yani burada `Category` alanina ait bir route grubu acilir.

Mantik sunudur:

```csharp
var categories = app.MapGroup("/categories").WithTags("Categories");
```

Buradaki parcalar:

### `MapGroup("/categories")`

Bu, category endpoint'lerinin ortak prefix'ini belirler.

Yani bu grubun altindaki endpoint'ler `/categories` ile baslar.

Ama sen bunun ustunde `Program.cs` icinde `/api` grubunu da actigin icin gercek final route su olur:

`/api/categories`

### `WithTags("Categories")`

Bu kisim genelde Swagger/OpenAPI dokumantasyonunda endpoint'leri gruplamak icin kullanilir.

Yani Swagger ekraninda bu endpoint `Categories` basligi altinda gorunur.

Bu da dokumantasyonu daha duzenli yapar.

## 7. `categories.MapGet("", async (IMediator _mediator) => ...)` Ne Yapiyor?

Bu satir category grubuna bir `GET` endpoint bagliyor.

Ornek mantik:

```csharp
categories.MapGet("", async (IMediator _mediator) =>
{
    var response = await _mediator.Send(new GetCategoryQuery());
    return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
});
```

Buradaki parcalar:

### `MapGet("", ...)`

Bu ifade su anlama gelir:

"Bu route grubunun kokune bir GET endpoint ekle."

Route grubu `/api/categories` oldugu icin, `""` yani bos alt yol kullanildiginda final endpoint su olur:

`GET /api/categories`

## 8. Endpoint Icindeki `IMediator` Nasil Geliyor?

Buradaki su ifade onemlidir:

```csharp
async (IMediator _mediator) =>
```

Minimal API'de delegate parametresine yazilan bazi tipler dependency injection uzerinden otomatik alinir.

Yani burada constructor yazmadan `IMediator` sistem tarafindan enjekte edilir.

Bu, controller'daki constructor injection mantiginin daha sade bir versiyonu gibidir.

Yani endpoint icinde sunu diyebiliyorsun:

"Bana `IMediator` ver, ben bu istegi handler'a gonderecegim."

## 9. `_mediator.Send(new GetCategoryQuery())` Ne Yapiyor?

Bu kisim, daha once konustugumuz `MediatR` akisinin gercek kullanimidir.

Burada endpoint dogrudan repository'ye gitmiyor.
Dogrudan handler'i da cagirmiyor.

Bunun yerine:

- `GetCategoryQuery` olusturuluyor
- `IMediator.Send(...)` ile gonderiliyor
- MediatR bunu uygun handler'a yonlendiriyor

Yani akis su:

`Endpoint -> MediatR -> Handler -> Repository -> Mapping -> BaseResult`

Bu da presentation katmaninin temiz kalmasini saglar.

Endpoint sadece istegi gonderir.
Icin detayini handler bilir.

## 10. `Results.Ok(response)` ve `Results.BadRequest(response)` Neden Kullaniliyor?

Handler'dan gelen sonuc `BaseResult` tipindedir.

Bu sonuc icinde:

- veri
- hata bilgisi
- basari durumu

bulunabilir.

Endpoint bunu HTTP cevabina cevirir.

Ornek:

```csharp
return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
```

Buradaki mantik:

- islem basariliysa `200 OK`
- islem basarisizsa `400 Bad Request`

Yani `BaseResult` uygulama katmaninin sonuc formatidir.
`Results.Ok` ve `Results.BadRequest` ise bunu HTTP formatina cevirir.

Bu cok onemlidir cunku:

- Application katmani kendi ic mantigina gore sonuc uretir
- API katmani bunu web dunyasina uygun HTTP cevabina donusturur

## 11. Route Birlesimi Nasil Olusuyor?

Buradaki yapiyi route olarak zincirleyelim:

### 1. `Program.cs`

```csharp
app.MapGroup("/api").RegisterEndpoints();
```

Ana prefix:

`/api`

### 2. `CategoryEndpoints`

```csharp
var categories = app.MapGroup("/categories")
```

Alt prefix:

`/categories`

### 3. `MapGet("")`

Bos alt yol:

`""`

### Final Endpoint

`GET /api/categories`

Yani endpoint'in son hali bu uc parcadan olusur.

## 12. Bu Yapi Neden Faydalidir?

Bu yapi birkac konuda ciddi fayda saglar:

- `Program.cs` temiz kalir
- endpoint'ler entity bazli ayrilir
- controller kalabaligi azalir
- ortak route gruplari kolayca yonetilir
- Swagger dokumantasyonu daha duzenli olur
- MediatR ile use-case mantigi presentation katmanindan ayrilir

Yani bu sadece kisa kod yazmak icin degil, duzenli API tasarlamak icin de kullanisli bir yaklasimdir.

## 13. Kafada Tek Cumlelik Ozet

`app.MapGroup("/api").RegisterEndpoints();` yapisi, tum minimal API endpoint'lerini ortak bir `/api` prefix'i altinda toplar.

`EndpointRegistrations` bu endpoint dosyalarini merkezden kaydeder.
`CategoryEndpoints` ise sadece category'ye ait route'lari tanimlar.

Endpoint icindeki `IMediator` ile istek handler'a gonderilir, gelen sonuc da `Results.Ok(...)` veya `Results.BadRequest(...)` ile HTTP cevabina donusturulur.

## 14. Ezberlik Kisa Ozet

- `MapGroup("/api")` = tum API endpoint'leri icin ana grup
- `RegisterEndpoints()` = tum endpoint modullerini topluca baglar
- `CategoryEndpoints` = category'ye ait endpoint dosyasi
- `MapGroup("/categories")` = category alaninin route grubu
- `MapGet("")` = `GET /api/categories`
- `IMediator` = endpoint'ten handler'a istegi tasiyan aracilik yapisi
- `Results.Ok(...)` = basarili HTTP cevabi
- `Results.BadRequest(...)` = hatali HTTP cevabi

## 15. Son Yorum

Bu yapiyi ilk gorunce controller'siz oldugu icin farkli gelebilir.
Ama mantik oturdugunda aslinda oldukca temizdir:

- route'lar duzenli
- endpoint'ler moduler
- `Program.cs` sade
- business akis handler'da
- API katmani sadece istegi alip uygun cevabi donduruyor

Bu mantik oturdugunda blog, social, message ve contact info endpoint'lerini de ayni duzenle yazmak kolaylasir.
