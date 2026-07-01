# WEB CODE GUIDE - Snack_NNem_BE (API phục vụ giao diện website)

Tài liệu này định nghĩa quy chuẩn cho **lớp API dành cho website công khai** (frontend khách truy cập), tách biệt với CMS quản trị. Agent AI và developer có thể dựa vào đây để thêm endpoint WEB mới thống nhất.

## 0) Mối quan hệ với `code_guide.md`

- Quy tắc chung về **Repository** (`GetQueryable()`, soft delete, pattern translator, enum, v.v.) vẫn áp dụng như trong [`code_guide.md`](./code_guide.md).
- **WEB** chỉ thêm quy ước về **namespace thư mục**, **tên controller**, **DTO**, **đăng ký DI** và **hợp đồng API** cho kênh public.

## 1) Phạm vi và mục tiêu

- Endpoint WEB phục vụ: hiển thị nội dung, cấu hình theo ngôn ngữ, catalog, giỏ hàng/đơn (khi triển khai), v.v.
- Không trộn logic “chỉ dành cho CMS” (upload multipart, CRUD admin) vào service WEB trừ khi có nghiệp vụ thật sự dùng chung (khi đó tách interface rõ ràng).
- Ưu tiên: **Controller mỏng → Service WEB gom nghiệp vụ → Repository** (reuse repository đã có).

## 2) Cấu trúc thư mục chuẩn (WEB)

| Thành phần | Vị trí | Ghi chú |
|------------|--------|---------|
| Service interface + implementation | `Services/WEB/` | Một file có thể chứa `I...Service` + class implement cùng file (theo style hiện tại). |
| DTO request/response | `DTOs/WEB/` | Request kế thừa `RequestBaseDTO` khi cần `languagePrefix` / phân trang chung. |
| Controller | `Controllers/` | Tên class có **tiền tố `WEB__`** để phân biệt với controller CMS. |

**Đặt tên service (khuyến nghị):**

- Theo nhóm nghiệp vụ: `WebsiteCommonService`, `WebsiteProductCatalogService`, …
- Interface: `IWebsiteCommonService`, …

## 3) Quy ước Controller WEB (`WEB__` prefix)

- **Bắt buộc:** class controller phục vụ giao diện website đặt tên `WEB__<TênGợiNhớ>Controller`.
- **Quy hoạch theo trang (khuyến nghị):** gom các endpoint cùng một màn hình / route FE vào một controller, ví dụ `WEB__PageHomeController` cho trang chủ, sau này có thể thêm `WEB__PageProductController`, … — **service** vẫn tách theo chức năng (`MenuService`, `WebsiteCommonService`, …), controller chỉ điều phối gọi đúng service.
- Kế thừa `ControllerBase` (không bắt buộc kế thừa `BaseController<T>` trừ khi thật sự CRUD entity giống CMS).
- Route mặc định giữ đồng bộ dự án:

```text
[Route("api/[controller]")]
```

- Với `WEB__WebsiteCommonController` → segment route là `WEB__WebsiteCommon` (ASP.NET bỏ hậu tố `Controller`).

**Ví dụ URL đầy đủ:**

```http
POST /api/WEB__WebsiteCommon/getListWebsiteConfigByListConfigKey
```

## 4) DTO chung cho WEB (`DTOs/WEB`)

### 4.1 `RequestBaseDTO` / `ResponseBaseDTO`

Định nghĩa trong `DTOs/WEB/BaseRequestResponseDTO.cs`:

- `RequestBaseDTO`: `languagePrefix` (mặc định `"fr"`), `pageIndex`, `pageSize` — dùng cho các API cần ngôn ngữ hoặc phân trang thống nhất.
- `ResponseBaseDTO`: `totalRecords` — dùng khi response có phân trang hoặc tổng số bản ghi.

**Quy ước:** Request cụ thể của từng API nên **kế thừa** `RequestBaseDTO` thay vì copy lại các field chung.

### 4.2 Đặt tên DTO

- Request: `Request<ActionOrDomain><MôTả>.cs` hoặc gom nhiều class liên quan trong một file (ví dụ `CommonServiceDTO.cs`).
- Response: `Response...` tương ứng.
- Item trong list: `...ItemDTO`.

## 5) Đăng ký Dependency Injection (`Program.cs`)

- Service WEB đăng ký dạng scoped, cạnh các CMS service:

```csharp
using Snack_NNem_BE.Services.WEB;

builder.Services.AddScoped<IWebsiteCommonService, WebsiteCommonService>();
```

