# 📊 NHÓM 1: DASHBOARD TỔNG QUAN - QUERIES CHO METABASE

## 🔹 QUERY 1: DASHBOARD TỔNG HỢP TÀI CHÍNH (KPIs - Chọn Tháng và So Sánh với Tháng Trước)

### Mô tả:
Báo cáo hiển thị các KPI chính: Tổng Thu, Tổng Chi, Lợi nhuận của tháng được chọn, và so sánh với tháng trước đó.

### SQL Query (Với tham số tháng và năm):
```sql
-- Sử dụng Metabase Variables: {{year}} và {{month}}
WITH selected_date AS (
    SELECT DATE '{{year}}-{{month}}-01' AS selected_month_start
),
selected_month_stats AS (
    -- Thống kê tháng được chọn - Đảm bảo luôn có ít nhất 1 row
    SELECT 
        sd.selected_month_start,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue,
        COALESCE(COUNT(DISTINCT ro."Id"), 0) AS revenue_order_count
    FROM selected_date sd
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    GROUP BY sd.selected_month_start
),
previous_month_stats AS (
    -- Thống kê tháng trước đó - Đảm bảo luôn có ít nhất 1 row
    SELECT 
        sd.selected_month_start,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM selected_date sd
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start - INTERVAL '1 month')
        AND EXTRACT(MONTH FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start - INTERVAL '1 month')
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    GROUP BY sd.selected_month_start
),
selected_month_expense AS (
    -- Thống kê chi tháng được chọn - Đảm bảo luôn có ít nhất 1 row
    SELECT 
        sd.selected_month_start,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM selected_date sd
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    GROUP BY sd.selected_month_start
),
previous_month_revenue AS (
    -- Thống kê thu tháng trước - Đảm bảo luôn có ít nhất 1 row
    SELECT 
        sd.selected_month_start,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue
    FROM selected_date sd
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start - INTERVAL '1 month')
        AND EXTRACT(MONTH FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start - INTERVAL '1 month')
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    GROUP BY sd.selected_month_start
)
SELECT 
    TO_CHAR(sd.selected_month_start, 'Month YYYY') AS "Tháng Được Chọn",
    COALESCE(sm.total_revenue, 0) AS "Tổng Thu Tháng Này",
    COALESCE(sm.revenue_order_count, 0) AS "Số Đơn Thu",
    COALESCE(se.total_expense, 0) AS "Tổng Chi Tháng Này",
    COALESCE(pm.total_expense, 0) AS "Tổng Chi Tháng Trước",
    COALESCE(pr.total_revenue, 0) AS "Tổng Thu Tháng Trước",
    (COALESCE(sm.total_revenue, 0) - COALESCE(se.total_expense, 0)) AS "Lợi Nhuận",
    CASE 
        WHEN COALESCE(pr.total_revenue, 0) > 0 
        THEN ROUND(((COALESCE(sm.total_revenue, 0) - COALESCE(pr.total_revenue, 0)) / COALESCE(pr.total_revenue, 0) * 100)::numeric, 2)
        ELSE NULL
    END AS "Tăng Trưởng Thu (%)",
    CASE 
        WHEN COALESCE(pm.total_expense, 0) > 0 
        THEN ROUND(((COALESCE(se.total_expense, 0) - COALESCE(pm.total_expense, 0)) / COALESCE(pm.total_expense, 0) * 100)::numeric, 2)
        ELSE NULL
    END AS "Tăng Trưởng Chi (%)",
    CASE 
        WHEN COALESCE(sm.total_revenue, 0) > 0 
        THEN ROUND((COALESCE(se.total_expense, 0) / COALESCE(sm.total_revenue, 0) * 100)::numeric, 2)
        ELSE NULL
    END AS "Tỷ Lệ Chi/Thu (%)"
FROM selected_date sd
LEFT JOIN selected_month_stats sm ON sd.selected_month_start = sm.selected_month_start
LEFT JOIN selected_month_expense se ON sd.selected_month_start = se.selected_month_start
LEFT JOIN previous_month_stats pm ON sd.selected_month_start = pm.selected_month_start
LEFT JOIN previous_month_revenue pr ON sd.selected_month_start = pr.selected_month_start;
```

### 📌 Hướng dẫn sử dụng trong Metabase:

1. **Tạo Question mới**: New → Native Query
2. **Paste query trên** vào editor
3. **Thiết lập Variables**:
   - Click vào `{{year}}` → Variable type: **Number** hoặc **Text**
     - Default value: `2024` (hoặc năm hiện tại)
     - User can change value: ✅
   - Click vào `{{month}}` → Variable type: **Number** hoặc **Text**
     - Default value: `10` (hoặc tháng mới nhất có dữ liệu)
     - User can change value: ✅
     - **Lưu ý**: Nếu dùng Number, nhập số tháng (1-12). Nếu dùng Text, nhập số có format 01-12 (ví dụ: "10")

4. **Visualization Options**:
   
   **a) Dạng Table (Bảng):**
   - Chọn **Table** → Hiển thị đầy đủ thông tin
   - Format các cột tiền tệ: Click vào column → Formatting → Currency

   **b) Dạng Number Cards (KPI Cards - Khuyến nghị):**
   - Tạo **6 Questions riêng** cho 6 metrics chính:
     - Question 1: Chỉ select `"Tổng Thu Tháng Này"` → Visualization: **Number**
     - Question 2: Chỉ select `"Tổng Chi Tháng Này"` → Visualization: **Number**
     - Question 3: Chỉ select `"Lợi Nhuận"` → Visualization: **Number**
     - Question 4: Chỉ select `"Tăng Trưởng Thu (%)"` → Visualization: **Number** → Format: Percentage
     - Question 5: Chỉ select `"Tăng Trưởng Chi (%)"` → Visualization: **Number** → Format: Percentage
     - Question 6: Chỉ select `"Tỷ Lệ Chi/Thu (%)"` → Visualization: **Number** → Format: Percentage
   - Add tất cả vào Dashboard để hiển thị dạng KPI cards

