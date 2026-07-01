# 📊 NHÓM 3: BÁO CÁO THEO KÊNH (CHANNEL ANALYSIS) - QUERIES CHO METABASE

## 🔹 QUERY 3.1: PHÂN TÍCH THEO KÊNH (CHANNEL) - Tổng hợp theo năm

### Mô tả:
Báo cáo tổng thu, tổng chi, lợi nhuận theo từng Channel trong cả năm, kèm tỷ trọng % và Stream của Channel.

### SQL Query:
```sql
-- Sử dụng Metabase Variable: {{year}}
WITH revenue_by_channel AS (
    -- Tổng thu theo Channel (cả năm)
    SELECT 
        c."Id" AS channel_id,
        c."Name" AS channel_name,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue,
        COUNT(DISTINCT ro."Id") AS revenue_order_count
    FROM "SF_C_Channels" c
    LEFT JOIN "SF_C_Streams" s ON s."Id" = c."StreamId" AND s."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM DATE '{{year}}-01-01')
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE c."IsDeleted" IS NOT TRUE
    GROUP BY c."Id", c."Name", s."Name"
),
expense_by_channel AS (
    -- Tổng chi theo Channel (cả năm)
    SELECT 
        c."Id" AS channel_id,
        c."Name" AS channel_name,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense,
        COUNT(DISTINCT eo."Id") AS expense_order_count
    FROM "SF_C_Channels" c
    LEFT JOIN "SF_C_Streams" s ON s."Id" = c."StreamId" AND s."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM DATE '{{year}}-01-01')
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE c."IsDeleted" IS NOT TRUE
    GROUP BY c."Id", c."Name", s."Name"
),
total_summary AS (
    -- Tổng tổng hợp để tính tỷ trọng
    SELECT 
        COALESCE(SUM(rc.total_revenue), 0) AS grand_total_revenue,
        COALESCE(SUM(ec.total_expense), 0) AS grand_total_expense
    FROM revenue_by_channel rc
    FULL OUTER JOIN expense_by_channel ec ON rc.channel_id = ec.channel_id
)
SELECT 
    '{{year}}' AS "Năm",
    COALESCE(r.channel_id, e.channel_id) AS "Channel ID",
    COALESCE(r.channel_name, e.channel_name) AS "Tên Kênh",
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
FULL OUTER JOIN revenue_by_channel r ON TRUE
FULL OUTER JOIN expense_by_channel e ON r.channel_id = e.channel_id
WHERE COALESCE(r.channel_id, e.channel_id) IS NOT NULL
ORDER BY "Lợi Nhuận" DESC;
```

### 📌 Hướng dẫn sử dụng:

1. **Thiết lập Variables**:
   - `{{year}}`: Number/Text, Default: `2024`
   - User can change value: ✅

2. **Visualization**:
   - **Table** - Hiển thị đầy đủ thông tin
   - **Bar Chart** - So sánh các Channel
   - **Pie Chart** - Tỷ trọng thu/chi

---

## 🔹 QUERY 3.2: TOP CHANNEL HIỆU QUẢ NHẤT

### Mô tả:
Top N Channel có lợi nhuận cao nhất trong tháng được chọn.