- Khi thêm service WEB mới: thêm **một dòng** `AddScoped<I..., ...>()` và đảm bảo repository cần thiết đã được đăng ký sẵn (thường đã có từ CMS).

## 6) Thứ tự triển khai endpoint WEB mới

1. Xác định dữ liệu: dùng repository nào (đã có trong `Repositories/`).
2. Tạo/cập nhật DTO trong `DTOs/WEB/`.
3. Khai báo method trong `I...Service` và implement trong `Services/WEB/...Service.cs` (query bắt đầu từ `GetQueryable()`).
4. Đăng ký `AddScoped` trong `Program.cs` nếu là service mới.
5. Thêm action vào `WEB__...Controller` (POST/GET theo REST và độ phức tạp payload).

**Không** nhân đôi repository chỉ vì “WEB”; ưu tiên tái sử dụng repository hiện có.

## 7) Endpoint WEB hiện có (inventory cho agent)

Dưới đây là hợp đồng API cố định để agent/FE tra cứu. Cập nhật bảng này mỗi khi thêm action mới.

### 7.1 `WEB__WebsiteCommonController`

| Phương thức | Route đầy đủ | Body / Query | Response |
|-------------|----------------|--------------|----------|
| `POST` | `/api/WEB__WebsiteCommon/getListWebsiteConfigByListConfigKey` | JSON `RequestGetListWebsiteConfigByListConfigKey` | `ResponseGetListWebsiteConfigByListConfigKey` |
| `POST` | `/api/WEB__WebsiteCommon/getSystemWebsiteMenu` | JSON `RequestGetSystemWebsiteMenu` | `ResponseGetSystemWebsiteMenu` |

**Request `RequestGetListWebsiteConfigByListConfigKey` (kế thừa `RequestBaseDTO`):**

| Field | Kiểu | Bắt buộc | Mô tả |
|-------|------|----------|--------|
| `languagePrefix` | `string?` | Khuyến nghị | Mã 2 ký tự ngôn ngữ (khớp `SYS_Language.TwoDigitCode`), mặc định base `"fr"` nếu không gửi. |
| `pageIndex`, `pageSize` | `int?` | Không | Dự phòng phân trang chung (endpoint hiện tại có thể chưa dùng). |
| `configKeys` | `List<string>` | Có | Danh sách `ConfigKey` cần lấy; **không được rỗng**. |

**Response `ResponseGetListWebsiteConfigByListConfigKey`:**

| Field | Kiểu | Mô tả |
|-------|------|--------|
| `totalRecords` | `int?` | Từ `ResponseBaseDTO`. |
| `items` | `List<WebsiteConfigItemDTO>` | Mỗi phần tử: `config` (`CONF_WebsiteConfig`) + `translators` (nhóm bản dịch theo config đó). |

**Lỗi nghiệp vụ (throw `Exception` với message cố định — có thể chuẩn hóa filter sau):**

| Message | Ý nghĩa gợi ý |
|---------|----------------|
| `REQUEST_IS_NOT_NULL` | Body null. |
| `CONFIG_KEYS_REQUIRED` | `configKeys` rỗng. |
| `LANGUAGE_NOT_ALLOW` | Không tìm thấy ngôn ngữ theo `languagePrefix`. |

**Service xử lý:** `IWebsiteCommonService.GetListWebsiteConfigByListConfigKeyAsync` → `WebsiteCommonService` (`Services/WEB/WebsiteCommonService.cs`).

**Request `RequestGetSystemWebsiteMenu`:** chỉ cần `languagePrefix` (và các field tùy chọn từ `RequestBaseDTO`).

**Response `ResponseGetSystemWebsiteMenu`:** `items` — danh sách `HeaderMenuItem` (`Id`, `ParentId`, `Url` từ `MENU_HeaderMenu`; `TranslatedTitle` từ `MENU_HeaderMenu_Translator.Title` theo ngôn ngữ, fallback `MENU_HeaderMenu.Name`). **Thứ tự:** `OrderBy` `Id` tăng dần.

**Lỗi:** `REQUEST_IS_NOT_NULL`, `LANGUAGE_NOT_ALLOW`.

**Service:** `IWebsiteCommonService.GetSystemWebsiteMenu` → `WebsiteCommonService`.

### 7.2 `WEB__PageHomeController` (trang chủ — gom endpoint theo trang, service vẫn tách theo chức năng)

| Phương thức | Route đầy đủ | Body / Query | Response |
|-------------|----------------|--------------|----------|
| `POST` | `/api/WEB__PageHome/getMenuInHomePage` | JSON `RequestGetMenuInHomePage` | `ResponseGetMenuInHomePage` |

