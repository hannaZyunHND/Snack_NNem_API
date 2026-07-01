# Module guide (Sanck_NNem_BE)

Tài liệu này mô tả **cấu trúc chuẩn** khi thêm **module/entity mới** vào backend `Sanck_NNem_BE`, bám sát đúng pattern hiện có: `Base` model + `IBaseRepository<>/BaseRepository<>` + controller kế thừa `BaseController<>` + đăng ký DI trong `Program.cs`.

---

## 1) Model (Entity)

- **Vị trí**: `Models/<Entity>.cs`
- **Namespace**: `Sanck_NNem_BE.Models`
- **Kế thừa**: `Base`
- **Nội dung**: chỉ cần các property nghiệp vụ.
- **Ràng buộc**: Property phải Allow Null; Không sử dụng khoá ngoại

Ví dụ:

```csharp
namespace Sanck_NNem_BE.Models
{
    public class Organization : Base
    {
        public string? Name { get; set; }
        public string? CommuneName { get; set; }
        public string? ProvinceName { get; set; }
    }
}
```

---

## 2) Repository (Generic + Custom)

Trong dự án đã có generic DI:

```csharp
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
```

Vì vậy có 2 lựa chọn:

### 2.1. CRUD cơ bản (không cần custom repository)

- Bạn **có thể không tạo** repository riêng.
- Controller sẽ inject trực tiếp `IBaseRepository<Entity>` là đủ cho CRUD và các hàm chung (ví dụ `DynamicFilterAsync`, `GetAllAsync`, `CreateAsync`, ...).

Khi nào dùng: entity đơn giản, không có logic đặc thù.

### 2.2. Có logic đặc thù (tạo custom repository theo module)

Khuyến nghị vẫn tạo để đồng bộ cấu trúc, nhất là khi sau này cần thêm hàm riêng.

- **Vị trí**: `Repositories/<Entities>/<Entity>Repository.cs`
- **Namespace**: `Sanck_NNem_BE.Repositories.<Entities>`
- **Interface**: `I<Entity>Repository : IBaseRepository<Entity>`
- **Class**: `<Entity>Repository : BaseRepository<Entity>, I<Entity>Repository`
- **Constructor inject chuẩn** (giống các repo đơn giản như `ConfigRepository`):
  - `ApplicationDbContext`
  - `UserManager<ApplicationUser>`
  - `IHttpContextAccessor`
  - `IUnitOfWork`
  - `IMemoryCache`

Template:

```csharp
using Sanck_NNem_BE.Data;
using Sanck_NNem_BE.Models;
using Sanck_NNem_BE.Repositories.Base;
using Sanck_NNem_BE.UnitOfWork;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;

namespace Sanck_NNem_BE.Repositories.<Entities>
{
    public interface I<Entity>Repository : IBaseRepository<<Entity>>
    {
        // thêm method riêng ở đây (nếu cần)
    }

    public class <Entity>Repository : BaseRepository<<Entity>>, I<Entity>Repository
    {
        public <Entity>Repository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork unitOfWork,
            IMemoryCache memoryCache)
            : base(context, userManager, httpContextAccessor, unitOfWork, memoryCache)
        {
        }
    }
}
```

Gợi ý đặt tên folder `<Entities>`:
- Thường dùng **tên số nhiều** giống các module khác: `Books`, `Tags`, `Configs`, `Organizations`, ...

---

## 3) Đăng ký DI trong `Program.cs`

Chỉ cần bước này khi bạn tạo custom repository (mục 2.2).

### 3.1. Thêm `using`

Trong đầu file `Program.cs`, thêm:

```csharp
using Sanck_NNem_BE.Repositories.<Entities>;
```

### 3.2. AddScoped mapping interface → implementation

Trong block đăng ký service:

```csharp
builder.Services.AddScoped<I<Entity>Repository, <Entity>Repository>();
```

---

## 4) Controller (API)

### 4.1. Controller chuẩn kế thừa `BaseController<TEntity>`

- **Vị trí**: `Controllers/<Entities>Controller.cs` (thường đặt tên số nhiều)
- **Namespace**: `Sanck_NNem_BE.Controllers`
- **Kế thừa**: `BaseController<Entity>`
- **Attribute**:
  - `[Route("api/[controller]")]`
  - `[ApiController]`
- **Constructor inject chuẩn** (giống `ConfigsController`):
  - `IBaseRepository<Entity> baseRepository`
  - `IConfiguration configuration`
  - `IWebHostEnvironment environment`
  - `IFileLoggerService fileLogger`

Template:

```csharp
using Sanck_NNem_BE.Models;
using Sanck_NNem_BE.Repositories.Base;
using Sanck_NNem_BE.Services;
using Microsoft.AspNetCore.Mvc;

namespace Sanck_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class <Entities>Controller : BaseController<<Entity>>
    {
        public <Entities>Controller(
            IBaseRepository<<Entity>> baseRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment,
            IFileLoggerService fileLogger)
            : base(baseRepository, configuration, environment, fileLogger)
        {
        }
    }
}
```

**Route thực tế** sẽ là: `api/<Entities>` (ví dụ `api/Organizations`).

### 4.2. Khi cần endpoint riêng

Theo pattern của `BooksController`:

- Inject thêm `I<Entity>Repository` (custom repo) và/hoặc service khác.
- Thêm action riêng với `[HttpGet] / [HttpPost]` + `[Route("...")]`.
- Nếu upload file: thêm `[Consumes("multipart/form-data")]`.

---

## 5) Migration / DB (nhắc nhanh)

Quy trình thường dùng:

- Sửa/Thêm model trong `Models/`
- Tạo migration
- Update database

Lưu ý: vì dự án có `app.Lifetime.ApplicationStarted` tự chạy `MigrateAsync()` khi có pending migrations, bạn vẫn nên đảm bảo migration đã đúng trước khi deploy.

---

## 6) Checklist nhanh (copy/paste)

- [ ] Tạo `Models/<Entity>.cs` kế thừa `Base`
- [ ] Tạo migration + update DB
- [ ] (Tuỳ chọn) Tạo `Repositories/<Entities>/<Entity>Repository.cs` nếu cần logic riêng
- [ ] (Nếu có custom repo) Đăng ký DI trong `Program.cs`:
  - [ ] `using Sanck_NNem_BE.Repositories.<Entities>;`
  - [ ] `builder.Services.AddScoped<I<Entity>Repository, <Entity>Repository>();`
- [ ] Tạo `Controllers/<Entities>Controller.cs` kế thừa `BaseController<Entity>`
- [ ] Chạy lại project và kiểm tra Swagger gọi `api/<Entities>`

---

## 7) Template “siêu nhanh” (đổi tên là xong)

Bạn có thể dùng 4 “từ khoá” để thay thế:

- `<Entity>`: tên entity số ít (vd: `Organization`)
- `<Entities>`: tên controller/folder số nhiều (vd: `Organizations`)
- `<EntitiesNamespace>`: namespace repo (vd: `Organizations`)

Gợi ý:
- Folder repo: `Repositories/<EntitiesNamespace>/`
- File repo: `Repositories/<EntitiesNamespace>/<Entity>Repository.cs`
- File controller: `Controllers/<Entities>Controller.cs`