### SQL Query:
```sql
-- Sử dụng Metabase Variables: {{year}}, {{month}} và {{top_n}} (mặc định 10)
WITH selected_date AS (
    SELECT DATE '{{year}}-{{month}}-01' AS selected_month_start
),
revenue_by_channel AS (
    SELECT 
        c."Id" AS channel_id,
        c."Name" AS channel_name,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue
    FROM selected_date sd
    CROSS JOIN "SF_C_Channels" c
    LEFT JOIN "SF_C_Streams" s ON s."Id" = c."StreamId" AND s."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE c."IsDeleted" IS NOT TRUE
    GROUP BY c."Id", c."Name", s."Name"
),
expense_by_channel AS (
    SELECT 
        c."Id" AS channel_id,
        c."Name" AS channel_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM selected_date sd
    CROSS JOIN "SF_C_Channels" c
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE c."IsDeleted" IS NOT TRUE
    GROUP BY c."Id", c."Name"
),
channel_profit AS (
    SELECT 
        COALESCE(r.channel_id, e.channel_id) AS channel_id,
        COALESCE(r.channel_name, e.channel_name) AS channel_name,
        r.stream_name AS stream_name,
        COALESCE(r.total_revenue, 0) AS total_revenue,
        COALESCE(e.total_expense, 0) AS total_expense,
        (COALESCE(r.total_revenue, 0) - COALESCE(e.total_expense, 0)) AS profit
    FROM revenue_by_channel r
    FULL OUTER JOIN expense_by_channel e ON r.channel_id = e.channel_id
    WHERE COALESCE(r.channel_id, e.channel_id) IS NOT NULL
)
SELECT 
    ROW_NUMBER() OVER (ORDER BY profit DESC) AS "Hạng",
    channel_name AS "Tên Kênh",
    stream_name AS "Tên Luồng",
    total_revenue AS "Tổng Thu",
    total_expense AS "Tổng Chi",
    profit AS "Lợi Nhuận",
    CASE 
        WHEN total_revenue > 0 
        THEN ROUND((profit / total_revenue * 100)::numeric, 2)
        ELSE NULL
    END AS "Tỷ Suất Lợi Nhuận (%)"
FROM channel_profit
WHERE profit > 0  -- Chỉ lấy Channel có lợi nhuận dương
ORDER BY profit DESC
LIMIT {{top_n}};
```

### 📌 Hướng dẫn:

1. **Thiết lập Variables**:
   - `{{year}}`: Number/Text, Default: `2024`
   - `{{month}}`: Number/Text, Default: `10`
   - `{{top_n}}`: Number, Default: `10`

2. **Visualization**: 
   - **Bar Chart** (ngang) - Dễ so sánh
   - **Table** - Hiển thị đầy đủ

---

## 🔹 QUERY 3.3: PHÂN TÍCH CHANNEL THEO STREAM

### Mô tả:
Tổng hợp Channel theo từng Stream để xem phân bổ.

### SQL Query:
```sql
-- Sử dụng Metabase Variables: {{year}} và {{month}}
WITH selected_date AS (
    SELECT DATE '{{year}}-{{month}}-01' AS selected_month_start
),
revenue_by_stream_channel AS (
    SELECT 
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        c."Id" AS channel_id,
        c."Name" AS channel_name,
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
    GROUP BY s."Id", s."Name", c."Id", c."Name"
),
expense_by_stream_channel AS (
    SELECT 
        s."Id" AS stream_id,
        s."Name" AS stream_name,
        c."Id" AS channel_id,
        c."Name" AS channel_name,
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
    GROUP BY s."Id", s."Name", c."Id", c."Name"
)
SELECT 
    TO_CHAR((SELECT selected_month_start FROM selected_date), 'Month YYYY') AS "Tháng",
    COALESCE(r.stream_name, e.stream_name) AS "Tên Luồng",
    COALESCE(r.channel_name, e.channel_name) AS "Tên Kênh",
    COALESCE(r.total_revenue, 0) AS "Tổng Thu",
    COALESCE(e.total_expense, 0) AS "Tổng Chi",
    (COALESCE(r.total_revenue, 0) - COALESCE(e.total_expense, 0)) AS "Lợi Nhuận"
FROM revenue_by_stream_channel r
FULL OUTER JOIN expense_by_stream_channel e ON r.stream_id = e.stream_id AND r.channel_id = e.channel_id
WHERE COALESCE(r.channel_id, e.channel_id) IS NOT NULL
ORDER BY "Tên Luồng", "Lợi Nhuận" DESC;
```

### 📌 Hướng dẫn:

