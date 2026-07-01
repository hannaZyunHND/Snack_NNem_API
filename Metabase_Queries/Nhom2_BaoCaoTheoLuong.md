# 📊 NHÓM 2: BÁO CÁO THEO LUỒNG (STREAM ANALYSIS) - QUERIES CHO METABASE

## 🔹 QUERY 2.1: PHÂN TÍCH THEO LUỒNG (STREAM) - Tổng hợp theo tháng

### Mô tả:
Báo cáo tổng thu, tổng chi, lợi nhuận theo từng Stream trong tháng được chọn, kèm tỷ trọng %.

### SQL Query:
```sql
-- Sử dụng Metabase Variables: {{year}} và {{month}}
WITH selected_date AS (
    SELECT DATE '{{year}}-{{month}}-01' AS selected_month_start
),
revenue_by_stream AS (
    -- Tổng thu theo Stream
    SELECT 
        sd.selected_month_start,
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue,
        COUNT(DISTINCT ro."Id") AS revenue_order_count
    FROM selected_date sd
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY sd.selected_month_start, s."Id", s."Name"
),
expense_by_stream AS (
    -- Tổng chi theo Stream
    SELECT 
        sd.selected_month_start,
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense,
        COUNT(DISTINCT eo."Id") AS expense_order_count
    FROM selected_date sd
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY sd.selected_month_start, s."Id", s."Name"
),
total_summary AS (
    -- Tổng tổng hợp để tính tỷ trọng
    SELECT 
        COALESCE(SUM(rs.total_revenue), 0) AS grand_total_revenue,
        COALESCE(SUM(es.total_expense), 0) AS grand_total_expense
    FROM revenue_by_stream rs
    FULL OUTER JOIN expense_by_stream es ON rs.stream_id = es.stream_id
)
SELECT 
    TO_CHAR(sd.selected_month_start, 'Month YYYY') AS "Tháng",
    COALESCE(r.stream_id, e.stream_id) AS "Stream ID",
    COALESCE(r.stream_name, e.stream_name) AS "Tên Luồng",
    COALESCE(r.total_revenue, 0) AS "Tổng Thu",
    COALESCE(e.total_expense, 0) AS "Tổng Chi",
    (COALESCE(r.total_revenue, 0) - COALESCE(e.total_expense, 0)) AS "Lợi Nhuận",
    COALESCE(r.revenue_order_count, 0) AS "Số Đơn Thu",
    COALESCE(e.expense_order_count, 0) AS "Số Đơn Chi",
    CASE 
        WHEN ts.grand_total_revenue > 0 
        THEN ROUND((COALESCE(r.total_revenue, 0) / ts.grand_total_revenue * 100)::numeric, 2)
        ELSE 0
    END AS "Tỷ Trọng Thu (%)",
    CASE 
        WHEN ts.grand_total_expense > 0 
        THEN ROUND((COALESCE(e.total_expense, 0) / ts.grand_total_expense * 100)::numeric, 2)
        ELSE 0
    END AS "Tỷ Trọng Chi (%)",
    CASE 
        WHEN COALESCE(r.total_revenue, 0) > 0 
        THEN ROUND((COALESCE(e.total_expense, 0) / COALESCE(r.total_revenue, 0) * 100)::numeric, 2)
        ELSE NULL
    END AS "Tỷ Lệ Chi/Thu (%)"
FROM selected_date sd
CROSS JOIN total_summary ts
FULL OUTER JOIN revenue_by_stream r ON TRUE
FULL OUTER JOIN expense_by_stream e ON r.stream_id = e.stream_id
WHERE COALESCE(r.stream_id, e.stream_id) IS NOT NULL
ORDER BY "Lợi Nhuận" DESC;
```

### 📌 Hướng dẫn sử dụng trong Metabase:

1. **Tạo Question mới**: New → Native Query
2. **Paste query trên** vào editor
3. **Thiết lập Variables**:
   - `{{year}}`: Variable type: **Number** hoặc **Text**, Default: `2024`
   - `{{month}}`: Variable type: **Number** hoặc **Text**, Default: `10`
   - User can change value: ✅

