# Hướng Dẫn Sử Dụng API Upload Ảnh

Tài liệu này hướng dẫn cách gọi API upload ảnh của hệ thống với domain đã triển khai:

- Base URL: Được cấu hình trong appsetting: S3:UploadURL (Ví dụ: `https://snn_s3.hndedu.com` )

## 1) Upload 1 ảnh

- Method: `POST`
- URL: `https://snn_s3.hndedu.com/api/image/upload`
- Content-Type: `multipart/form-data`

### Form-data cần gửi

- `file` (File): ảnh cần upload

### Kết quả thành công (ví dụ)

```json
{
  "imageUrl": "/2026/03/24/abc.jpg",
  "webpUrl": null,
  "success": true,
  "message": "Upload thành công"
}
```

---

## 2) Upload nhiều ảnh

- Method: `POST`
- URL: `https://snn_s3.hndedu.com/api/image/upload-multiple`
- Content-Type: `multipart/form-data`

### Form-data cần gửi

- `files` (File): file thứ 1
- `files` (File): file thứ 2
- `files` (File): file thứ 3

Lưu ý: gửi nhiều dòng cùng tên key `files`.

### Kết quả thành công (ví dụ)

```json
{
  "success": true,
  "message": "Upload hoàn tất: 3 thành công, 0 thất bại",
  "items": [
    {
      "imageUrl": "/2026/03/24/a.jpg",
      "webpUrl": null,
      "success": true,
      "message": "Upload thành công"
    },
    {
      "imageUrl": "/2026/03/24/b.png",
      "webpUrl": null,
      "success": true,
      "message": "Upload thành công"
    }
  ]
}
```

---

## Định dạng file hỗ trợ

Hệ thống hiện hỗ trợ các đuôi sau:

- `.jpg`
- `.jpeg`
- `.png`
- `.gif`
- `.webp`

Nếu gửi file không đúng định dạng, API sẽ trả về thông báo lỗi.

---

## Hướng dẫn nhanh trên Postman

1. Tạo request mới, chọn method `POST`.
2. Nhập đúng URL theo từng endpoint ở trên.
3. Chọn tab **Body** -> **form-data**.
4. Thêm key đúng tên (`file` hoặc `files`).
5. Ở cột type, chuyển sang **File**.
6. Chọn ảnh trên máy và bấm **Send**.

Lưu ý:
- Không cần set thủ công header `Content-Type`.
- Postman sẽ tự set `multipart/form-data`.

