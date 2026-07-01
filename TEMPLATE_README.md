# Project Template - Generic Repository + SSO

Template ASP.NET Core với:
- **Generic Repository** (`IBaseRepository<T>`, `BaseRepository<T>`)
- **SYS_Config** (model + repository)
- **ApplicationUser** (Identity)
- **Base** model (audit fields)
- **SSOController** (login Keycloak/JWT)
- **SSOUserController** (đăng ký user Keycloak)
- **BaseController** (CRUD generic cho entity kế thừa `Base`)
- **HomeController** (MVC mặc định)

## Khi bắt đầu dự án mới từ template

1. **Migration sạch (khuyến nghị)**  
   Xóa toàn bộ file trong thư mục `Migrations`, sau đó:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   Database sẽ chỉ có bảng Identity (AspNet*) + bảng `SYS_Configs`.

2. **Thêm entity mới**  
   - Tạo model kế thừa `Base` trong `Models/`
   - Thêm `DbSet<YourEntity>` vào `ApplicationDbContext`
   - (Tùy chọn) Tạo repository trong `Repositories/` kế thừa `BaseRepository<YourEntity>`
   - Đăng ký trong `Program.cs`:  
     `builder.Services.AddScoped(typeof(IBaseRepository<YourEntity>), typeof(BaseRepository<YourEntity>));`
   - Controller có thể kế thừa `BaseController<YourEntity>` để có sẵn CRUD API.

3. **Cấu hình**  
   Cập nhật `appsettings.json`: connection string, Jwt, Keycloak (nếu dùng SSO).