4. **Visualization Options**:

   **a) Dạng Table (Bảng):**
   - Chọn **Table** → Hiển thị đầy đủ thông tin theo từng Stream
   - Format các cột tiền tệ: Currency (VND)
   - Format các cột %: Percentage

   **b) Dạng Bar Chart (Biểu đồ cột):**
   - Chọn **Bar**
   - X-axis: `Tên Luồng`
   - Y-axis: `Tổng Thu`, `Tổng Chi`, `Lợi Nhuận`
   - Grouped hoặc Stacked tùy ý

   **c) Dạng Pie Chart (Biểu đồ tròn):**
   - Chọn **Pie**
   - Dimension: `Tên Luồng`
   - Metric: `Tỷ Trọng Thu (%)` hoặc `Tỷ Trọng Chi (%)`

   **d) Dạng Scatter Chart:**
   - Hiển thị mối quan hệ giữa Thu và Chi theo Stream

---

## 🔹 QUERY 2.1b: PHÂN TÍCH THEO LUỒNG (STREAM) - Tổng hợp theo năm

### Mô tả:
Báo cáo tổng thu, tổng chi, lợi nhuận theo từng Stream trong cả năm, kèm tỷ trọng %.

### SQL Query:
```sql
-- Sử dụng Metabase Variable: {{year}}
WITH revenue_by_stream AS (
    -- Tổng thu theo Stream (cả năm)
    SELECT 
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue,
        COUNT(DISTINCT ro."Id") AS revenue_order_count
    FROM "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM DATE '{{year}}-01-01')
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY s."Id", s."Name"
),
expense_by_stream AS (
    -- Tổng chi theo Stream (cả năm)
    SELECT 
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense,
        COUNT(DISTINCT eo."Id") AS expense_order_count
    FROM "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM DATE '{{year}}-01-01')
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY s."Id", s."Name"
),
total_summary AS (
    -- Tổng tổng hợp để tính tỷ trọng
    SELECT 
        COALESCE(SUM(rs.total_revenue), 0) AS grand_total_revenue,
        COALESCE(SUM(es.total_expense), 0) AS grand_total_expense
    FROM revenue_by_stream rs
    FULL OUTER JOIN expense_by_stream es ON rs.stream_id = es.stream_id
)
SELECT 
    '{{year}}' AS "Năm",
    COALESCE(r.stream_id, e.stream_id) AS "Stream ID",
    COALESCE(r.stream_name, e.stream_name) AS "Tên Luồng",
    COALESCE(r.total_revenue, 0) AS "Tổng Thu",
    COALESCE(e.total_expense, 0) AS "Tổng Chi",
    (COALESCE(r.total_revenue, 0) - COALESCE(e.total_expense, 0)) AS "Lợi Nhuận",
    COALESCE(r.revenue_order_count, 0) AS "Số Đơn Thu",
    COALESCE(e.expense_order_count, 0) AS "Số Đơn Chi",
    CASE 
        WHEN ts.grand_total_revenue > 0 
        THEN ROUND((COALESCE(r.total_revenue, 0) / ts.grand_total_revenue * 100)::numeric, 2)
        ELSE 0
    END AS "Tỷ Trọng Thu (%)",
    CASE 
        WHEN ts.grand_total_expense > 0 
        THEN ROUND((COALESCE(e.total_expense, 0) / ts.grand_total_expense * 100)::numeric, 2)
        ELSE 0
    END AS "Tỷ Trọng Chi (%)",
    CASE 
        WHEN COALESCE(r.total_revenue, 0) > 0 
        THEN ROUND((COALESCE(e.total_expense, 0) / COALESCE(r.total_revenue, 0) * 100)::numeric, 2)
        ELSE NULL
    END AS "Tỷ Lệ Chi/Thu (%)"
FROM total_summary ts
FULL OUTER JOIN revenue_by_stream r ON TRUE
FULL OUTER JOIN expense_by_stream e ON r.stream_id = e.stream_id
WHERE COALESCE(r.stream_id, e.stream_id) IS NOT NULL
ORDER BY "Lợi Nhuận" DESC;
```

### 📌 Hướng dẫn sử dụng:

1. **Thiết lập Variables**:
   - `{{year}}`: Number/Text, Default: `2024`
   - User can change value: ✅

2. **Visualization**:
   - **Table** - Hiển thị đầy đủ thông tin
   - **Bar Chart** - So sánh các Stream
   - **Pie Chart** - Tỷ trọng thu/chi

---

## 🔹 QUERY 2.2: TOP STREAM CÓ LỢI NHUẬN CAO NHẤT

