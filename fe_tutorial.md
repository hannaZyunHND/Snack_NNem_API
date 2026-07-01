# FE ↔ Backend — Cấu trúc API cần biết để gọi chuẩn

Tài liệu ngắn cho **agent / FE** (framework tuỳ dự án): chỉ mô tả **cấu trúc và quy ước backend** `Snack_NNem_BE` để ghép URL, body và phân biệt kênh — **không** quy định cấu trúc thư mục phía FE.

Chi tiết từng endpoint (field, lỗi): [`Web_code_guide.md`](./Web_code_guide.md).

## 1) Host và prefix chung

- Mọi controller API dùng template route:

```text
{BASE_URL}/api/{TênController}/{TênAction}
```

- `{BASE_URL}`: origin của API (dev/staging/prod), FE cấu hình qua biến môi trường (ví dụ `NUXT_PUBLIC_API_BASE` hoặc tương đương).
- Segment **`api`** cố định (ASP.NET Core mặc định trong dự án).

## 2) Phân biệt kênh: WEB (website khách) vs CMS (quản trị)

| Kênh | Controller backend | Khi nào gọi |
|------|-------------------|-------------|
| **Website công khai** | Tên class có tiền tố **`WEB__`** (ví dụ `WEB__WebsiteCommonController`, `WEB__PageHomeController`) | Hiển thị cho khách: cấu hình site, nội dung theo trang, … |
| **CMS / nội bộ** | Tên thường: `CONF_WebsiteConfigs`, `PROD_Products`, … | Màn quản trị, CRUD, upload — thường cần quyền / token riêng. |

**Quy tắc cho FE website:** ưu tiên gọi các API do **`WEB__...Controller`** expose; không dùng nhầm endpoint CMS làm API public nếu backend chưa thiết kế cho khách.

`{TênController}` trên URL = **tên class bỏ hậu tố `Controller`**. Ví dụ:

- Class `WEB__WebsiteCommonController` → segment: **`WEB__WebsiteCommon`**.

## 3) Công thức ghép URL đầy đủ

```text
{BASE_URL}/api/WEB__{Nhóm}/{actionRoute}
```

- `{Nhóm}`: phần sau `WEB__` trong tên class (ví dụ `WebsiteCommon`).
- `{actionRoute}`: giá trị trong `[Route("...")]` trên action (thường camelCase theo method C#).

Ví dụ thực tế:

```http
POST {BASE_URL}/api/WEB__WebsiteCommon/getListWebsiteConfigByListConfigKey
Content-Type: application/json
```

## 4) Cấu trúc phía backend (để biết DTO / service nằm đâu khi đọc code hoặc hỏi team)

| Thành phần | Vị trí trong repo BE |
|------------|----------------------|
| Controller kênh WEB | `Controllers/` — file `WEB__*.cs` |
| Service xử lý nghiệp vụ WEB | `Services/WEB/` |
| DTO request/response WEB | `DTOs/WEB/` |
| Đăng ký DI | `Program.cs` (`AddScoped<I..., ...>` cho service WEB) |

Luồng: **Controller** → gọi **Service WEB** → **Repository** (dùng chung với CMS, không nhân đôi repo chỉ vì WEB).

## 5) JSON request/response (khớp DTO)

- Body gửi lên thường là object JSON; tên field theo **camelCase** trong payload (ví dụ `languagePrefix`, `configKeys`) — trùng property trên DTO C#.
- Nhiều request WEB kế thừa **`RequestBaseDTO`**: có `languagePrefix` (mặc định phía server có thể là `"fr"` nếu không gửi), `pageIndex`, `pageSize` — xem từng API trong `Web_code_guide.md` field nào thật sự dùng.
- **`languagePrefix`**: hai ký tự, khớp `SYS_Language.TwoDigitCode` (ví dụ `vi`, `en`).

## 6) Lỗi nghiệp vụ

Backend có thể `throw` với **message** cố định (chuỗi), ví dụ `LANGUAGE_NOT_ALLOW`, `CONFIG_KEYS_REQUIRED` — tra trong `Web_code_guide.md` từng endpoint.

## 7) CORS

Origin của FE phải nằm trong cấu hình **`Cors:AllowedOrigins`** trên API; nếu gọi từ browser bị chặn CORS, cần cập nhật config backend, không phải “sửa URL sai”.

## 8) Checklist nhanh trước khi gọi API mới

1. Mở [`Web_code_guide.md`](./Web_code_guide.md) → mục inventory endpoint WEB.
2. Xác nhận **method** (GET/POST/…) và **đường dẫn đầy đủ**.
3. Gửi đúng **body/query** theo bảng field trong tài liệu (hoặc `DTOs/WEB/*.cs`).
4. Gửi **`languagePrefix`** đúng locale đang hiển thị.

---

**Tóm lại:** Base `{BASE_URL}/api/`, kênh website khách dùng controller **`WEB__...`**, ghép thêm `actionRoute` từ tài liệu; DTO nằm trong `DTOs/WEB/`. Cách tổ chức code FE không thuộc file này.
