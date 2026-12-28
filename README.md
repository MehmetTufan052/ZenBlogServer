# ZenBlogServer

**ZenBlogServer**, modern yazılım mimarisi prensipleriyle geliştirilmiş **ZenBlog** full-stack blog platformunun **.NET 9** tabanlı backend API projesidir.

> Frontend projesi için: [ZenBlogClient](<ZenBlogClient-Repo-URL>)

---

## 🧱 Mimari ve Klasör Yapısı

Proje, bağımlılıkların dıştan içe doğru aktığı **Clean / Onion Architecture** yaklaşımıyla katmanlandırılmıştır:

```text
ZenBlogServer/
├── Core/
│   ├── ZenBlog.Domain          # Entity'ler (BaseEntity, Blog, Category, Comment, SubComment, AppUser vb.)
│   └── ZenBlog.Application     # CQRS (MediatR), Handler'lar, Minimal API Endpoint'leri, AutoMapper, FluentValidation, Behaviors
├── Infrastructure/
│   ├── ZenBlog.Persistence     # EF Core 9, AppDbContext, Generic Repository, UnitOfWork, AuditDbContextInterceptor, JwtService
│   └── ZenBlog.Infrastructure  # Altyapı servisleri
└── Presentation/
    └── ZenBlog.API             # Program.cs, EndpointRegistrations, CustomExceptionHandlingMiddleware, Scalar/OpenAPI
```

---

## 🛠️ Kullanılan Teknolojiler ve Desenler

- **.NET 9** & **ASP.NET Core Minimal API**
- **Clean / Onion Architecture**
- **CQRS & MediatR**
- **FluentValidation** & MediatR `ValidationBehavior` pipeline'ı
- **AutoMapper**
- **Entity Framework Core 9** & **SQL Server** (`LazyLoadingProxies`)
- **Generic Repository Pattern** & **Unit of Work**
- **SaveChangesInterceptor (`AuditDbContextInterceptor`)** ile `CreatedAt` / `UpdatedAt` otomatik takibi
- **Custom Exception Handling Middleware** & `BaseResult` standart yanıt yapısı
- **ASP.NET Core Identity** & **JWT Bearer Authentication**
- **OpenAPI & Scalar** (`Scalar.AspNetCore`) ile interaktif API dokümantasyonu

---

## 📦 Modüller

- **Blogs:** Blog CRUD, son 5 blog sorgusu, kategoriye göre blog listeleme
- **Categories:** Kategori yönetimi
- **Comments & SubComments:** Yorum ve hiyerarşik alt yorum yönetimi
- **Messages:** İletişim mesajları, okunmuş / okunmamış mesaj filtreleme
- **Abouts & TeamMembers:** Hakkımızda ve ekip üyeleri yönetimi
- **ContactInfos & Socials:** Dinamik iletişim bilgileri ve sosyal medya bağlantıları
- **Users:** Kullanıcı kaydı ve JWT tabanlı giriş (Authentication)

---