### Mô tả:
Top N Stream có lợi nhuận cao nhất trong tháng được chọn.

### SQL Query:
```sql
-- Sử dụng Metabase Variables: {{year}}, {{month}} và {{top_n}} (mặc định 10)
WITH selected_date AS (
    SELECT DATE '{{year}}-{{month}}-01' AS selected_month_start
),
revenue_by_stream AS (
    SELECT 
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue
    FROM selected_date sd
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY s."Id", s."Name"
),
expense_by_stream AS (
    SELECT 
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM selected_date sd
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY s."Id", s."Name"
),
stream_profit AS (
    SELECT 
        COALESCE(r.stream_id, e.stream_id) AS stream_id,
        COALESCE(r.stream_name, e.stream_name) AS stream_name,
        COALESCE(r.total_revenue, 0) AS total_revenue,
        COALESCE(e.total_expense, 0) AS total_expense,
        (COALESCE(r.total_revenue, 0) - COALESCE(e.total_expense, 0)) AS profit
    FROM revenue_by_stream r
    FULL OUTER JOIN expense_by_stream e ON r.stream_id = e.stream_id
    WHERE COALESCE(r.stream_id, e.stream_id) IS NOT NULL
)
SELECT 
    ROW_NUMBER() OVER (ORDER BY profit DESC) AS "Hạng",
    stream_name AS "Tên Luồng",
    total_revenue AS "Tổng Thu",
    total_expense AS "Tổng Chi",
    profit AS "Lợi Nhuận",
    CASE 
        WHEN total_revenue > 0 
        THEN ROUND((profit / total_revenue * 100)::numeric, 2)
        ELSE NULL
    END AS "Tỷ Suất Lợi Nhuận (%)"
FROM stream_profit
WHERE profit > 0  -- Chỉ lấy Stream có lợi nhuận dương
ORDER BY profit DESC
LIMIT {{top_n}};
```

### 📌 Hướng dẫn sử dụng:

1. **Thiết lập Variables**:
   - `{{year}}`: Number/Text, Default: `2024`
   - `{{month}}`: Number/Text, Default: `10`
   - `{{top_n}}`: Number, Default: `10` (số lượng Stream muốn hiển thị)

2. **Visualization**: 
   - **Bar Chart** (ngang) - Dễ so sánh
   - **Table** - Hiển thị đầy đủ thông tin

---

## 🔹 QUERY 2.3: SO SÁNH STREAM - Tháng Này vs Tháng Trước (Tăng Trưởng)

### Mô tả:
So sánh các Stream giữa tháng được chọn và tháng trước, hiển thị tăng trưởng.

