# Category Feature ve MediatR Ders Notu

Bu not, `ZenBlogServer` projesinde `Application/Features/Categories` altinda kurulan yapinin mantigini tekrar etmek ve calisma sirasinda kafada netlestirmek icin hazirlandi.

Anlatim, projedeki mevcut yapinin uzerinden yapilmistir. Ozellikle su parcalara odaklanir:

- `GetCategoryQuery`
- `GetCategoryQueryResult`
- `BaseResult`
- `GetCategoryQueryHandler`
- `MediatR`

## 1. Bu Feature'da Ne Yapilmaya Calisiliyor?

Bu feature'in amaci, `Category` tablosundaki verileri API tarafindan istemek ve duzenli bir yapi ile geri donmektir.

Klasik mantikla sadece "kategorileri getir" islemi var gibi gorunur. Ama `Clean Architecture` mantiginda bu islem birkac parcaya bolunur:

- istek modeli
- istegi isleyen sinif
- disariya donecek sonuc modeli
- sonucu standart hale getiren genel bir sarmal yapisi

Bu sayede kod daha okunabilir, daha duzenli ve buyudukce daha yonetilebilir hale gelir.

## 2. `GetCategoryQuery` Nedir?

Dosya:
`Core/ZenBlog.Application/Features/Categories/Queries/GetCategoryQuery.cs`

Bu sinif bir `request`, yani bir istek modelidir.

Buradaki mantik sunudur:

"Sistemden kategori listesini istiyorum."

Bu sinifin gorevi veriyi cekmek degildir.
Bu sinifin gorevi sonucu uretmek de degildir.

Sadece hangi islemin istendigini temsil eder.

Yani `GetCategoryQuery` sinifini soyle dusunebiliriz:

- controller tarafindan gonderilen talep
- MediatR tarafina verilen komut benzeri bir istek nesnesi
- "bana kategori listesini getir" demenin sinif hali

Kisaca:

- `Query` = ne istiyorum?

## 3. `GetCategoryQueryResult` Nedir?

Dosya:
`Core/ZenBlog.Application/Features/Categories/Results/GetCategoryQueryResult.cs`

Bu sinif, disariya donecek veri modelidir.

Yani veritabaninda `Category` entity'si vardir, ama biz her zaman entity'nin tamamini disariya vermek istemeyiz.

Bunun yerine su soruyu sorariz:

"Kullaniciya veya API cevabina hangi alanlar donsun?"

Iste bu sorunun cevabi `GetCategoryQueryResult` icinde tanimlanir.

Bu projede su an burada `CategoryName` alani bulunuyor.

Demek ki sistem su an kategori donerken en azindan bu alani gostermeyi hedefliyor.

Bu sinifi DTO'ya benzetebilirsin.
Tam olarak DTO mantigina cok yakindir.

Kisaca:

- `Result` = bana donecek veri nasil gorunecek?

## 4. `BaseResult` Nedir?

Dosya:
`Core/ZenBlog.Application/Base/BaseResult.cs`

`BaseResult`, donen veriyi dogrudan cikarmak yerine onu bir standart icine alan genel bir yapidir.

Buradaki mantik sunudur:

- veri varsa `Data` icinde gelsin
- hata varsa `Errors` icinde gelsin
- her handler farkli farkli response yazmasin
- tum sistem ortak bir sonuc yapisi kullansin

Bu yapida su mantik vardir:

- `Success(data)` -> islem basariliysa veri doner
- `Fail(error)` -> islem hataliysa hata mesaji doner
- `NotFound(message)` -> veri bulunamazsa uygun hata doner

Yani `BaseResult`, sadece veri tasimaz.
Ayni zamanda islemin durumunu da tasir.

Bu cok onemli cunku API tarafinda sadece veri degil, verinin nasil geldigi de onemlidir.

Kisaca:

- `BaseResult` = bu islem basarili mi, hatali mi, veriyle birlikte nasil donecek?

## 5. Neden `BaseResult<List<GetCategoryQueryResult>>` Kullaniliyor?

Buradaki generic yapiyi parcalayalim:

- `GetCategoryQueryResult` -> tek bir kategorinin disariya donecek hali
- `List<GetCategoryQueryResult>` -> birden fazla kategorinin listesi
- `BaseResult<List<GetCategoryQueryResult>>` -> kategori listesi + basari/hata bilgisi

Yani burada aslinda su deniyor:

"Ben sana kategori listesini donecegim. Ama bu listeyi sade halde degil, standart bir sonuc zarfi icinde donecegim."

Bu yapi sayesinde controller veya API consumer su bilgileri tek yapida alabilir:

- veri geldi mi?
- hata var mi?
- hata varsa mesaji ne?
- islem basariliysa donecek liste ne?

## 6. `GetCategoryQueryHandler` Nedir?

Dosya:
`Core/ZenBlog.Application/Features/Categories/Handlers/GetCategoryQueryHandler.cs`

Bu sinif, `GetCategoryQuery` istegini isleyen siniftir.

Yani burada artik "talep edildi" asamasindan "islem yapildi" asamasina gecilir.

Handler'in gorevi sunlardir:

- query'yi almak
- repository uzerinden veriyi cekmek
- entity verisini result modeline cevirmek
- sonucu `BaseResult` ile sarmak

Bu projedeki mantik sirasi su:

1. `_repository.GetAllAsync()` ile kategoriler alinir
2. `_mapper.Map<List<GetCategoryQueryResult>>(categories)` ile map edilir
3. `BaseResult<List<GetCategoryQueryResult>>.Success(response)` ile basarili sonuc donulur