1. **Thiết lập Variables**:
   - `{{year}}`: Number/Text, Default: `2024`
   - `{{month}}`: Number/Text, Default: `10`

2. **Visualization**:
   - **Table** - Hiển thị phân bổ
   - **Grouped Bar Chart** - Stream làm nhóm, Channel làm series

---

## 🔹 QUERY 3.4: HIỆU SUẤT KÊNH - Số lượng Order và Giá trị trung bình

### Mô tả:
Số lượng Order và giá trị trung bình/Order theo từng Channel trong tháng.

### SQL Query:
```sql
-- Sử dụng Metabase Variables: {{year}} và {{month}}
WITH selected_date AS (
    SELECT DATE '{{year}}-{{month}}-01' AS selected_month_start
),
revenue_order_stats AS (
    SELECT 
        c."Id" AS channel_id,
        c."Name" AS channel_name,
        s."Name" AS stream_name,
        COUNT(DISTINCT ro."Id") AS order_count,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue
    FROM selected_date sd
    CROSS JOIN "SF_C_Channels" c
    LEFT JOIN "SF_C_Streams" s ON s."Id" = c."StreamId" AND s."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(ro."CompleteTime", ro."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE c."IsDeleted" IS NOT TRUE
    GROUP BY c."Id", c."Name", s."Name"
),
expense_order_stats AS (
    SELECT 
        c."Id" AS channel_id,
        c."Name" AS channel_name,
        COUNT(DISTINCT eo."Id") AS order_count,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM selected_date sd
    CROSS JOIN "SF_C_Channels" c
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND EXTRACT(YEAR FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(YEAR FROM sd.selected_month_start)
        AND EXTRACT(MONTH FROM COALESCE(eo."CompleteTime", eo."StartTime")) = EXTRACT(MONTH FROM sd.selected_month_start)
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE c."IsDeleted" IS NOT TRUE
    GROUP BY c."Id", c."Name"
)
SELECT 
    TO_CHAR((SELECT selected_month_start FROM selected_date), 'Month YYYY') AS "Tháng",
    COALESCE(r.channel_id, e.channel_id) AS "Channel ID",
    COALESCE(r.channel_name, e.channel_name) AS "Tên Kênh",
    r.stream_name AS "Tên Luồng",
    COALESCE(r.order_count, 0) AS "Số Đơn Thu",
    COALESCE(e.order_count, 0) AS "Số Đơn Chi",
    (COALESCE(r.order_count, 0) + COALESCE(e.order_count, 0)) AS "Tổng Số Đơn",
    COALESCE(r.total_revenue, 0) AS "Tổng Thu",
    COALESCE(e.total_expense, 0) AS "Tổng Chi",
    CASE 
        WHEN COALESCE(r.order_count, 0) > 0 
        THEN ROUND((COALESCE(r.total_revenue, 0) / COALESCE(r.order_count, 0))::numeric, 2)
        ELSE NULL
    END AS "Giá Trị TB/Đơn Thu",
    CASE 
        WHEN COALESCE(e.order_count, 0) > 0 
        THEN ROUND((COALESCE(e.total_expense, 0) / COALESCE(e.order_count, 0))::numeric, 2)
        ELSE NULL
    END AS "Giá Trị TB/Đơn Chi"
FROM revenue_order_stats r
FULL OUTER JOIN expense_order_stats e ON r.channel_id = e.channel_id
WHERE COALESCE(r.channel_id, e.channel_id) IS NOT NULL
ORDER BY "Tổng Số Đơn" DESC;
```

### 📌 Hướng dẫn:

1. **Thiết lập Variables**:
   - `{{year}}`: Number/Text, Default: `2024`
   - `{{month}}`: Number/Text, Default: `10`

2. **Visualization**:
   - **Table** - Hiển thị đầy đủ metrics
   - **Bar Chart** - So sánh số lượng Order hoặc giá trị TB/Order

---