### SQL Query:
```sql
-- Sử dụng Metabase Variables: {{year}} và {{month}}
WITH selected_date AS (
    SELECT DATE '{{year}}-{{month}}-01' AS selected_month_start
),
current_month_revenue AS (
    -- Thu tháng hiện tại
    SELECT 
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue
    FROM selected_date sd
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY s."Id", s."Name"
),
current_month_expense AS (
    -- Chi tháng hiện tại
    SELECT 
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM selected_date sd
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY s."Id", s."Name"
),
previous_month_revenue AS (
    -- Thu tháng trước
    SELECT 
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue
    FROM selected_date sd
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start - INTERVAL '1 month')
        AND EXTRACT(MONTH FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start - INTERVAL '1 month')
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY s."Id", s."Name"
),
previous_month_expense AS (
    -- Chi tháng trước
    SELECT 
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM selected_date sd
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start - INTERVAL '1 month')
        AND EXTRACT(MONTH FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start - INTERVAL '1 month')
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY s."Id", s."Name"
),
current_month_summary AS (
    SELECT 
        COALESCE(cr.stream_id, ce.stream_id) AS stream_id,
        COALESCE(cr.stream_name, ce.stream_name) AS stream_name,
        COALESCE(cr.total_revenue, 0) AS revenue,
        COALESCE(ce.total_expense, 0) AS expense,
        (COALESCE(cr.total_revenue, 0) - COALESCE(ce.total_expense, 0)) AS profit
    FROM current_month_revenue cr
    FULL OUTER JOIN current_month_expense ce ON cr.stream_id = ce.stream_id
),
previous_month_summary AS (
    SELECT 
        COALESCE(pr.stream_id, pe.stream_id) AS stream_id,
        COALESCE(pr.stream_name, pe.stream_name) AS stream_name,
        COALESCE(pr.total_revenue, 0) AS revenue,
        COALESCE(pe.total_expense, 0) AS expense,
        (COALESCE(pr.total_revenue, 0) - COALESCE(pe.total_expense, 0)) AS profit
    FROM previous_month_revenue pr
    FULL OUTER JOIN previous_month_expense pe ON pr.stream_id = pe.stream_id
)
SELECT 
    TO_CHAR((SELECT selected_month_start FROM selected_date), 'Month YYYY') AS "Tháng Này",
    TO_CHAR((SELECT selected_month_start FROM selected_date - INTERVAL '1 month'), 'Month YYYY') AS "Tháng Trước",
    COALESCE(c.stream_id, p.stream_id) AS "Stream ID",
    COALESCE(c.stream_name, p.stream_name) AS "Tên Luồng",
    c.revenue AS "Thu Tháng Này",
    p.revenue AS "Thu Tháng Trước",
    (c.revenue - p.revenue) AS "Chênh Lệch Thu",
    CASE 
        WHEN p.revenue > 0 
        THEN ROUND(((c.revenue - p.revenue) / p.revenue * 100)::numeric, 2)
        ELSE NULL
    END AS "Tăng Trưởng Thu (%)",
    c.expense AS "Chi Tháng Này",
    p.expense AS "Chi Tháng Trước",
    (c.expense - p.expense) AS "Chênh Lệch Chi",
    CASE 
        WHEN p.expense > 0 
        THEN ROUND(((c.expense - p.expense) / p.expense * 100)::numeric, 2)
        ELSE NULL
    END AS "Tăng Trưởng Chi (%)",
    c.profit AS "Lợi Nhuận Tháng Này",
    p.profit AS "Lợi Nhuận Tháng Trước",
    (c.profit - p.profit) AS "Chênh Lệch Lợi Nhuận",
    CASE 
        WHEN p.profit > 0 
        THEN ROUND(((c.profit - p.profit) / p.profit * 100)::numeric, 2)
        ELSE NULL
    END AS "Tăng Trưởng Lợi Nhuận (%)"
FROM current_month_summary c
FULL OUTER JOIN previous_month_summary p ON c.stream_id = p.stream_id
WHERE COALESCE(c.stream_id, p.stream_id) IS NOT NULL
ORDER BY "Tăng Trưởng Lợi Nhuận (%)" DESC NULLS LAST;
```

### 📌 Hướng dẫn sử dụng:

1. **Thiết lập Variables**:
   - `{{year}}`: Number/Text, Default: `2024`
   - `{{month}}`: Number/Text, Default: `10`

2. **Visualization**:
   - **Table** - Hiển thị đầy đủ so sánh
   - **Bar Chart** (Grouped) - So sánh trực quan giữa 2 tháng
   - **Waterfall Chart** (nếu Metabase hỗ trợ) - Hiển thị chênh lệch

---

## 🔹 QUERY 2.4: PHÂN TÍCH STREAM THEO THỜI GIAN (Time Series)

### Mô tả:
Tách thành 5 queries riêng biệt cho TimeSeries để dễ visualize và tránh phức tạp khi group. Mỗi query focus vào 1 metric cụ thể.
### 🔹 QUERY 2.4a: TỔNG THU THEO LUỒNG - THEO THÁNG

```sql
-- Sử dụng Metabase Variable: {{year}}
WITH months AS (
    SELECT generate_series(
        DATE_TRUNC('year', DATE '{{year}}-01-01'),
        DATE_TRUNC('year', DATE '{{year}}-01-01') + INTERVAL '11 months',
        '1 month'::interval
    )::date AS month_date
)
SELECT 
    TO_CHAR(m.month_date, 'YYYY-MM') AS "Tháng",
    TO_CHAR(m.month_date, 'Month YYYY') AS "Tháng (Đầy đủ)",
    EXTRACT(MONTH FROM m.month_date) AS "Tháng Số",
    s."Name" AS "Tên Luồng",
    COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS "Tổng Thu"
FROM months m
CROSS JOIN "SF_C_Streams" s
LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
LEFT JOIN "SF_O_RevenueOrders" ro ON 
    ro."RevenueItemId" = ri."Id"
    AND ro."IsDeleted" IS NOT TRUE
    AND DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))::date = m.month_date
LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
WHERE s."IsDeleted" IS NOT TRUE
GROUP BY m.month_date, s."Name"
ORDER BY m.month_date, s."Name";
```