Burada handler, bir bakima servis mantigi gibi calisir.
Ama controller handler'i dogrudan cagirmaz.
Arada `MediatR` vardir.

Kisaca:

- `Handler` = bu istegi alip gercekten kim isliyor?

## 7. `MediatR` Tam Olarak Nedir?

Burasi en cok karisan kisimdir.

`MediatR`, DTO degildir.
`MediatR`, result sinifi degildir.
`MediatR`, repository de degildir.

`MediatR`, bir aracilik kutuphanesidir.

En sade mantikla gorevi sudur:

- controller'dan gelen request'i alir
- bu request'i hangi handler isliyorsa onu bulur
- request'i dogru handler'a yonlendirir
- handler'dan gelen sonucu geri tasir

Yani `MediatR` veri tutmaz.
Veriyi organize eder.

Su benzetme yardimci olur:

- `Query` = mektup
- `MediatR` = postaci
- `Handler` = mektubu acip isi yapan kisi
- `Result` = geri donen cevap

Bu yuzden `MediatR` bir DTO gibi dusunulmemelidir.

Daha dogru ifade sunudur:

`MediatR`, request ile handler arasinda calisan yonlendirme ve aracilik mekanizmasidir.

## 8. Controller Ile Baglantisi Nasil Kuruluyor?

Presentation katmaninda, yani API tarafindaki controller, normalde repository veya service'i direkt cagirabilir.

Ama `MediatR` kullanildiginda controller su mantikla calisir:

- istegi alir
- ilgili `Query` veya `Command` nesnesini olusturur
- `_mediator.Send(...)` ile gonderir
- gelen sonucu doner

Yani controller isin detayini bilmez.

Sunlari bilmesine gerek kalmaz:

- veri hangi tablodan geldi?
- repository nasil calisti?
- map islemi nasil yapildi?
- success veya fail nasil olustu?

Bunlarin hepsi handler tarafinda kalir.

Bu da controller'i daha temiz tutar.

## 9. MediatR Olmadan ve MediatR Ile Fark Nedir?

### MediatR olmadan

Akis genelde soyle olur:

`Controller -> Service -> Repository -> Database`

Controller hangi servisi cagiracagini bilir.

### MediatR ile

Akis daha cok soyle olur:

`Controller -> MediatR -> Handler -> Repository -> Database`

Controller bu kez hangi handler oldugunu bilmez.
Sadece hangi request'i gonderdigini bilir.

Bu da bagimliligi azaltir.

## 10. Bu Feature'da Su An Eksik veya Havada Kalan Noktalar Neler?

Projeyi okudugumuzda su noktalar dikkat cekiyor:

### 1. MediatR paketi projede var, ama tam baglanti henuz gorunmuyor

`ZenBlog.Application.csproj` icinde `MediatR` paketi ekli.

Ama `Program.cs` icinde MediatR handler registration kismi henuz gorunmuyor.

Yani fikir olarak kullanim baslamis, ama sistem tarafinda tam tanitma islemi eksik olabilir.

### 2. AutoMapper registration da ayrica gerekir

`CategoryMappingProfile` yazilmis.
Ama bunun calisabilmesi icin AutoMapper'in da servis olarak eklenmesi gerekir.

### 3. Controller tarafinda bu query'yi cagiracak endpoint henuz yok

Su an `Category` icin API controller akisi henuz tamamlanmamis olabilir.

Yani `Application` katmaninda feature baslamis, ama `Presentation` katmaninda henuz son kullanima baglanmamis olabilir.

### 4. `Commands` ve `Validators` klasorleri bos

Bu kotu bir sey degil.
Sadece su an once listeleme/query tarafinin yazildigini gosterir.

Daha sonra:

- `CreateCategoryCommand`
- `UpdateCategoryCommand`
- `DeleteCategoryCommand`
- FluentValidation validator siniflari

gibi yapilar gelebilir.

## 11. Bu Yapinin Kafada Tek Cumlede Ozeti

Bu feature'da sistemin mantigi sunudur:

Controller, kategori listesini istemek icin `GetCategoryQuery` gonderir.
`MediatR` bu istegi uygun handler'a yonlendirir.
Handler repository'den kategorileri ceker.
Gelen entity verilerini `GetCategoryQueryResult` tipine map eder.
Sonra bu sonucu `BaseResult` ile sarip basari veya hata durumu ile birlikte geri dondurur.

## 12. Ezberlik Kisa Ozet

Bu bolumu hizli tekrar icin kullan:

- `Query` = ne istiyorum?
- `Handler` = bu istegi kim isliyor?
- `Result` = bana donecek veri nasil gorunecek?
- `BaseResult` = bu veri basarili mi, hatali mi, hangi formatta donecek?
- `MediatR` = controller ile handler arasinda istegi tasiyan aracilik yapisi

## 13. Son Yorum

Eger bu yapi ilk kez ogreniliyorsa en normal kafa karisikligi sunlardir:

- `MediatR` ile DTO'yu karistirmak
- `Query` ile `Result` gorevini ayni sanmak
- `Handler` ile `Service` arasindaki benzerlikten dolayi ikisini ayni sey zannetmek

Ama mantik ayrimi net oldugunda konu kolaylasir:

- `MediatR` yonlendirir
- `Handler` isi yapar
- `Repository` veriyi ceker
- `Result` disariya verilecek sekli belirler
- `BaseResult` bu sonucun standart zarfidir

Bu ayrim oturdugunda diger feature'lari yazmak cok daha kolay olur.
