# ✅ Đảm Bảo Migrations Được Include và Apply Đầy Đủ

## 🎯 Câu Hỏi: Migrations có được đảm bảo chạy đủ khi build không?

**Trả lời: CÓ!** Dự án đã được cấu hình để đảm bảo:

1. ✅ **Build Stage**: Migrations được include và compile vào assembly
2. ✅ **Runtime Stage**: Tất cả pending migrations được apply tự động

## 📋 Quy Trình Chi Tiết

### 🔨 Bước 1: Build Docker Image

Khi chạy `docker-compose build dotnet-api`:

```dockerfile
# Dockerfile line 10-11
COPY . .  # Copy TẤT CẢ files, bao gồm Migrations/
RUN echo "📋 Verifying migrations are included..." && \
    find . -path "./Migrations/*.cs" ! -name "*.Designer.cs" ! -name "*ModelSnapshot.cs" | wc -l
```

**Điều gì xảy ra:**
1. ✅ `COPY . .` copy toàn bộ source code, **bao gồm thư mục `Migrations/`**
2. ✅ Verify step đếm số migration files để confirm
3. ✅ `dotnet build` compile migrations vào assembly
4. ✅ `dotnet publish` embed migrations vào DLL

**Kết quả:**
- ✅ Tất cả migration files được include trong image
- ✅ Migrations được compile thành code trong assembly
- ✅ Không cần database connection trong build stage

### 🚀 Bước 2: Container Start

Khi chạy `docker-compose up -d dotnet-api`:

```bash
# Entrypoint script (entrypoint.sh)
1. Đợi PostgreSQL sẵn sàng
2. Verify migrations có trong assembly
3. Start application
```

### 🔄 Bước 3: Application Startup

Trong `Program.cs` (dòng 191-240):

```csharp
// 1. List tất cả migrations trong assembly
var migrationsAssembly = context.Database.GetService<IMigrationsAssembly>();
logger.LogInformation("📋 Found {Count} migration(s) in assembly", migrations.Count);

// 2. Kiểm tra pending migrations
var pendingMigrations = context.Database.GetPendingMigrations();
logger.LogInformation("📝 {Count} pending migration(s) will be applied:", pendingList.Count);

// 3. Apply TẤT CẢ pending migrations
context.Database.Migrate(); // ← Apply ALL pending migrations
```

**Điều gì xảy ra:**
1. ✅ Application đọc tất cả migrations từ assembly
2. ✅ So sánh với database (`__EFMigrationsHistory` table)
3. ✅ Xác định migrations nào chưa được apply
4. ✅ Apply **TẤT CẢ** pending migrations theo thứ tự
5. ✅ Log chi tiết từng migration được apply

## ✅ Đảm Bảo

### 1. Migrations Được Include trong Build

**Cách verify:**
```bash
# Trong Dockerfile build stage
RUN find . -path "./Migrations/*.cs" | wc -l
```

**Kết quả:** Số lượng migration files được đếm và log ra

### 2. Migrations Được Compile vào Assembly

**Cách verify:**
```bash
# Build project
dotnet build

# Migrations được compile thành code trong NET_BASE.dll
```

**Kết quả:** Migrations là code trong assembly, không phải file riêng

### 3. Tất Cả Migrations Được Apply

**Cách verify:**
```bash
# Xem logs khi container start
docker-compose logs dotnet-api | grep -i migration
```

**Kết quả:** Logs sẽ hiển thị:
```
📋 Found 15 migration(s) in assembly
📝 3 pending migration(s) will be applied:
   → 20251120032512_UPDATE_SB_ROLLUPS
   → 20251120045210_UPDATE_SB_ROLLUPS_ADD_ISPRESET
   → 20251120050728_CHANGE_TIME_RETURN_SB_ROLLUPDETAIL
🔄 Applying migrations...
✅ All database migrations applied successfully!
```

### 4. Migrations Chỉ Apply Một Lần

**Cách verify:**
```sql
-- Kiểm tra trong database
SELECT * FROM "__EFMigrationsHistory" ORDER BY "MigrationId";
```

**Kết quả:** Mỗi migration chỉ có 1 record trong bảng này

## 🔍 Kiểm Tra Thực Tế

### Test 1: Verify Migrations trong Build

```bash
cd BE/NET_BASE
./verify-migrations.sh
```