**Visualization**: Line Chart
- X-axis: `Tháng (Đầy đủ)`
- Series: `Tên Luồng`
- Y-axis: `Tổng Thu`

---

### 🔹 QUERY 2.4b: TỔNG CHI THEO LUỒNG - THEO THÁNG

```sql
-- Sử dụng Metabase Variable: {{year}}
WITH months AS (
    SELECT generate_series(
        DATE_TRUNC('year', DATE '{{year}}-01-01'),
        DATE_TRUNC('year', DATE '{{year}}-01-01') + INTERVAL '11 months',
        '1 month'::interval
    )::date AS month_date
)
SELECT 
    TO_CHAR(m.month_date, 'YYYY-MM') AS "Tháng",
    TO_CHAR(m.month_date, 'Month YYYY') AS "Tháng (Đầy đủ)",
    EXTRACT(MONTH FROM m.month_date) AS "Tháng Số",
    s."Name" AS "Tên Luồng",
    COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS "Tổng Chi"
FROM months m
CROSS JOIN "SF_C_Streams" s
LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
LEFT JOIN "SF_O_ExpenseOrders" eo ON 
    eo."ExpenseItemId" = ei."Id"
    AND eo."IsDeleted" IS NOT TRUE
    AND DATE_TRUNC('month', COALESCE(eo."CompleteTime", eo."StartTime"))::date = m.month_date
LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
WHERE s."IsDeleted" IS NOT TRUE
GROUP BY m.month_date, s."Name"
ORDER BY m.month_date, s."Name";
```

**Visualization**: Line Chart
- X-axis: `Tháng (Đầy đủ)`
- Series: `Tên Luồng`
- Y-axis: `Tổng Chi`

---

### 🔹 QUERY 2.4c: LỢI NHUẬN THEO LUỒNG - THEO THÁNG

```sql
-- Sử dụng Metabase Variable: {{year}}
WITH months AS (
    SELECT generate_series(
        DATE_TRUNC('year', DATE '{{year}}-01-01'),
        DATE_TRUNC('year', DATE '{{year}}-01-01') + INTERVAL '11 months',
        '1 month'::interval
    )::date AS month_date
),
revenue_by_stream_month AS (
    SELECT 
        m.month_date,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue
    FROM months m
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))::date = m.month_date
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY m.month_date, s."Name"
),
expense_by_stream_month AS (
    SELECT 
        m.month_date,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM months m
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND DATE_TRUNC('month', COALESCE(eo."CompleteTime", eo."StartTime"))::date = m.month_date
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY m.month_date, s."Name"
)
SELECT 
    TO_CHAR(m.month_date, 'YYYY-MM') AS "Tháng",
    TO_CHAR(m.month_date, 'Month YYYY') AS "Tháng (Đầy đủ)",
    EXTRACT(MONTH FROM m.month_date) AS "Tháng Số",
    COALESCE(r.stream_name, e.stream_name) AS "Tên Luồng",
    (COALESCE(r.total_revenue, 0) - COALESCE(e.total_expense, 0)) AS "Lợi Nhuận"
FROM months m
CROSS JOIN "SF_C_Streams" s
LEFT JOIN revenue_by_stream_month r ON m.month_date = r.month_date AND s."Name" = r.stream_name
LEFT JOIN expense_by_stream_month e ON m.month_date = e.month_date AND s."Name" = e.stream_name
WHERE s."IsDeleted" IS NOT TRUE
ORDER BY m.month_date, "Tên Luồng";
```

**Visualization**: Line Chart
- X-axis: `Tháng (Đầy đủ)`
- Series: `Tên Luồng`
- Y-axis: `Lợi Nhuận`

---

### 🔹 QUERY 2.4d: TĂNG TRƯỞNG THU THEO LUỒNG - THEO THÁNG