## 🔹 QUERY 3.5: XU HƯỚNG THEO CHANNEL - Time Series

### Mô tả:
Xu hướng thu/chi/lợi nhuận theo từng Channel qua các tháng trong năm. Tách thành 5 queries riêng như Nhóm 2.

### 🔹 QUERY 3.5a: TỔNG THU THEO KÊNH - THEO THÁNG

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
    c."Name" AS "Tên Kênh",
    s."Name" AS "Tên Luồng",
    COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS "Tổng Thu"
FROM months m
CROSS JOIN "SF_C_Channels" c
LEFT JOIN "SF_C_Streams" s ON s."Id" = c."StreamId" AND s."IsDeleted" IS NOT TRUE
LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
LEFT JOIN "SF_O_RevenueOrders" ro ON 
    ro."RevenueItemId" = ri."Id"
    AND ro."IsDeleted" IS NOT TRUE
    AND DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))::date = m.month_date
LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
WHERE c."IsDeleted" IS NOT TRUE
GROUP BY m.month_date, c."Name", s."Name"
ORDER BY m.month_date, c."Name";
```

**Visualization**: Line Chart
- X-axis: `Tháng (Đầy đủ)`
- Series: `Tên Kênh` (hoặc `Tên Luồng` để group)
- Y-axis: `Tổng Thu`

---

### 🔹 QUERY 3.5b: TỔNG CHI THEO KÊNH - THEO THÁNG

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
    c."Name" AS "Tên Kênh",
    s."Name" AS "Tên Luồng",
    COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS "Tổng Chi"
FROM months m
CROSS JOIN "SF_C_Channels" c
LEFT JOIN "SF_C_Streams" s ON s."Id" = c."StreamId" AND s."IsDeleted" IS NOT TRUE
LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
LEFT JOIN "SF_O_ExpenseOrders" eo ON 
    eo."ExpenseItemId" = ei."Id"
    AND eo."IsDeleted" IS NOT TRUE
    AND DATE_TRUNC('month', COALESCE(eo."CompleteTime", eo."StartTime"))::date = m.month_date
LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
WHERE c."IsDeleted" IS NOT TRUE
GROUP BY m.month_date, c."Name", s."Name"
ORDER BY m.month_date, c."Name";
```

**Visualization**: Line Chart
- X-axis: `Tháng (Đầy đủ)`
- Series: `Tên Kênh`
- Y-axis: `Tổng Chi`

---

### 🔹 QUERY 3.5c: LỢI NHUẬN THEO KÊNH - THEO THÁNG

```sql
-- Sử dụng Metabase Variable: {{year}}
WITH months AS (
    SELECT generate_series(
        DATE_TRUNC('year', DATE '{{year}}-01-01'),
        DATE_TRUNC('year', DATE '{{year}}-01-01') + INTERVAL '11 months',
        '1 month'::interval
    )::date AS month_date
),
revenue_by_channel_month AS (
    SELECT 
        m.month_date,
        c."Name" AS channel_name,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue
    FROM months m
    CROSS JOIN "SF_C_Channels" c
    LEFT JOIN "SF_C_Streams" s ON s."Id" = c."StreamId" AND s."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))::date = m.month_date
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE c."IsDeleted" IS NOT TRUE
    GROUP BY m.month_date, c."Name", s."Name"
),
expense_by_channel_month AS (
    SELECT 
        m.month_date,
        c."Name" AS channel_name,
        s."Name" AS stream_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM months m
    CROSS JOIN "SF_C_Channels" c
    LEFT JOIN "SF_C_Streams" s ON s."Id" = c."StreamId" AND s."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND DATE_TRUNC('month', COALESCE(eo."CompleteTime", eo."StartTime"))::date = m.month_date
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE c."IsDeleted" IS NOT TRUE
    GROUP BY m.month_date, c."Name", s."Name"
)
SELECT 
    TO_CHAR(m.month_date, 'YYYY-MM') AS "Tháng",
    TO_CHAR(m.month_date, 'Month YYYY') AS "Tháng (Đầy đủ)",
    EXTRACT(MONTH FROM m.month_date) AS "Tháng Số",
    COALESCE(r.channel_name, e.channel_name) AS "Tên Kênh",
    COALESCE(r.stream_name, e.stream_name) AS "Tên Luồng",
    (COALESCE(r.total_revenue, 0) - COALESCE(e.total_expense, 0)) AS "Lợi Nhuận"
FROM months m
CROSS JOIN "SF_C_Channels" c
LEFT JOIN revenue_by_channel_month r ON m.month_date = r.month_date AND c."Name" = r.channel_name
LEFT JOIN expense_by_channel_month e ON m.month_date = e.month_date AND c."Name" = e.channel_name
LEFT JOIN "SF_C_Streams" s ON s."Id" = c."StreamId" AND s."IsDeleted" IS NOT TRUE
WHERE c."IsDeleted" IS NOT TRUE
ORDER BY m.month_date, "Tên Kênh";
```