**Request `RequestGetMenuInHomePage`:** kế thừa `RequestBaseDTO` — chủ yếu dùng `languagePrefix` (mặc định `"fr"` nếu không gửi).

**Response `ResponseGetMenuInHomePage`:**

| Field | Kiểu | Mô tả |
|-------|------|--------|
| `totalRecords` | `int?` | Số lượng thực đơn trả về. |
| `menuItems` | `List<MenuItem>` | Thực đơn (`FAB_FoodMenu`) có `IsShowHomePage == true`, kèm bản dịch `FAB_FoodMenu_Translator` theo ngôn ngữ và danh sách sản phẩm trong menu (`ProductInMenuItem` từ `FAB_FoodMenuDetail` + `PROD_Product` + `PRO_Product_Translator`). |

**Lọc dữ liệu:** chỉ lấy thực đơn bật hiển thị trang chủ; chi tiết menu bỏ qua dòng `IsActive == false`; sản phẩm bỏ qua `IsActive == false`. Giá hiển thị: `DiscountPrice` nếu có, không thì `DefaultPrice`.

**Lỗi nghiệp vụ:**

| Message | Ý nghĩa |
|---------|---------|
| `REQUEST_IS_NOT_NULL` | Body null. |
| `LANGUAGE_NOT_ALLOW` | Không tìm thấy ngôn ngữ theo `languagePrefix`. |

**Service xử lý:** `IMenuService.GetMenuInHomePageAsync` → `MenuService` (`Services/WEB/MenuService.cs`).

### 7.3 `WEB__PageMenuController` (trang menu)

| Phương thức | Route đầy đủ | Body / Query | Response |
|-------------|----------------|--------------|----------|
| `POST` | `/api/WEB__PageMenu/getMenuInMenuPage` | JSON `RequestGetMenuInMenuPage` | `ResponseGetMenuInMenuPage` |

**Response `ResponseGetMenuInMenuPage`:** `menuItems` là danh sách tất cả `FAB_FoodMenu` (order by `Id`) kèm:

- `translator`: `FAB_FoodMenu_Translator` theo `languagePrefix`
- `products`: `PageMenu__ProductInMenuItem` từ `FAB_FoodMenuDetail` + `PROD_Product` + `PRO_Product_Translator`
  - `Avatar`: lấy từ `PROD_Product.pathAvatar`
  - `Childs`: mọi `PROD_Product` có `ParentId` trùng parent (trong DB, `IsActive != false`), **không yêu cầu** child nằm trong `FAB_FoodMenuDetail` của menu; `DisplayOrder` của child để `null`.
  - `DisplayOrder`: lấy theo `FAB_FoodMenuDetail.DisplayOrder`

**Lọc dữ liệu:** bỏ `FAB_FoodMenuDetail.IsActive == false` và `PROD_Product.IsActive == false`.

## 8) Bảo mật và CORS (nhắc ngắn)

- Endpoint WEB có thể public hoặc sau này bảo vệ JWT tùy module; khi thêm rule auth, ghi rõ trong action hoặc tài liệu này.
- CORS đã cấu hình trong `Program.cs` (`Cors:AllowedOrigins`); khi thêm origin FE mới, cập nhật config thay vì hard-code trong controller.

## 9) Checklist sau khi thêm endpoint WEB

- [ ] DTO đặt trong `DTOs/WEB/`, request phức tạp không truyền quá nhiều tham số rời.
- [ ] Service đặt trong `Services/WEB/`, query từ `GetQueryable()`.
- [ ] `Program.cs`: `AddScoped` cho service mới (nếu có).
- [ ] Controller tên `WEB__...Controller`, route rõ ràng.
- [ ] Cập nhật **mục 7** trong `Web_code_guide.md` (bảng inventory).
- [ ] `dotnet build` thành công.

## 10) Tầm nhìn mở rộng

Các nhóm endpoint WEB dự kiến có thể bổ sung song song CMS (không liệt kê cứng — chỉ định hướng):

- Catalog / trang chủ: sản phẩm, danh mục, menu header theo ngôn ngữ.
- Nội dung: bài viết, tác giả SEO (read-only hoặc có cache).
- Giỏ hàng / đơn / voucher: sau khi có luồng nghiệp vụ rõ.

Mỗi nhóm nên có **một service WEB** (hoặc nhóm service) và **một hoặc vài controller `WEB__...`** để agent dễ định vị file.