```sql
-- Sử dụng Metabase Variable: {{year}}
WITH months AS (
    SELECT generate_series(
        DATE_TRUNC('year', DATE '{{year}}-01-01'),
        DATE_TRUNC('year', DATE '{{year}}-01-01') + INTERVAL '11 months',
        '1 month'::interval
    )::date AS month_date
),
revenue_data AS (
    SELECT 
        m.month_date,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue
    FROM months m
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))::date = m.month_date
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY m.month_date, s."Name"
)
SELECT 
    TO_CHAR(month_date, 'YYYY-MM') AS "Tháng",
    TO_CHAR(month_date, 'Month YYYY') AS "Tháng (Đầy đủ)",
    EXTRACT(MONTH FROM month_date) AS "Tháng Số",
    stream_name AS "Tên Luồng",
    total_revenue AS "Tổng Thu",
    LAG(total_revenue) OVER (PARTITION BY stream_name ORDER BY month_date) AS "Tổng Thu Tháng Trước",
    (total_revenue - LAG(total_revenue) OVER (PARTITION BY stream_name ORDER BY month_date)) AS "Chênh Lệch Thu",
    CASE 
        WHEN LAG(total_revenue) OVER (PARTITION BY stream_name ORDER BY month_date) > 0 
        THEN ROUND(((total_revenue - LAG(total_revenue) OVER (PARTITION BY stream_name ORDER BY month_date)) 
                    / LAG(total_revenue) OVER (PARTITION BY stream_name ORDER BY month_date) * 100)::numeric, 2)
        ELSE NULL
    END AS "Tăng Trưởng Thu (%)"
FROM revenue_data
ORDER BY month_date, stream_name;
```

**Visualization**: Line Chart
- X-axis: `Tháng (Đầy đủ)`
- Series: `Tên Luồng`
- Y-axis: `Tăng Trưởng Thu (%)`

---

### 🔹 QUERY 2.4e: TĂNG TRƯỞNG CHI THEO LUỒNG - THEO THÁNG

```sql
-- Sử dụng Metabase Variable: {{year}}
WITH months AS (
    SELECT generate_series(
        DATE_TRUNC('year', DATE '{{year}}-01-01'),
        DATE_TRUNC('year', DATE '{{year}}-01-01') + INTERVAL '11 months',
        '1 month'::interval
    )::date AS month_date
),
expense_data AS (
    SELECT 
        m.month_date,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM months m
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND DATE_TRUNC('month', COALESCE(eo."CompleteTime", eo."StartTime"))::date = m.month_date
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY m.month_date, s."Name"
)
SELECT 
    TO_CHAR(month_date, 'YYYY-MM') AS "Tháng",
    TO_CHAR(month_date, 'Month YYYY') AS "Tháng (Đầy đủ)",
    EXTRACT(MONTH FROM month_date) AS "Tháng Số",
    stream_name AS "Tên Luồng",
    total_expense AS "Tổng Chi",
    LAG(total_expense) OVER (PARTITION BY stream_name ORDER BY month_date) AS "Tổng Chi Tháng Trước",
    (total_expense - LAG(total_expense) OVER (PARTITION BY stream_name ORDER BY month_date)) AS "Chênh Lệch Chi",
    CASE 
        WHEN LAG(total_expense) OVER (PARTITION BY stream_name ORDER BY month_date) > 0 
        THEN ROUND(((total_expense - LAG(total_expense) OVER (PARTITION BY stream_name ORDER BY month_date)) 
                    / LAG(total_expense) OVER (PARTITION BY stream_name ORDER BY month_date) * 100)::numeric, 2)
        ELSE NULL
    END AS "Tăng Trưởng Chi (%)"
FROM expense_data
ORDER BY month_date, stream_name;
```

**Visualization**: Line Chart
- X-axis: `Tháng (Đầy đủ)`
- Series: `Tên Luồng`
- Y-axis: `Tăng Trưởng Chi (%)`

---

### 📌 TÓM TẮT:

**5 Queries riêng biệt:**
- **2.4a**: Tổng Thu theo Luồng - theo Tháng
- **2.4b**: Tổng Chi theo Luồng - theo Tháng
- **2.4c**: Lợi Nhuận theo Luồng - theo Tháng
- **2.4d**: Tăng Trưởng Thu theo Luồng - theo Tháng
- **2.4e**: Tăng Trưởng Chi theo Luồng - theo Tháng

**Mỗi query:**
- Đơn giản, chỉ focus vào 1 metric
- Dễ visualize với Line Chart
- Series = `Tên Luồng` → Mỗi Stream = 1 line
- Đặt tất cả trên Dashboard để xem tổng thể