Output:
```
🔍 Verifying EF Core Migrations...
✅ Found 15 migration file(s)
📋 Migration files:
   - 20251031065418_InitialCreate.cs
   - 20251031070253_InitDB.cs
   ...
🔨 Building project to verify migrations are compiled...
✅ Build successful - migrations are compiled into assembly
✅ Migration verification complete!
```

### Test 2: Verify Migrations trong Container

```bash
# Build và start container
docker-compose build dotnet-api
docker-compose up -d dotnet-api

# Xem logs
docker-compose logs dotnet-api | grep -E "(migration|Migration)"
```

Output:
```
📋 Found 15 migration(s) in assembly
📝 15 pending migration(s) will be applied:
   → 20251031065418_InitialCreate
   → 20251031070253_InitDB
   ...
🔄 Applying migrations...
✅ All database migrations applied successfully!
```

### Test 3: Verify Migrations trong Database

```bash
# Connect to database
docker-compose exec postgres psql -U postgres -d iq_dotnet_api

# Check applied migrations
SELECT "MigrationId", "ProductVersion" 
FROM "__EFMigrationsHistory" 
ORDER BY "MigrationId";
```

## ⚠️ Lưu Ý Quan Trọng

### 1. Migration Files Phải Được Commit

- ✅ **PHẢI** commit tất cả migration files vào git
- ✅ **KHÔNG** commit `bin/`, `obj/` (đã có trong `.gitignore`)
- ✅ Migration files được copy vào Docker image qua `COPY . .`

### 2. Thứ Tự Migrations

- ✅ Migrations được apply theo thứ tự timestamp trong tên file
- ✅ Format: `YYYYMMDDHHMMSS_MigrationName.cs`
- ✅ EF Core tự động sắp xếp và apply theo thứ tự

### 3. Khi Tạo Migration Mới

**Local development:**
```bash
cd BE/NET_BASE
dotnet ef migrations add NewMigrationName
```

**Sau khi tạo:**
1. ✅ Commit migration files vào git
2. ✅ Push lên repository
3. ✅ Pull trên server
4. ✅ Rebuild Docker image: `docker-compose build dotnet-api`
5. ✅ Restart container: `docker-compose up -d dotnet-api`
6. ✅ Migration mới sẽ tự động được apply

### 4. Production Deployment

**Quy trình:**
1. ✅ Code mới (có migrations) được push lên git
2. ✅ Server pull code mới
3. ✅ Rebuild image: `docker-compose build dotnet-api`
4. ✅ Stop container: `docker-compose stop dotnet-api`
5. ✅ Start container: `docker-compose up -d dotnet-api`
6. ✅ Migrations tự động apply khi container start
7. ✅ App chỉ start sau khi migrations thành công (Production mode)

## 🎯 Tóm Tắt

| Bước | Migrations Được Xử Lý | Cách Verify |
|------|---------------------|-------------|
| **Build** | ✅ Include vào image<br>✅ Compile vào assembly | `./verify-migrations.sh` |
| **Container Start** | ✅ Verify có trong assembly | Logs: "Found X migration(s)" |
| **App Startup** | ✅ List tất cả migrations<br>✅ Check pending<br>✅ Apply tất cả pending | Logs: "X pending migration(s) will be applied" |
| **Database** | ✅ Apply migrations<br>✅ Track trong `__EFMigrationsHistory` | SQL: `SELECT * FROM "__EFMigrationsHistory"` |

## ✅ Kết Luận

**Migrations ĐƯỢC ĐẢM BẢO:**
- ✅ Include trong build (qua `COPY . .`)
- ✅ Compile vào assembly (qua `dotnet build`)
- ✅ Apply tự động khi container start (qua `Program.cs`)
- ✅ Apply TẤT CẢ pending migrations (qua `Database.Migrate()`)
- ✅ Chỉ apply một lần (tracked trong database)
- ✅ Log chi tiết để verify

**KHÔNG CẦN:**
- ❌ Chạy `dotnet ef database update` thủ công
- ❌ Copy migration files riêng
- ❌ Script migration riêng

**TỰ ĐỘNG:**
- ✅ Mỗi lần `docker-compose up` → migrations tự động apply
- ✅ Mỗi lần rebuild → migrations mới được include
- ✅ Mỗi lần start → pending migrations được apply