5. **Tùy chỉnh thêm**:
   - **Colors**: 
     - Xanh lá (#10B981) cho Tổng Thu và Lợi Nhuận
     - Đỏ (#EF4444) cho Tổng Chi
     - Xanh dương (#3B82F6) cho các tỷ lệ %
   - **Labels**: Thêm prefix/suffix cho số (ví dụ: "VNĐ" cho tiền tệ, "%" cho phần trăm)

---

## 🔹 QUERY 2: BẢNG TỔNG HỢP THEO THÁNG (Time Series)

### Mô tả:
Bảng tổng hợp thu/chi/lợi nhuận theo từng tháng trong năm hiện tại (hoặc năm được chọn).

### SQL Query (Năm hiện tại):
```sql
WITH months AS (
    -- Tạo danh sách các tháng trong năm
    SELECT generate_series(
        DATE_TRUNC('year', CURRENT_DATE),
        DATE_TRUNC('year', CURRENT_DATE) + INTERVAL '11 months',
        '1 month'::interval
    )::date AS month_date
),
revenue_by_month AS (
    SELECT 
        DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))::date AS month_date,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue,
        COUNT(DISTINCT ro."Id") AS revenue_order_count
    FROM "SF_O_RevenueOrders" ro
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE 
        ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM CURRENT_DATE)
    GROUP BY DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))::date
),
expense_by_month AS (
    SELECT 
        DATE_TRUNC('month', COALESCE(eo."CompleteTime", eo."StartTime"))::date AS month_date,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense,
        COUNT(DISTINCT eo."Id") AS expense_order_count
    FROM "SF_O_ExpenseOrders" eo
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE 
        eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM CURRENT_DATE)
    GROUP BY DATE_TRUNC('month', COALESCE(eo."CompleteTime", eo."StartTime"))::date
)
SELECT 
    TO_CHAR(m.month_date, 'YYYY-MM') AS "Tháng",
    TO_CHAR(m.month_date, 'Month YYYY') AS "Tháng (Đầy đủ)",
    EXTRACT(MONTH FROM m.month_date) AS "Tháng Số",
    COALESCE(r.total_revenue, 0) AS "Tổng Thu",
    COALESCE(e.total_expense, 0) AS "Tổng Chi",
    (COALESCE(r.total_revenue, 0) - COALESCE(e.total_expense, 0)) AS "Lợi Nhuận",
    COALESCE(r.revenue_order_count, 0) AS "Số Đơn Thu",
    COALESCE(e.expense_order_count, 0) AS "Số Đơn Chi",
    CASE 
        WHEN COALESCE(r.total_revenue, 0) > 0 
        THEN ROUND((COALESCE(e.total_expense, 0) / COALESCE(r.total_revenue, 0) * 100)::numeric, 2)
        ELSE 0 
    END AS "Tỷ Lệ Chi/Thu (%)",
    -- Tính tăng trưởng so với tháng trước
    CASE 
        WHEN LAG(COALESCE(r.total_revenue, 0)) OVER (ORDER BY m.month_date) > 0 
        THEN ROUND(((COALESCE(r.total_revenue, 0) - LAG(COALESCE(r.total_revenue, 0)) OVER (ORDER BY m.month_date)) 
                    / LAG(COALESCE(r.total_revenue, 0)) OVER (ORDER BY m.month_date) * 100)::numeric, 2)
        ELSE NULL 
    END AS "Tăng Trưởng Thu (%)",
    CASE 
        WHEN LAG(COALESCE(e.total_expense, 0)) OVER (ORDER BY m.month_date) > 0 
        THEN ROUND(((COALESCE(e.total_expense, 0) - LAG(COALESCE(e.total_expense, 0)) OVER (ORDER BY m.month_date)) 
                    / LAG(COALESCE(e.total_expense, 0)) OVER (ORDER BY m.month_date) * 100)::numeric, 2)
        ELSE NULL 
    END AS "Tăng Trưởng Chi (%)"
FROM months m
LEFT JOIN revenue_by_month r ON m.month_date = r.month_date
LEFT JOIN expense_by_month e ON m.month_date = e.month_date
ORDER BY m.month_date;
```

### SQL Query (Với tham số năm - Version nâng cao):
```sql
-- Sử dụng Metabase Variable: {{year}}
WITH months AS (
    SELECT generate_series(
        DATE_TRUNC('year', DATE '{{year}}-01-01'),
        DATE_TRUNC('year', DATE '{{year}}-01-01') + INTERVAL '11 months',
        '1 month'::interval
    )::date AS month_date
),
revenue_by_month AS (
    SELECT 
        DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))::date AS month_date,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue,
        COUNT(DISTINCT ro."Id") AS revenue_order_count
    FROM "SF_O_RevenueOrders" ro
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE 
        ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM DATE '{{year}}-01-01')
    GROUP BY DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))::date
),
expense_by_month AS (
    SELECT 
        DATE_TRUNC('month', COALESCE(eo."CompleteTime", eo."StartTime"))::date AS month_date,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense,
        COUNT(DISTINCT eo."Id") AS expense_order_count
    FROM "SF_O_ExpenseOrders" eo
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE 
        eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM DATE '{{year}}-01-01')
    GROUP BY DATE_TRUNC('month', COALESCE(eo."CompleteTime", eo."StartTime"))::date
)
SELECT 
    TO_CHAR(m.month_date, 'YYYY-MM') AS "Tháng",
    TO_CHAR(m.month_date, 'Month YYYY') AS "Tháng (Đầy đủ)",
    EXTRACT(MONTH FROM m.month_date) AS "Tháng Số",
    COALESCE(r.total_revenue, 0) AS "Tổng Thu",
    COALESCE(e.total_expense, 0) AS "Tổng Chi",
    (COALESCE(r.total_revenue, 0) - COALESCE(e.total_expense, 0)) AS "Lợi Nhuận",
    COALESCE(r.revenue_order_count, 0) AS "Số Đơn Thu",
    COALESCE(e.expense_order_count, 0) AS "Số Đơn Chi",
    CASE 
        WHEN COALESCE(r.total_revenue, 0) > 0 
        THEN ROUND((COALESCE(e.total_expense, 0) / COALESCE(r.total_revenue, 0) * 100)::numeric, 2)
        ELSE 0 
    END AS "Tỷ Lệ Chi/Thu (%)",
    CASE 
        WHEN LAG(COALESCE(r.total_revenue, 0)) OVER (ORDER BY m.month_date) > 0 
        THEN ROUND(((COALESCE(r.total_revenue, 0) - LAG(COALESCE(r.total_revenue, 0)) OVER (ORDER BY m.month_date)) 
                    / LAG(COALESCE(r.total_revenue, 0)) OVER (ORDER BY m.month_date) * 100)::numeric, 2)
        ELSE NULL 
    END AS "Tăng Trưởng Thu (%)",
    CASE 
        WHEN LAG(COALESCE(e.total_expense, 0)) OVER (ORDER BY m.month_date) > 0 
        THEN ROUND(((COALESCE(e.total_expense, 0) - LAG(COALESCE(e.total_expense, 0)) OVER (ORDER BY m.month_date)) 
                    / LAG(COALESCE(e.total_expense, 0)) OVER (ORDER BY m.month_date) * 100)::numeric, 2)
        ELSE NULL 
    END AS "Tăng Trưởng Chi (%)"
FROM months m
LEFT JOIN revenue_by_month r ON m.month_date = r.month_date
LEFT JOIN expense_by_month e ON m.month_date = e.month_date
ORDER BY m.month_date;
```

### 📌 Hướng dẫn sử dụng trong Metabase:

#### **Cho Query 2 (Bảng tổng hợp theo tháng):**

1. **Tạo Question mới**: New → Native Query
2. **Paste query** vào editor
3. **Nếu dùng version có tham số năm**:
   - Click vào `{{year}}` → chọn Variable type: **Text**
   - Default value: `2024` (hoặc năm hiện tại)
   - User can change value: ✅ (để filter theo năm)

4. **Visualization Options**:

   **a) Dạng Table (Bảng):**
   - Chọn **Table** → Hiển thị đầy đủ thông tin
   - Format các cột tiền tệ: Click vào column → Formatting → Currency

   **b) Dạng Line Chart (Biểu đồ đường):**
   - Chọn **Line**
   - X-axis: `Tháng` (hoặc `Tháng Số`)
   - Y-axis: `Tổng Thu`, `Tổng Chi`, `Lợi Nhuận`
   - Có thể tạo nhiều series để so sánh

   **c) Dạng Bar Chart (Biểu đồ cột):**
   - Chọn **Bar**
   - X-axis: `Tháng`
   - Y-axis: `Tổng Thu`, `Tổng Chi`
   - Stacked hoặc Grouped tùy ý

   **d) Dạng Area Chart (Biểu đồ vùng):**
   - Chọn **Area**
   - Hiển thị xu hướng tốt hơn

