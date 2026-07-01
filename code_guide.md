# CODE GUIDE - Snack_NNem_BE (CMS quản trị WEB)

Tài liệu này định nghĩa quy chuẩn code nội bộ cho dự án CMS quản trị WEB `Snack_NNem_BE`.

## 1) Thứ tự triển khai tính năng mới

Khi làm một tính năng mới, bắt buộc theo đúng thứ tự:

1. Viết `Repository` trước.
2. Sau đó mới viết `Controller`.

Mục tiêu: chuẩn hóa luồng xử lý dữ liệu và hạn chế logic truy vấn nằm trực tiếp ở controller.

## 2) Quy định DTO cho request/parameter

Khi viết hàm/endpoint có nhiều tham số:

- Bắt buộc tạo DTO riêng cho request/parameter.
- Không truyền quá nhiều tham số rời rạc trực tiếp trong action method.

Quy ước cụ thể:

- Nếu chỉ có 1-2 tham số đơn giản (ví dụ: số đơn, chuỗi ngắn), có thể dùng `GET` và truyền qua path, phân tách rõ bằng prefix/segment trong route.
- Từ 3 tham số trở lên, bắt buộc gom vào DTO để truyền request/parameter.

Mục tiêu: dễ mở rộng payload, dễ validate, dễ bảo trì API contract.

## 3) Quy định query dữ liệu

Tất cả truy vấn phải bắt đầu từ:

- `repository.GetQueryable()`

Lý do:

- `GetQueryable()` trả về `IQueryable` đã loại trừ bản ghi soft delete (`IsDeleted != true`).
- Tránh truy vấn trực tiếp `_context.Set<T>()` trong logic nghiệp vụ thông thường.

## 3.1) Quy định Create / Update để giữ audit log

Với các thao tác tạo/sửa dữ liệu trong module nghiệp vụ:

- Bắt buộc ưu tiên gọi qua hàm của `BaseRepository`: `CreateAsync`, `CreateMultipleAsync`, `UpdateAsync`, `UpdateMultipleAsync`.
- Không tự `Add/Update/SaveChanges` trực tiếp bằng `_context` trong custom repository/service cho các luồng nghiệp vụ thông thường.
- Lý do: các hàm base đã xử lý audit log (`CreatedBy`, `LastUpdatedBy`, thời gian cập nhật...) theo chuẩn hệ thống.

## 4) Quy định về khóa ngoại (Foreign Key)

- Trong diagram có khai báo quan hệ ở phần `Ref` và luôn cập nhật đầy đủ.
- Trong DB triển khai thực tế hiện tại: **không dùng foreign key constraint**.
- Chỉ lưu các cột id liên quan (ví dụ: `LanguageId`, `ProductId`, ...), không bắt buộc tạo navigation/constraint.

## 5) Quy định sử dụng Services để tránh vòng lặp module

Khi một luồng xử lý cần dùng nhiều repository:

- Bắt buộc tách logic vào `Service`.
- Service của CMS đặt trong thư mục: `Services/CMS`.
- Tên file/class theo chuẩn: `<TenModule>Service.cs`.

Mục tiêu: tránh lỗi vòng lặp module khi DI và tách bạch nghiệp vụ khỏi controller.

## 6) Quy ước ý nghĩa prefix/postfix trong Model

### Prefix `path`

- Dùng cho trường liên quan upload file và lưu đường dẫn.
- Chức năng upload đã có sẵn ở `UploadController` và `UploadService`.
- Với các module có `path...Array`, ưu tiên làm endpoint `multipart/form-data` và xử lý upload/gộp file trong `Services/CMS/<TenModule>Service.cs`.
- Với module có `path...` hoặc `path...Array`, bắt buộc có flow `CreateWithFileAsync` và `UpdateWithFileAsync` (hoặc tên tương đương) để xử lý upload/tối ưu chỉnh sửa ảnh.
- Với luồng update gallery, bắt buộc hỗ trợ cả ảnh cũ đang giữ (`currentGalleryArray`) và ảnh mới upload (`newerGallery` hoặc tên tương đương), sau đó gộp mảng trước khi lưu.
- Với field `path` đơn (không phải Array), endpoint update nên nhận thêm file mới dạng `newer...` (ví dụ `newerFlag`):
  - Nếu `newer...` là `null` -> giữ nguyên path cũ.
  - Nếu có file mới -> upload và thay thế path cũ.

### Prefix `seo`

