# BẾP THAN BBQ — Nướng ngon – Tròn vị Việt

Website thương mại cho nhà hàng nướng than hoa Việt Nam **BẾP THAN BBQ**, xây dựng trên nền tảng **ASP.NET Core MVC (.NET 10, C#)**, **Entity Framework Core**, **ASP.NET Core Identity**, **SQL Server**, kết hợp **HTML5 / CSS3 / Vanilla ES6 JavaScript / Bootstrap 5 / Chart.js**.

---

## 1. Hệ thống nhận diện & Phong cách thiết kế (*Premium Vietnamese BBQ*)

- **Bảng màu thương hiệu:**
  - Charcoal Black: `#171717`
  - Brick Red: `#9D3427`
  - Gold: `#C99B54`
  - Warm Cream: `#F2E8D8`
  - White: `#FFFFFF`
- **Typography:** `Playfair Display` (tiêu đề) & `Be Vietnam Pro` (nội dung & UI).
- **Trải nghiệm & Animation:** Hạt than hồng trên Hero, Hero Ken Burns motion, Scroll Reveal (`IntersectionObserver`), Animated Counters, Sticky Glass Header, AJAX Cart & Voucher realtime, hỗ trợ `prefers-reduced-motion`.

---

## 2. Cấu trúc thư mục chính

```text
e:\cnet\bbq\
├── BepThanBBQ.slnx
├── README.md
└── src/
    └── BepThanBBQ.Web/
        ├── Program.cs
        ├── appsettings.json
        ├── Constants/                 # AppRoles, SettingKeys
        ├── Helpers/                   # VnTime, SlugHelper, CartSessionHelper, DisplayFormatHelper
        ├── Data/
        │   ├── ApplicationDbContext.cs
        │   ├── Configurations/        # Fluent API (precision, indexes, DeleteBehavior)
        │   ├── Migrations/            # InitialCreate
        │   └── Seed/DbInitializer.cs  # Seeder idempotent
        ├── Models/
        │   ├── Entities/              # 12 domain entities
        │   ├── Enums/                 # AppEnums
        │   └── ViewModels/            # ViewModels tách biệt theo module & Admin
        ├── Services/                  # Setting, FileUpload, Promotion, Cart, Order, Reservation
        ├── ViewComponents/            # HeaderViewComponent, FooterViewComponent
        ├── Controllers/               # Home, Menu, Reservation, Cart, Checkout, Account, Promotion, Contact
        ├── Areas/Admin/
        │   ├── Controllers/           # 10 Admin Controllers
        │   └── Views/                 # _AdminLayout & 10 module Views
        ├── Views/                     # 13 luồng khách hàng & trang lỗi 404/500
        └── wwwroot/
            ├── css/                   # tokens, base, components, animations, site, admin
            ├── js/                    # site, cart, menu, reservation, checkout, admin
            ├── images/                # brand SVG, hero, dishes
            ├── lib/                   # Bootstrap 5, jQuery Validation, Chart.js 4.4.4
            └── robots.txt
```

---

## 3. Hướng dẫn cài đặt & khởi chạy

### Yêu cầu môi trường
- **.NET SDK 10.0** trở lên
- **SQL Server** (`.\SQLEXPRESS` hoặc LocalDB)
- **EF Core CLI** (`dotnet-ef`)

### Các bước chạy dự án
1. Kiểm tra chuỗi kết nối trong `src/BepThanBBQ.Web/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.\\SQLEXPRESS;Database=BepThanBBQDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```
2. Áp dụng Migration lên SQL Server:
   ```powershell
   dotnet ef database update --project src/BepThanBBQ.Web --startup-project src/BepThanBBQ.Web
   ```
3. Build và khởi chạy ứng dụng:
   ```powershell
   dotnet build BepThanBBQ.slnx
   dotnet run --project src/BepThanBBQ.Web
   ```
4. Khi khởi chạy lần đầu, `DbInitializer.SeedAsync` tự động tạo dữ liệu mẫu idempotent (Roles, tài khoản mẫu, 7 danh mục, 21 món ăn, 12 bàn ăn, 3 mã khuyến mãi, 15 cài đặt hệ thống, đơn hàng & lịch đặt bàn mẫu).

---

## 4. Tài khoản & Mã khuyến mãi mẫu

| Vai trò | Email | Mật khẩu | Phạm vi |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@bepthanbbq.vn` | `Admin@123` | Toàn quyền website + 10/10 phân hệ `/Admin` |
| **Staff** | `nhanvien@bepthanbbq.vn` | `Staff@123` | Vận hành `/Admin` (trừ Nhân viên & Cài đặt) |
| **Customer** | `khachhang@bepthanbbq.vn` | `Customer@123` | Đặt món, đặt bàn, hồ sơ & lịch sử |

**Mã khuyến mãi mẫu:** `CHAOBAN15` (giảm 15% tối đa 120.000đ, đơn từ 300.000đ), `THANHOA100` (giảm 100.000đ, đơn từ 800.000đ), `FREESHIPBBQ` (giảm 30.000đ, đơn từ 250.000đ).

---

## 5. Danh mục đường dẫn chính

### Website Khách Hàng (13 trang / luồng)
- Trang chủ: `/`
- Thực đơn: `/thuc-don`
- Chi tiết món ăn: `/thuc-don/{slug}`
- Đặt bàn & Tra cứu: `/dat-ban`, `/dat-ban/tra-cuu`
- Giỏ hàng: `/gio-hang`
- Thanh toán & Xác nhận: `/thanh-toan`, `/thanh-toan/thanh-cong/{orderCode}`
- Đăng nhập / Đăng ký: `/Account/Login`, `/Account/Register`
- Tài khoản cá nhân: `/Account/Profile`
- Lịch sử đơn hàng & Đặt bàn: `/Account/Orders`, `/Account/Reservations`
- Giới thiệu: `/gioi-thieu`
- Khuyến mãi: `/khuyen-mai`
- Liên hệ: `/lien-he`
- SEO: `/robots.txt`, `/sitemap.xml`

### Hệ Thống Quản Trị Admin (`Areas/Admin` — 10 phân hệ)
1. Dashboard: `/Admin`
2. Quản lý món ăn: `/Admin/Dishes`
3. Quản lý danh mục: `/Admin/Categories`
4. Quản lý đơn hàng & In hóa đơn: `/Admin/Orders`, `/Admin/Orders/Print/{id}`
5. Quản lý đặt bàn: `/Admin/Reservations`
6. Quản lý khách hàng: `/Admin/Customers`
7. Quản lý nhân viên *(chỉ Admin)*: `/Admin/Staff`
8. Quản lý khuyến mãi: `/Admin/Promotions`
9. Báo cáo doanh thu & Xuất CSV: `/Admin/Reports`, `/Admin/Reports/ExportCsv`
10. Cài đặt hệ thống & Tin nhắn liên hệ *(chỉ Admin)*: `/Admin/Settings`

---

## 6. Lưu ý triển khai Production

- Đổi mật khẩu mặc định của tài khoản `admin@bepthanbbq.vn` và `nhanvien@bepthanbbq.vn` trước khi đưa lên môi trường thật.
- Cấu hình chuỗi kết nối SQL Server qua biến môi trường (`ConnectionStrings__DefaultConnection`) hoặc User Secrets / Key Vault thay vì lưu mật khẩu trong `appsettings.json`.
- Thiết lập chứng chỉ HTTPS hợp lệ và cấu hình domain chính thức trong `robots.txt` nếu cần đường dẫn tuyệt đối cho `Sitemap`.


## Nâng cấp đánh giá và chatbot Gemini

Xem `HUONG_DAN_NANG_CAP.txt` để cập nhật SQL, cấu hình User Secrets và kiểm thử.