**Visualization**: Line Chart
- X-axis: `Tháng (Đầy đủ)`
- Series: `Tên Kênh`
- Y-axis: `Lợi Nhuận`

---

### 🔹 QUERY 3.5d: TĂNG TRƯỞNG THU THEO KÊNH - THEO THÁNG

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
        c."Name" AS channel_name,
        COALESCE(SUM(CASE WHEN rod."PriceValue" IS NOT NULL THEN rod."PriceValue" ELSE ro."TotalPricing" END), 0) AS total_revenue
    FROM months m
    CROSS JOIN "SF_C_Channels" c
    LEFT JOIN "SF_C_RevenueItems" ri ON ri."ChannelId" = c."Id" AND ri."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_RevenueOrders" ro ON 
        ro."RevenueItemId" = ri."Id"
        AND ro."IsDeleted" IS NOT TRUE
        AND DATE_TRUNC('month', COALESCE(ro."CompleteTime", ro."StartTime"))::date = m.month_date
    LEFT JOIN "SF_O_RevenueOrderDetails" rod ON ro."Id" = rod."OrderId" AND rod."IsDeleted" IS NOT TRUE
    WHERE c."IsDeleted" IS NOT TRUE
    GROUP BY m.month_date, c."Name"
)
SELECT 
    TO_CHAR(month_date, 'YYYY-MM') AS "Tháng",
    TO_CHAR(month_date, 'Month YYYY') AS "Tháng (Đầy đủ)",
    EXTRACT(MONTH FROM month_date) AS "Tháng Số",
    channel_name AS "Tên Kênh",
    total_revenue AS "Tổng Thu",
    CASE 
        WHEN LAG(total_revenue) OVER (PARTITION BY channel_name ORDER BY month_date) > 0 
        THEN ROUND(((total_revenue - LAG(total_revenue) OVER (PARTITION BY channel_name ORDER BY month_date)) 
                    / LAG(total_revenue) OVER (PARTITION BY channel_name ORDER BY month_date) * 100)::numeric, 2)
        ELSE NULL
    END AS "Tăng Trưởng Thu (%)"