- Dùng cho các trường liên quan SEO.

### Prefix `cf`

- Dùng cho các trường liên quan cấu hình hệ thống.
- Trong `SYS_Config`, đây là nhóm field đánh dấu type/ngữ cảnh cấu hình.

### Postfix `Array`

- Trường lưu mảng dưới dạng JSON string.
- `path...Array`: mảng các đường dẫn file.
- Các trường JSON khác phải có comment ví dụ cấu trúc ngay trong model.

### 6.0) Comment dạng map số → nhãn (Enum C#)

Khi trong **Model** (trên property) có comment mô tả map giá trị lưu DB sang ý nghĩa nghiệp vụ, ví dụ:

- `// 1.HEADER, 2. POPUP, 3. FOOTER` (hoặc tương tự `1 = A`, `2 = B`, ...)

Bắt buộc:

1. Tạo **enum C#** trong thư mục `Enums/<TênEntity><TênProperty>/` (trong thư mục đó đặt ít nhất một file `.cs` khai báo enum).
   - Ví dụ: entity `PRO_PromotionCampaign`, property `DisplayPosition` → `Enums/PRO_PromotionCampaignDisplayPosition/PRO_PromotionCampaignDisplayPosition.cs`.
2. **Namespace** của enum: `Snack_NNem_BE.Enums`.
3. **Tên enum** (và khuyến nghị trùng tên file chính): `<TênEntity><TênProperty>`, underlying `int`, member đặt đúng số trong comment.
4. Property trên **Model** (và **DTO** request/response liên quan) dùng kiểu enum đó (`...?` nếu cột nullable).

Mục tiêu: không dùng magic number, đồng bộ diagram ↔ code, dễ đọc API/Swagger.

## 6.1) Quy chuẩn cho bảng dạng Translator (1-n theo bảng cha)

Các bảng có hậu tố/pattern `*_Translator` dùng để lưu nội dung theo ngôn ngữ và thường có quan hệ logic 1-n đến bảng cha (không tạo FK constraint).

Quy ước triển khai:

- Trong model translator: lưu `ParentId` (ví dụ `WebsiteConfigId`, `ProductCategoryId`, `PostId`, ...) + `LanguageId`.
- Repository của translator bắt buộc có hàm lọc theo id bảng cha, ví dụ: `GetByWebsiteConfigIdAsync(int websiteConfigId)`.
  - Query bắt buộc dùng `GetQueryable()` để loại trừ soft delete.
- Repository của translator nên có thêm hàm `CreateOrGetBy<ParentId>AndLanguageAsync(parentId, languageId)`:
  - Nếu đã có bản ghi phù hợp -> trả bản ghi đó.
  - Nếu chưa có -> tạo mới bản ghi thật trong DB (ít nhất có `ParentId` + `LanguageId`) bằng `CreateAsync`.
- Controller của translator nên có endpoint GET tương ứng, ví dụ:
  - `GET api/<TranslatorController>/getByWebsiteConfigId/{websiteConfigId}`
- Với endpoint có side-effect tạo dữ liệu (`CreateOrGet...`), ưu tiên dùng `POST` thay vì `GET`.

Mục tiêu: thống nhất pattern cho tất cả bảng translator để frontend gọi theo parent id và ngôn ngữ.

## 6.2) Quy chuẩn cho Category Tree (Flat Tree)

Với các module danh mục có `ParentId` (như post/product category):

- Bắt buộc có hàm `GetFlatTreeAsync()` ở repository.
- Dữ liệu trả về dạng phẳng, tối thiểu gồm:
  - `Id`
  - `ParentId`
  - `Label` (thường map từ `Name`)
- Query vẫn bắt buộc đi từ `GetQueryable()` để loại trừ soft delete.

Mục tiêu: FE có đủ dữ liệu để tự dựng cây mà không cần nested query.

## 6.3) Quy chuẩn cho quan hệ n-n (List Category)

Với module có quan hệ nhiều-nhiều qua bảng map (ví dụ product-post với category):

- Service cần có bộ hàm:
  - `CreateWithFileAndListCategory...`
  - `UpdateWithFileAndListCategory...`
  - `GetByIdWithListCategory...`
- DTO response nên trả object chính + danh sách id quan hệ (ví dụ `CategoryIds`, `PostCategoryIds`).
- Khi update danh sách n-n, chuẩn hiện tại là `replace list`:
  - Xóa các liên kết cũ (theo id bản ghi gốc) rồi tạo lại theo list mới gửi lên.

