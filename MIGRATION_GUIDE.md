# 🔄 Hướng Dẫn Database Migration - NET_BASE

## 📋 Tổng Quan

Dự án .NET API tự động chạy database migration mỗi lần container khởi động. Quá trình này được xử lý bởi:

1. **Entrypoint Script** (`entrypoint.sh`): Đợi database sẵn sàng
2. **Program.cs**: Tự động apply migrations khi app khởi động

## 🚀 Quy Trình Migration

### 1. Build Stage (Docker Build)

Khi build Docker image:

```bash
docker-compose build dotnet-api
```

**Quá trình build:**
1. ✅ Copy tất cả source code (bao gồm thư mục `Migrations/`)
2. ✅ Verify migration files được include (đếm số file)
3. ✅ Compile project - migrations được compile vào assembly
4. ✅ Publish application - migrations được embed trong DLL

**Đảm bảo:**
- ✅ Tất cả migration files (`.cs`) được copy vào image
- ✅ Migrations được compile vào assembly khi build
- ✅ Không cần database connection trong build stage
- ✅ Migrations sẽ được apply ở runtime

### 2. Container Khởi Động

Khi `docker-compose up` chạy:

```bash
docker-compose up -d dotnet-api
```

### 3. Entrypoint Script Chạy

File `entrypoint.sh` sẽ:
- ✅ Parse connection string từ environment variable
- ✅ Đợi PostgreSQL sẵn sàng (retry 30 lần, mỗi 2 giây)
- ✅ Kiểm tra kết nối database
- ✅ Verify migrations có trong assembly
- ✅ Start application

### 4. Application Startup (Program.cs)

Trong `Program.cs` (dòng 191-240):
- ✅ **List tất cả migrations** có trong assembly
- ✅ **Kiểm tra pending migrations** (chưa được apply)
- ✅ **Apply tất cả pending migrations** theo thứ tự
- ✅ Log chi tiết từng migration được apply
- ✅ **Production**: Fail fast nếu migration thất bại
- ✅ **Development**: Fallback về `EnsureCreated()` nếu migration fail

**Quan trọng:**
- `context.Database.Migrate()` sẽ apply **TẤT CẢ** migrations chưa được apply
- Migrations được apply theo thứ tự timestamp (tên file)
- Mỗi migration chỉ được apply một lần (tracked trong `__EFMigrationsHistory`)

## 📝 Cấu Hình

### Connection String

Trong `docker-compose.yml`:

```yaml
dotnet-api:
  environment:
    - ConnectionStrings__DefaultConnection=Host=postgres;Port=5432;Database=iq_dotnet_api;Username=postgres;Password=${POSTGRES_PASSWORD}
```

### Environment Variables

- `ASPNETCORE_ENVIRONMENT`: `Production` hoặc `Development`
- `ConnectionStrings__DefaultConnection`: Connection string đầy đủ
- `POSTGRES_PASSWORD`: Mật khẩu PostgreSQL (từ `.env`)

## 🔍 Kiểm Tra Migration

### Verify Migrations trong Build

Trước khi build, có thể verify migrations:

```bash
cd BE/NET_BASE
chmod +x verify-migrations.sh
./verify-migrations.sh
```

Script sẽ:
- ✅ Đếm số migration files
- ✅ List tất cả migrations
- ✅ Build project để verify migrations được compile

### Xem Logs

```bash
# Xem logs của container
docker-compose logs -f dotnet-api

# Tìm dòng migration
docker-compose logs dotnet-api | grep -i migration

# Xem chi tiết migrations được apply
docker-compose logs dotnet-api | grep -E "(migration|Migration)"
```

### Kiểm Tra Database

```bash
# Vào container PostgreSQL
docker-compose exec postgres psql -U postgres -d iq_dotnet_api

# Xem bảng migrations
\dt __EFMigrationsHistory

# Xem danh sách migrations đã apply
SELECT * FROM "__EFMigrationsHistory" ORDER BY "MigrationId";
```