FROM revenue_data
ORDER BY month_date, channel_name;
```

**Visualization**: Line Chart
- X-axis: `Tháng (Đầy đủ)`
- Series: `Tên Kênh`
- Y-axis: `Tăng Trưởng Thu (%)`

---

### 🔹 QUERY 3.5e: TĂNG TRƯỞNG CHI THEO KÊNH - THEO THÁNG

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
        c."Name" AS channel_name,
        COALESCE(SUM(CASE WHEN eod."PriceValue" IS NOT NULL THEN eod."PriceValue" ELSE eo."TotalPricing" END), 0) AS total_expense
    FROM months m
    CROSS JOIN "SF_C_Channels" c
    LEFT JOIN "SF_C_ExpenseItems" ei ON ei."ChannelId" = c."Id" AND ei."IsDeleted" IS NOT TRUE
    LEFT JOIN "SF_O_ExpenseOrders" eo ON 
        eo."ExpenseItemId" = ei."Id"
        AND eo."IsDeleted" IS NOT TRUE
        AND DATE_TRUNC('month', COALESCE(eo."CompleteTime", eo."StartTime"))::date = m.month_date
    LEFT JOIN "SF_O_ExpenseOrderDetails" eod ON eo."Id" = eod."OrderId" AND eod."IsDeleted" IS NOT TRUE
    WHERE c."IsDeleted" IS NOT TRUE
    GROUP BY m.month_date, c."Name"
)
SELECT 
    TO_CHAR(month_date, 'YYYY-MM') AS "Tháng",
    TO_CHAR(month_date, 'Month YYYY') AS "Tháng (Đầy đủ)",
    EXTRACT(MONTH FROM month_date) AS "Tháng Số",
    channel_name AS "Tên Kênh",
    total_expense AS "Tổng Chi",
    CASE 
        WHEN LAG(total_expense) OVER (PARTITION BY channel_name ORDER BY month_date) > 0 
        THEN ROUND(((total_expense - LAG(total_expense) OVER (PARTITION BY channel_name ORDER BY month_date)) 
                    / LAG(total_expense) OVER (PARTITION BY channel_name ORDER BY month_date) * 100)::numeric, 2)
        ELSE NULL
    END AS "Tăng Trưởng Chi (%)"
FROM expense_data
ORDER BY month_date, channel_name;
```

**Visualization**: Line Chart
- X-axis: `Tháng (Đầy đủ)`
- Series: `Tên Kênh`
- Y-axis: `Tăng Trưởng Chi (%)`

---

### 📌 TÓM TẮT:

**5 Queries TimeSeries riêng biệt:**
- **3.5a**: Tổng Thu theo Kênh - theo Tháng
- **3.5b**: Tổng Chi theo Kênh - theo Tháng
- **3.5c**: Lợi Nhuận theo Kênh - theo Tháng
- **3.5d**: Tăng Trưởng Thu theo Kênh - theo Tháng
- **3.5e**: Tăng Trưởng Chi theo Kênh - theo Tháng

---

## 🎨 GỢI Ý TẠO DASHBOARD

### **Dashboard Layout cho Nhóm 3:**

1. **Row 1**: Filter chung
   - Year picker
   - Month picker

2. **Row 2**: Query 3.1 - Bảng tổng hợp theo Channel (Table)

3. **Row 3**: 
   - Query 3.1 - Pie Chart (Tỷ trọng thu)
   - Query 3.1 - Pie Chart (Tỷ trọng chi)

4. **Row 4**: Query 3.2 - Top Channel (Bar Chart ngang)

5. **Row 5**: Query 3.3 - Phân tích Channel theo Stream (Table hoặc Grouped Bar)

6. **Row 6**: Query 3.4 - Hiệu suất Channel (Table)

7. **Row 7-11**: Query 3.5a-3.5e - TimeSeries (5 Line Charts)

---

## ⚠️ LƯU Ý

1. **Tất cả query đều xử lý trường hợp không có dữ liệu** - sẽ hiển thị 0 thay vì lỗi
2. **Tên cột đã được chuyển sang PascalCase** theo C# convention
3. **Các Channel không có dữ liệu** vẫn sẽ hiển thị (với giá trị 0) để đảm bảo đầy đủ
4. **Performance**: Nếu query chạy chậm, cân nhắc thêm index trên:
   - `SF_C_Channels."StreamId"`
   - `SF_C_RevenueItems."ChannelId"`
   - `SF_C_ExpenseItems."ChannelId"`
   - `SF_O_RevenueOrders."RevenueItemId"`
   - `SF_O_ExpenseOrders."ExpenseItemId"`