---

## 🔹 QUERY 2.5: HEATMAP - BIỂU ĐỒ NHIỆT (Thông minh hơn cho nhiều Streams)

### Mô tả:
Heatmap hiển thị giá trị theo màu sắc, giúp so sánh tất cả Streams cùng lúc một cách trực quan. Rất phù hợp khi có nhiều Streams (5+) và nhiều tháng.

### SQL Query (Format cho Heatmap):
```sql
-- Sử dụng Metabase Variable: {{year}}
WITH months AS (
    SELECT generate_series(
        DATE_TRUNC('year', DATE '{{year}}-01-01'),
        DATE_TRUNC('year', DATE '{{year}}-01-01') + INTERVAL '11 months',
        '1 month'::interval
    )::date AS month_date
),
revenue_by_stream_month AS (
    SELECT 
        m.month_date,
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue
    FROM months m
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))::date = m.month_date
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY m.month_date, s."Id", s."Name"
),
expense_by_stream_month AS (
    SELECT 
        m.month_date,
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM months m
    CROSS JOIN "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND DATE_TRUNC('month', COALESCE(eo."CompleteTime", eo."StartTime"))::date = m.month_date
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY m.month_date, s."Id", s."Name"
)
SELECT 
    TO_CHAR(m.month_date, 'MM') AS "Tháng (Số)",
    TO_CHAR(m.month_date, 'Month') AS "Tháng (Tên)",
    COALESCE(r.stream_name, e.stream_name) AS "Tên Luồng",
    COALESCE(r.total_revenue, 0) AS "Tổng Thu",
    COALESCE(e.total_expense, 0) AS "Tổng Chi",
    (COALESCE(r.total_revenue, 0) - COALESCE(e.total_expense, 0)) AS "Lợi Nhuận"
FROM months m
CROSS JOIN "SF_C_Streams" s
LEFT JOIN revenue_by_stream_month r ON m.month_date = r.month_date AND s."Id" = r.stream_id
LEFT JOIN expense_by_stream_month e ON m.month_date = e.month_date AND s."Id" = e.stream_id
WHERE s."IsDeleted" IS NOT TRUE
ORDER BY "Tháng (Số)", "Tên Luồng";
```

### 📌 Hướng dẫn sử dụng Heatmap:

1. **Visualization: Table với Conditional Formatting**
   - Chọn **Table**
   - Format cột `Lợi Nhuận` (hoặc Thu/Chi) → Conditional Formatting
   - Color scale: Xanh = cao, Đỏ = thấp
   - Dễ thấy Stream nào tốt, tháng nào có vấn đề

2. **Pivot Table với Conditional Formatting (Tốt nhất cho Heatmap)**
   - Visualization: **Table** → Bật Pivot
   - Rows: `Tháng (Tên)` 
   - Columns: `Tên Luồng`
   - Values: `Lợi Nhuận`
   - Format → Conditional Formatting → Color scale
   - Kết quả: Bảng 12 tháng × 5 Streams với màu sắc, rất dễ đọc!

3. **Ưu điểm Heatmap:**
   - ✅ So sánh tất cả Streams cùng lúc
   - ✅ Dễ phát hiện patterns, outliers
   - ✅ Không cần nhiều line charts rối mắt
   - ✅ Xem được cả năm trong 1 bảng

---

## 🔹 QUERY 2.6: SMALL MULTIPLES (Sparklines) - Mỗi Stream 1 Mini Chart

### Mô tả:
Hiển thị tóm tắt cho mỗi Stream với sparkline và key metrics. Phù hợp cho dashboard tổng quan.

### SQL Query:
```sql
-- Sử dụng Metabase Variable: {{year}}
WITH stream_summary AS (
    SELECT 
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END) AS total_revenue,
        SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END) AS total_expense,
        COUNT(DISTINCT DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))) AS months_with_data
    FROM "SF_C_Streams" s
    LEFT JOIN "SF_C_Channels" c ON c."StreamId" = s."Id" AND c."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM DATE '{{year}}-01-01')
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM DATE '{{year}}-01-01')
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE s."IsDeleted" IS NOT TRUE
    GROUP BY s."Id", s."Name"
)
SELECT 
    stream_name AS "Tên Luồng",
    COALESCE(total_revenue, 0) AS "Tổng Thu Năm",
    COALESCE(total_expense, 0) AS "Tổng Chi Năm",
    (COALESCE(total_revenue, 0) - COALESCE(total_expense, 0)) AS "Lợi Nhuận Năm",
    CASE 
        WHEN total_revenue > 0 
        THEN ROUND(((total_revenue - total_expense) / total_revenue * 100)::numeric, 2)
        ELSE NULL
    END AS "Biên Lợi Nhuận (%)",
    COALESCE(months_with_data, 0) AS "Số Tháng Có Dữ Liệu"
FROM stream_summary
ORDER BY "Lợi Nhuận Năm" DESC;
```