5. **Tùy chỉnh thêm**:
   - **Colors**: Tùy chỉnh màu sắc (xanh cho thu, đỏ cho chi)
   - **Labels**: Hiển thị giá trị trên biểu đồ
   - **Axes**: Format số tiền (VND)

---

## 🎨 GỢI Ý TẠO DASHBOARD TRONG METABASE

### **Dashboard Layout:**
1. **Row 1**: 6 KPI Cards (từ Query 1)
   - Tổng Thu Tháng Này
   - Tổng Chi Tháng Này  
   - Lợi Nhuận
   - Tăng Trưởng Thu (%)
   - Tăng Trưởng Chi (%)
   - Tỷ Lệ Chi/Thu (%)

2. **Row 2**: Bảng tổng hợp theo tháng (Table view)

3. **Row 3**: Biểu đồ xu hướng
   - Line Chart: Thu/Chi/Lợi nhuận theo tháng
   - Hoặc Bar Chart để so sánh

### **Tips:**
- **Filter chung cho Dashboard**: Tạo Dashboard filter cho `năm` để tất cả cards/charts cùng update
- **Auto-refresh**: Bật auto-refresh (mỗi 1 phút hoặc 5 phút) cho dữ liệu real-time
- **Colors scheme**: 
  - Xanh lá (#10B981) cho Thu/Lợi nhuận
  - Đỏ (#EF4444) cho Chi
  - Xanh dương (#3B82F6) cho so sánh

---

## ⚠️ LƯU Ý

1. **Logic tính giá trị**: Query ưu tiên lấy từ `OrderDetail.PriceValue`, nếu không có thì dùng `Order.TotalPricing` (tất cả tên cột đã được chuyển sang PascalCase theo C# convention)
2. **Xử lý NULL**: Tất cả giá trị NULL được chuyển thành 0
3. **IsDeleted**: Chỉ lấy records chưa bị xóa (`IsDeleted IS NOT TRUE`)
4. **Time field**: Dùng `CompleteTime`, nếu NULL thì dùng `StartTime`
5. **Format số**: Các cột tiền tệ nên format trong Metabase với Currency = VND

---

## 🔧 TROUBLESHOOTING

- **Nếu query chạy chậm**: Thêm index trên các cột (tên cột PascalCase):
  - `SF_O_RevenueOrders."CompleteTime"`
  - `SF_O_RevenueOrders."StartTime"`
  - `SF_O_ExpenseOrders."CompleteTime"`
  - `SF_O_ExpenseOrders."StartTime"`
  - `SF_O_RevenueOrderDetails."OrderId"`
  - `SF_O_ExpenseOrderDetails."OrderId"`

- **Nếu thiếu dữ liệu**: Kiểm tra:
  - Có Order không có OrderDetail (dùng TotalPricing)
  - Có OrderDetail không có Order (bỏ qua)
  - Time zone issues với datetime fields