## ⚠️ Lưu Ý Quan Trọng

### 1. Migration Tự Động

- ✅ Migration chạy **tự động** mỗi lần container start
- ✅ Không cần chạy `dotnet ef database update` thủ công
- ✅ Migration được apply **trước khi** app nhận request

### 2. Production vs Development

**Production:**
- Migration **phải thành công** mới start app
- Nếu migration fail → app **không start** (fail fast)
- Không dùng `EnsureCreated()` làm fallback

**Development:**
- Nếu migration fail → fallback về `EnsureCreated()`
- Cho phép dev nhanh chóng test mà không cần migration

### 3. Database Phải Tồn Tại

- ✅ Database `iq_dotnet_api` sẽ được tạo tự động bởi migration
- ✅ Hoặc tạo thủ công trước:
  ```sql
  CREATE DATABASE iq_dotnet_api;
  ```

### 4. Thứ Tự Khởi Động

Trong `docker-compose.yml`:

```yaml
dotnet-api:
  depends_on:
    postgres:
      condition: service_healthy
```

- ✅ `postgres` phải healthy trước
- ✅ Entrypoint script đợi database sẵn sàng
- ✅ Migration chạy sau khi database ready

## 🛠️ Troubleshooting

### Lỗi: "Failed to connect to PostgreSQL"

**Nguyên nhân:** Database chưa sẵn sàng hoặc connection string sai.

**Giải pháp:**
1. Kiểm tra `postgres` container đang chạy:
   ```bash
   docker-compose ps postgres
   ```

2. Kiểm tra connection string trong `docker-compose.yml`

3. Kiểm tra logs:
   ```bash
   docker-compose logs postgres
   docker-compose logs dotnet-api
   ```

### Lỗi: "Migration failed"

**Nguyên nhân:** Migration script có lỗi hoặc database schema conflict.

**Giải pháp:**
1. Xem chi tiết lỗi trong logs:
   ```bash
   docker-compose logs dotnet-api | grep -A 20 "migration"
   ```

2. Kiểm tra migration files trong `Migrations/`

3. Nếu cần, rollback và tạo migration mới:
   ```bash
   # Vào container
   docker-compose exec dotnet-api bash
   
   # Xem migrations
   dotnet ef migrations list
   ```

### Lỗi: "Database does not exist"

**Nguyên nhân:** Database chưa được tạo.

**Giải pháp:**
1. Tạo database thủ công:
   ```bash
   docker-compose exec postgres psql -U postgres -c "CREATE DATABASE iq_dotnet_api;"
   ```

2. Hoặc để migration tự tạo (nếu có quyền)

### Container Khởi Động Lâu

**Nguyên nhân:** Đang đợi database hoặc migration đang chạy.

**Giểm tra:**
```bash
# Xem logs real-time
docker-compose logs -f dotnet-api

# Kiểm tra health
docker inspect iq_dotnet_api | grep -i health
```

## 📚 Tạo Migration Mới

### Local Development

```bash
cd BE/NET_BASE

# Tạo migration mới
dotnet ef migrations add MigrationName

# Xem danh sách migrations
dotnet ef migrations list

# Xem SQL sẽ được generate
dotnet ef migrations script
```

### Apply Migration

Migration sẽ tự động apply khi:
- ✅ Container khởi động
- ✅ Hoặc chạy thủ công:
  ```bash
  docker-compose exec dotnet-api dotnet ef database update
  ```

## 🔐 Security Notes

1. **Connection String**: Không commit connection string có password vào git
2. **Environment Variables**: Dùng `.env` file và `.gitignore`
3. **Database User**: Dùng user riêng, không dùng `postgres` superuser trong production

## 📖 Tài Liệu Tham Khảo

- [Entity Framework Core Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [Docker Compose Health Checks](https://docs.docker.com/compose/compose-file/compose-file-v3/#healthcheck)
- [.NET Docker Images](https://hub.docker.com/_/microsoft-dotnet)