### 📌 Hướng dẫn:
- Dùng **Table** với format đẹp
- Hoặc **Number cards** cho mỗi Stream
- Kết hợp với Query 2.4 để có sparkline (nếu Metabase hỗ trợ)

---

## 💡 CÁC CÁCH BIỂU DIỄN THÔNG MINH HƠN - TÓM TẮT:

### ✅ **1. Heatmap (Khuyến nghị nhất)**
- **Query 2.5**: Pivot Table với Conditional Formatting
- **Ưu điểm**: So sánh tất cả Streams cùng lúc, dễ thấy patterns
- **Phù hợp**: Khi có nhiều Streams (5+)

### ✅ **2. Stacked Area Chart**
- Dùng Query 2.4, chọn **Area Chart** thay vì Line Chart
- **Ưu điểm**: Thấy tổng + từng phần, dễ so sánh tỷ trọng
- **Phù hợp**: Muốn thấy tổng thể + breakdown

### ✅ **3. Multi-line với Color Coding**
- Query 2.4, Line Chart với Series = Tên Luồng
- Tùy chỉnh màu sắc rõ ràng, dùng legend
- **Ưu điểm**: Thấy xu hướng rõ ràng
- **Nhược điểm**: Có thể rối với nhiều Streams

### ✅ **4. Small Multiples**
- Tạo 5 charts nhỏ, mỗi chart 1 Stream
- **Ưu điểm**: Mỗi Stream riêng biệt, dễ focus
- **Phù hợp**: Dashboard tổng quan

### ✅ **5. Combo: Summary Table + Detail Chart**
- Table tổng hợp (Query 2.1) + 1 chart detail khi click vào Stream
- **Ưu điểm**: Vừa tổng quan vừa chi tiết

---

## 🎯 KHUYẾN NGHỊ:

**Cho 5 Streams, tôi khuyến nghị:**
1. **Heatmap (Query 2.5)** - Để xem tổng thể
2. **Stacked Area Chart (Query 2.4)** - Để xem xu hướng và tỷ trọng
3. **Summary Table (Query 2.6)** - Để xem key metrics

Đặt cả 3 trên Dashboard để có cái nhìn toàn diện!

---

## 🎨 GỢI Ý TẠO DASHBOARD

### **Dashboard Layout cho Nhóm 2:**

1. **Row 1**: Filter chung
   - Year picker
   - Month picker

2. **Row 2**: Query 2.1 - Bảng tổng hợp theo Stream (Table)

3. **Row 3**: 
   - Query 2.1 - Pie Chart (Tỷ trọng thu)
   - Query 2.1 - Pie Chart (Tỷ trọng chi)

4. **Row 4**: Query 2.2 - Top Stream (Bar Chart ngang)

5. **Row 5**: Query 2.3 - So sánh Stream (Table hoặc Bar Chart grouped)

6. **Row 6**: Query 2.4 - Xu hướng theo thời gian (Line Chart multi-series)

---

## ⚠️ LƯU Ý

1. **Tất cả query đều xử lý trường hợp không có dữ liệu** - sẽ hiển thị 0 thay vì lỗi
2. **Tên cột đã được chuyển sang PascalCase** theo C# convention
3. **Các Stream không có dữ liệu** vẫn sẽ hiển thị (với giá trị 0) để đảm bảo đầy đủ
4. **Performance**: Nếu query chạy chậm, cân nhắc thêm index trên:
   - `SF_C_Channels."StreamId"`
   - `SF_C_RevenueItems."ChannelId"`
   - `SF_C_ExpenseItems."ChannelId"`
   - `SF_O_RevenueOrders."RevenueItemId"`
   - `SF_O_ExpenseOrders."ExpenseItemId"`