## 7) Phạm vi áp dụng

- Áp dụng cho toàn bộ code mới trong dự án CMS.
- Khi refactor code cũ, ưu tiên đưa về đúng chuẩn tài liệu này.

## 8) Tầm nhìn dự án CMS

`Snack_NNem_BE` là backend CMS phục vụ quản trị nội dung website theo hướng:

- Quản trị đa ngôn ngữ, dễ mở rộng thêm ngôn ngữ mới.
- Quản trị nội dung theo module độc lập để dễ bảo trì và mở rộng.
- Chuẩn hóa dữ liệu SEO, media upload, và cấu hình hệ thống dùng chung.
- Ưu tiên kiến trúc tách lớp rõ ràng: Controller -> Service (khi cần) -> Repository.

Mục tiêu dài hạn:

- Có thể mở rộng nhanh các module nội dung mới mà không phá vỡ module cũ.
- Giữ thống nhất naming convention, flow triển khai, và quy chuẩn dữ liệu cho toàn dự án.

## 9) Các nhóm chức năng chính hiện tại

Hệ thống hiện đang xoay quanh các nhóm chức năng sau:

### 9.1. Quản trị cấu hình hệ thống

- `SYS_Config`: cấu hình động theo nhóm/table/key/value.
- `CONF_WebsiteConfig`, `CONF_WebsiteConfig_Translator`: cấu hình hiển thị website và bản dịch theo ngôn ngữ.

### 9.2. Quản trị ngôn ngữ

- `SYS_Language`: danh mục ngôn ngữ, mã ngôn ngữ, cờ ngôn ngữ, ngôn ngữ chính.

### 9.3. Quản trị danh mục nội dung

- `CATE_PostCategory`, `CATE_PostCategory_Translator`: danh mục bài viết và nội dung dịch.
- `CATE_ProductCategory`, `CATE_ProductCategory_Translator`: danh mục sản phẩm và nội dung dịch.

### 9.4. Quản trị sản phẩm

- `PROD_Product`: thông tin sản phẩm gốc.
- `PRO_Product_Translator`: nội dung sản phẩm đa ngôn ngữ.
- `PRO_ProductInCategory`: liên kết sản phẩm - danh mục.
- `PRO_ComboInProduct`: gói combo trong 1 sản phẩm (có `pathGalleryArray` + các trường giá).
- `PRO_ComboInProduct_Translator`: nội dung combo theo ngôn ngữ (chuẩn `CreateOrGet...`).
- `PRO_ComboInProductDetail`: danh sách sản phẩm con trong combo (replace list khi update); mỗi dòng có `DefaultPrice`, `DiscountPrice`, `PriceAsCustomerPoint` (giá theo từng item trong gói).

### 9.5. Quản trị bài viết

- `POST_Post`: thông tin bài viết gốc.
- `POST_Post_Translator`: nội dung bài viết đa ngôn ngữ.
- `POST_PostInCategory`: liên kết bài viết - danh mục.

### 9.6. Quản trị tác giả SEO

- `SEO_Author`: thông tin tác giả.
- `SEO_Author_Translator`: nội dung tác giả theo ngôn ngữ.

### 9.7. Liên hệ khách hàng

- `CUS_CustomerContact`: thông tin liên hệ từ khách hàng gửi về website.

### 9.8. Quản trị menu

- `MENU_HeaderMenu`: menu header (có `ParentId` để dựng dạng cây; `pathIcon` là file path icon của menu).
- `MENU_HeaderMenu_Translator`: nội dung menu theo ngôn ngữ (theo chuẩn translator pattern `CreateOrGet...` để FE bấm đổi ngôn ngữ là tạo luôn bản ghi).

### 9.9. Thực đơn / Food menu (FAB)

- `FAB_FoodMenu`: thực đơn (URL, hiển thị trang chủ, `pathGalleryArray` — có `CreateWithFile` / `UpdateWithFile` merge gallery).
- `FAB_FoodMenu_Translator`: nội dung & SEO theo ngôn ngữ (`FoodMenuId` + `LanguageId`, chuẩn `GetByFoodMenuId...` + `CreateOrGet...`).
- `FAB_FoodMenuDetail`: dòng sản phẩm trong thực đơn (`ProductId`, `DisplayOrder`, `IsActive`); lấy danh sách theo menu: `GET api/FAB_FoodMenuDetails/getMenuDetail/{foodMenuId}`; đồng bộ merge (thêm / cập nhật / soft-delete phần bị bỏ): `POST api/FAB_FoodMenuDetails/mergeMenu/{menuId}` với body `List<FAB_FoodMenuDetailMergeItemDTO>` (có `Id` → update; không `Id` + có `ProductId` → tạo; bản ghi DB không nằm trong tập `Id` gửi lên → soft-delete).

### 9.10. Khuyến mãi / Promotion (PRO)

- `PRO_PromotionCampaign`: chiến dịch (URL, landing, thống kê push/seen, `pathBanner` + `pathGalleryArray`, `DisplayPosition` dùng enum `PRO_PromotionCampaignDisplayPosition`, khoảng thời gian, `IsActive`); có `CreateWithFile` / `UpdateWithFile`.
- `PRO_PromotionCampaign_Translator`: nội dung đa ngôn ngữ + `DesignBlockArray` + SEO; chuẩn `GetByPromotionCampaignId...` + `CreateOrGet...`.

### 9.11. Voucher (VOU)

- `VOU_VoucherGroup`: nhóm voucher (gắn `PromotionCampaignId`, số lượng phát hành `QuantityItem`, giới hạn dùng, loại giảm `DiscountType` enum `VOU_VoucherGroupDiscountType`).
- `VOU_VoucherItem`: mã dùng thực tế (`ItemCode`), 1-n với group; `SharingMethod` enum `VOU_VoucherItemSharingMethod` (EMAIL / MESSENGER / SMS) — gán khi có nghiệp vụ share, không nằm trong body `createWithItems`; `GET api/VOU_VoucherItems/getByVoucherGroupId/{voucherGroupId}`; `POST api/VOU_VoucherGroups/createWithItems` tạo group + sinh đủ `QuantityItem` mã random 8 ký tự (A–Z, 1–9), không trùng trong hệ thống (item mới: `IsShareToCustomer = false`, `SharingMethod = null`).
- `VOU_VoucherUsedTransaction`: giao dịch đã áp mã (đơn, khách, mã, số tiền giảm).

### 9.12. Khách hàng & đơn hàng (CUS / ORD)

- `CUS_Customer`: hồ sơ khách (avatar, điểm `CustomerPointLog`, liên kết `UserId` Identity, `RegisterMethod` enum `CUS_CustomerRegisterMethod`). Khác `CUS_CustomerContact` (form liên hệ website).
- `ORD_Order`: đơn hàng (`OrderCode`, khách, ngôn ngữ, log tiền / điểm, địa chỉ giao, `OrderNode`, cổng thanh toán, `PaymentStatus` enum `ORD_OrderPaymentStatus`, tham chiếu voucher áp đơn).
- `ORD_OrderDetail`: dòng đơn (sản phẩm / combo, `ChoosenIngredientArray` JSON, số lượng, giá log, voucher từng dòng nếu có).
- `ORD_PaymentRef`: khóa / payload dự phòng đối soát cổng thanh toán (`PaymentRef`, `PaymentObject`).
- `CUS_CustomerPoint_Transaction`: biến động điểm (`Operator` enum `CUS_CustomerPoint_TransactionOperator` ADD/MINUS, `TransactionCode`, liên kết `OrderId` khi có).

## 10) Nguyên tắc cập nhật liên tục khi có bảng mới

Khi có bảng/module mới, bắt buộc cập nhật đồng thời:

- `dbdiagram-io.md`: thêm bảng và `Ref` quan hệ logic (không tạo FK constraint trong DB).
- `code_guide.md`: bổ sung module mới vào nhóm chức năng phù hợp.
- `ApplicationDbContext`: thêm `DbSet`.
- `Models`, `Repositories`, `Controllers` theo đúng chuẩn tài liệu `module_guide.md`.
- Nếu property model có comment map số → nhãn: tạo enum trong `Enums/<Entity><Property>/` theo mục **6.0**.
- Nếu có logic liên module: tạo thêm `Services/CMS/<TenModule>Service.cs`.

Nguyên tắc kiểm tra sau cập nhật:

- Build thành công.
- Không phá vỡ flow soft delete (`GetQueryable()`).
- Comment JSON mẫu trong model được ghi rõ cho các field kiểu `...Array` hoặc JSON string đặc thù.
- Bắt buộc có Unit Test cho chức năng mới (ưu tiên SQLite in-memory), đặt trong thư mục test riêng `Tests/`.

