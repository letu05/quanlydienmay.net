# 📊 BÁO CÁO ĐỒ ÁN — HỆ THỐNG QUẢN LÝ ĐIỆN MÁY

> **Môn học:** Phát triển ứng dụng Web  
> **Giảng viên hướng dẫn:** *(điền tên GV)*  
> **Thời gian:** Tháng 06 – 07 / 2026

---

---

## 📌 SLIDE 1 — GIỚI THIỆU HỆ THỐNG

### 🏬 Hệ Thống Quản Lý Cửa Hàng Điện Máy

> Ứng dụng Web quản lý bán hàng trực tuyến cho cửa hàng điện máy, hỗ trợ quản trị viên vận hành và khách hàng mua sắm tiện lợi.

| Thông tin | Chi tiết |
|---|---|
| **Tên hệ thống** | QuanLyDienMay_MVC |
| **Nền tảng** | Ứng dụng Web (ASP.NET Core MVC) |
| **Cơ sở dữ liệu** | SQL Server |
| **Mô hình** | MVC (Model – View – Controller) |
| **Trạng thái** | ✅ Hoàn thành phiên bản 1.0 |

**Điểm nổi bật:**
- 🛒 Mua sắm trực tuyến với giỏ hàng & thanh toán
- 👥 Phân quyền Admin / Staff / Khách hàng
- 📊 Dashboard thống kê doanh thu theo thời gian thực
- 🔒 Bảo mật với Cookie Authentication + BCrypt

---

---

## 📌 SLIDE 2 — NHÓM THỰC HIỆN

### 👥 Thành Viên Nhóm (5 người)

| STT | Họ và Tên | MSSV | Vai trò | Công việc chính |
|:---:|---|---|---|---|
| 1 | *(Họ tên TV1)* | *(MSSV)* | 🎯 Nhóm trưởng | Kiến trúc hệ thống, Backend |
| 2 | *(Họ tên TV2)* | *(MSSV)* | 👨‍💻 Lập trình viên | Module Sản phẩm, Đơn hàng |
| 3 | *(Họ tên TV3)* | *(MSSV)* | 🎨 Frontend | Giao diện, UI/UX |
| 4 | *(Họ tên TV4)* | *(MSSV)* | 🗄️ Database | CSDL, Migrations, Seed Data |
| 5 | *(Họ tên TV5)* | *(MSSV)* | 📝 Tester / Docs | Kiểm thử, Tài liệu |

> [!NOTE]
> Hãy thay thế tên, MSSV và phân công vai trò cho phù hợp với nhóm của bạn.

---

---

## 📌 SLIDE 3 — LÝ DO CHỌN ĐỀ TÀI

### 💡 Vì Sao Chọn "Quản Lý Điện Máy"?

#### 🔥 Xu hướng thị trường
- Thị trường điện máy Việt Nam đạt **hơn 200.000 tỷ VNĐ/năm**, tăng trưởng 15-20%
- Thương mại điện tử bùng nổ, nhu cầu **số hóa cửa hàng** rất lớn
- Các chuỗi Điện Máy Xanh, Nguyễn Kim... đều chuyển đổi số mạnh mẽ

#### 🎯 Lý do cụ thể

| # | Lý do | Giải thích |
|---|---|---|
| 1 | **Thực tiễn cao** | Mô phỏng quy trình kinh doanh thật: quản lý kho, đơn hàng, khách hàng |
| 2 | **Phù hợp học thuật** | Áp dụng đầy đủ kiến thức MVC, ORM, Authentication, Session |
| 3 | **Phạm vi vừa phải** | Đủ phức tạp để thể hiện kỹ năng, không quá rộng cho nhóm 5 người |
| 4 | **Khả năng mở rộng** | Dễ dàng bổ sung: thanh toán online, tích điểm, chat hỗ trợ |
| 5 | **Ứng dụng thực tế** | Có thể triển khai cho các cửa hàng điện máy nhỏ và vừa |

---

---

## 📌 SLIDE 4 — MỤC TIÊU HỆ THỐNG

### 🎯 Mục Tiêu Đề Ra

#### Mục tiêu tổng quát
> Xây dựng **hệ thống web quản lý cửa hàng điện máy** hoàn chỉnh, phục vụ cả **quản trị viên** lẫn **khách hàng**, với giao diện thân thiện và hiệu năng tốt.

#### Mục tiêu cụ thể

| Nhóm mục tiêu | Nội dung |
|---|---|
| 🛒 **Bán hàng** | Hiển thị sản phẩm, tìm kiếm, lọc danh mục, giỏ hàng, đặt hàng, theo dõi đơn |
| 📦 **Quản lý kho** | CRUD sản phẩm, theo dõi tồn kho, quản lý SKU, giá gốc/giá bán |
| 📋 **Quản lý đơn hàng** | Xử lý đơn qua 5 trạng thái: Chờ → Xác nhận → Vận chuyển → Hoàn thành / Hủy |
| 👥 **Quản lý người dùng** | Phân quyền 3 cấp (Admin / Staff / Customer), quản lý tài khoản |
| 📊 **Thống kê** | Dashboard doanh thu, số đơn, sản phẩm bán chạy |
| 🔒 **Bảo mật** | Đăng nhập/đăng ký an toàn, mã hóa mật khẩu BCrypt, phân quyền truy cập |

---

---

## 📌 SLIDE 5 — PHẠM VI ĐỀ TÀI

### 📐 Phạm Vi & Giới Hạn

#### ✅ Trong phạm vi (In Scope)

```
┌────────────────────────────────────────────────────┐
│  🟢 QUẢN LÝ SẢN PHẨM                              │
│     CRUD, tìm kiếm, phân loại, hình ảnh            │
│  🟢 QUẢN LÝ ĐƠN HÀNG                              │
│     Tạo đơn, cập nhật trạng thái, lịch sử          │
│  🟢 QUẢN LÝ NGƯỜI DÙNG                             │
│     Đăng ký, đăng nhập, phân quyền 3 cấp           │
│  🟢 GIỎ HÀNG & THANH TOÁN                          │
│     Session-based cart, checkout COD                 │
│  🟢 DASHBOARD THỐNG KÊ                              │
│     Doanh thu, số đơn, top sản phẩm                 │
│  🟢 GIAO DIỆN RESPONSIVE                            │
│     Bootstrap 5, tương thích đa thiết bị            │
└────────────────────────────────────────────────────┘
```

#### ❌ Ngoài phạm vi (Out of Scope)
- Thanh toán trực tuyến (VNPay, Momo, ZaloPay)
- Chat tư vấn khách hàng real-time
- Ứng dụng mobile (Android/iOS)
- Tích hợp vận chuyển (GHN, GHTK)
- Hệ thống khuyến mãi / mã giảm giá nâng cao

---

---

## 📌 SLIDE 6 — ĐỐI TƯỢNG SỬ DỤNG

### 👤 Đối Tượng Sử Dụng Hệ Thống

```mermaid
graph LR
    A["🌐 Hệ thống<br/>QuanLyDienMay"] --> B["👑 Admin"]
    A --> C["👨‍💼 Staff"]
    A --> D["🛒 Khách hàng"]
    A --> E["👁️ Khách vãng lai"]

    B --> B1["Quản lý toàn bộ hệ thống"]
    C --> C1["Xử lý đơn hàng,<br/>quản lý sản phẩm"]
    D --> D1["Mua sắm, theo dõi đơn"]
    E --> E1["Xem sản phẩm,<br/>trang chủ"]
```

| Vai trò | Quyền hạn | Trang truy cập |
|---|---|---|
| **👑 Admin** | Toàn quyền: CRUD sản phẩm, đơn hàng, người dùng, thống kê | `/Products`, `/Orders`, `/Users`, `/Home` |
| **👨‍💼 Staff** | Quản lý sản phẩm, xử lý đơn hàng | `/Products`, `/Orders` |
| **🛒 Khách hàng** (đã đăng nhập) | Xem sản phẩm, giỏ hàng, đặt hàng, xem đơn hàng cá nhân | `/Store`, `/Store/Cart`, `/Store/MyOrders` |
| **👁️ Khách vãng lai** | Xem trang chủ, xem sản phẩm | `/Home`, `/Store` |

---

---

## 📌 SLIDE 7 — CÁC CHỨC NĂNG CHÍNH

### ⚙️ Chức Năng Hệ Thống

#### 🔐 Xác thực & Phân quyền (`AccountController`)
- Đăng ký tài khoản mới (Customer)
- Đăng nhập / Đăng xuất (Cookie Authentication)
- Phân quyền truy cập theo Role (Admin / Staff / Customer)
- Trang Access Denied cho truy cập trái phép

#### 🏠 Trang chủ & Dashboard (`HomeController`)
- Hiển thị sản phẩm nổi bật (IsFeatured)
- Dashboard thống kê: doanh thu, số đơn, số sản phẩm, số khách hàng

#### 🛍️ Cửa hàng (`StoreController`)
- Duyệt & tìm kiếm sản phẩm theo danh mục
- Xem chi tiết sản phẩm (giá, mô tả, đánh giá, tồn kho)
- Giỏ hàng (Session-based): thêm, xóa, cập nhật số lượng
- Checkout: nhập thông tin giao hàng → tạo đơn
- Xem lịch sử đơn hàng cá nhân (`MyOrders`)

#### 📦 Quản lý Sản phẩm (`ProductsController`) — *Admin*
- Danh sách sản phẩm (phân trang, tìm kiếm)
- Thêm mới / Chỉnh sửa / Xóa sản phẩm
- Upload hình ảnh sản phẩm (URL)

#### 📋 Quản lý Đơn hàng (`OrdersController`) — *Admin*
- Danh sách toàn bộ đơn hàng
- Xem chi tiết đơn (sản phẩm, số lượng, đơn giá)
- Cập nhật trạng thái: `pending` → `confirmed` → `shipping` → `done` / `cancelled`

#### 👥 Quản lý Người dùng (`UsersController`) — *Admin*
- Danh sách người dùng (tìm kiếm, lọc)
- Thêm mới / Chỉnh sửa thông tin
- Kích hoạt / Vô hiệu hóa tài khoản

---

---

## 📌 SLIDE 8 — KIẾN TRÚC TỔNG THỂ

### 🏗️ Kiến Trúc Hệ Thống (MVC Pattern)

```mermaid
graph TD
    subgraph "🌐 Client Layer"
        A["Browser<br/>(Chrome, Edge, Firefox)"]
    end

    subgraph "🖥️ Presentation Layer"
        B["Views (.cshtml)<br/>Razor + Bootstrap 5"]
        B1["_Layout.cshtml<br/>(Master Layout)"]
        B2["Shared Components<br/>(Navigation, Footer)"]
    end

    subgraph "⚙️ Business Logic Layer"
        C["Controllers"]
        C1["AccountController"]
        C2["HomeController"]
        C3["StoreController"]
        C4["ProductsController"]
        C5["OrdersController"]
        C6["UsersController"]
    end

    subgraph "📊 Data Access Layer"
        D["AppDbContext<br/>(Entity Framework Core)"]
        D1["DbSeeder<br/>(Seed Data)"]
    end

    subgraph "🗄️ Database"
        E["SQL Server"]
        E1["Users Table"]
        E2["Products Table"]
        E3["Orders Table"]
        E4["OrderItems Table"]
    end

    A -->|HTTP Request| C
    C -->|ViewModel| B
    B --> B1
    B --> B2
    C --> D
    D --> D1
    D -->|EF Core ORM| E
    E --> E1
    E --> E2
    E --> E3
    E --> E4
    B -->|HTML Response| A
```

#### Middleware Pipeline (`Program.cs`)
```
Request → HTTPS Redirect → Static Files → Routing → Session → Authentication → Authorization → Controller
```

---

---

## 📌 SLIDE 8b — CÔNG NGHỆ SỬ DỤNG

### 🛠️ Công Nghệ & Thư Viện

| Tầng | Công nghệ | Phiên bản | Mục đích |
|---|---|---|---|
| **Framework** | ASP.NET Core MVC | .NET 8+ | Framework chính |
| **Ngôn ngữ** | C# | 12 | Backend logic |
| **Template Engine** | Razor Pages (.cshtml) | — | Render giao diện |
| **ORM** | Entity Framework Core | 8.x | Truy vấn database |
| **Database** | SQL Server | — | Lưu trữ dữ liệu |
| **Authentication** | Cookie Authentication | Built-in | Xác thực người dùng |
| **Password Hashing** | BCrypt.Net | 4.x | Mã hóa mật khẩu |
| **CSS Framework** | Bootstrap | 5.x | Giao diện responsive |
| **JavaScript** | jQuery | 3.x | DOM manipulation |
| **Validation** | jQuery Validation + Unobtrusive | — | Validate form client-side |
| **Session** | ASP.NET Core Session | Built-in | Quản lý giỏ hàng |

#### Công cụ phát triển
- **IDE:** Visual Studio 2022 / VS Code
- **Version Control:** Git + GitHub
- **Database Tool:** SQL Server Management Studio (SSMS)
- **API Testing:** Postman (nếu có)

---

---

## 📌 SLIDE 9 — HẠN CHẾ & HƯỚNG PHÁT TRIỂN

### ⚠️ Hạn Chế Hiện Tại

| # | Hạn chế | Mô tả |
|---|---|---|
| 1 | **Thanh toán COD duy nhất** | Chưa tích hợp cổng thanh toán trực tuyến (VNPay, Momo) |
| 2 | **Chưa có tìm kiếm nâng cao** | Thiếu bộ lọc theo khoảng giá, thương hiệu, đánh giá |
| 3 | **Không có thông báo real-time** | Chưa dùng SignalR cho thông báo đơn hàng |
| 4 | **Chưa tối ưu SEO** | Thiếu meta tags, sitemap, URL thân thiện |
| 5 | **Upload ảnh qua URL** | Chưa hỗ trợ upload file trực tiếp lên server |
| 6 | **Chưa có unit test** | Chưa viết test tự động cho business logic |

### 🚀 Hướng Phát Triển

| Giai đoạn | Tính năng | Ưu tiên |
|---|---|---|
| **v2.0** | Tích hợp thanh toán VNPay / Momo | 🔴 Cao |
| **v2.0** | Thông báo real-time (SignalR) | 🔴 Cao |
| **v2.1** | Hệ thống đánh giá & nhận xét sản phẩm | 🟡 Trung bình |
| **v2.1** | Mã giảm giá / Voucher | 🟡 Trung bình |
| **v2.2** | Tích hợp API vận chuyển (GHN, GHTK) | 🟡 Trung bình |
| **v3.0** | Ứng dụng mobile (React Native / Flutter) | 🟢 Dài hạn |
| **v3.0** | Chat tư vấn AI | 🟢 Dài hạn |
| **v3.0** | Phân tích dữ liệu & đề xuất sản phẩm (ML) | 🟢 Dài hạn |

---

---

## 📌 SLIDE 10 — LỘ TRÌNH PHÁT TRIỂN (2 THÁNG)

### 📅 Lộ Trình Phát Triển — Tháng 06 đến Tháng 07/2026

#### 🟢 Giai đoạn 1 — Khởi động (Tuần 1–2: 01/06 – 14/06)

| Thời gian | Công việc | Thành viên | Trạng thái |
|---|---|---|:---:|
| 01/06 – 07/06 | Phân tích yêu cầu & thiết kế cơ sở dữ liệu (4 bảng: Users, Products, Orders, OrderItems) | Cả nhóm | ✅ Done |
| 05/06 – 09/06 | Thiết kế UI/UX wireframe cho các trang chính | TV3 | ✅ Done |
| 08/06 – 10/06 | Khởi tạo dự án ASP.NET Core MVC, cấu hình EF Core & SQL Server | TV1 | ✅ Done |

#### 🔵 Giai đoạn 2 — Chức năng cốt lõi (Tuần 3–4: 11/06 – 21/06)

| Thời gian | Công việc | Thành viên | Trạng thái |
|---|---|---|:---:|
| 11/06 – 15/06 | Module Authentication: Đăng nhập, Đăng ký, Cookie Auth, BCrypt | TV1 | ✅ Done |
| 16/06 – 20/06 | Module Quản lý Sản phẩm: CRUD, tìm kiếm, phân loại | TV2 | ✅ Done |
| 18/06 – 21/06 | Trang chủ & Dashboard thống kê (doanh thu, số đơn, top SP) | TV1, TV3 | ✅ Done |

#### 🟡 Giai đoạn 3 — E-commerce (Tuần 5–6: 22/06 – 03/07)

| Thời gian | Công việc | Thành viên | Trạng thái |
|---|---|---|:---:|
| 22/06 – 27/06 | Module Cửa hàng: duyệt SP, chi tiết SP, giỏ hàng (Session) | TV2, TV3 | ✅ Done |
| 26/06 – 30/06 | Module Checkout & Đặt hàng: form giao hàng, tạo đơn COD | TV2 | ✅ Done |
| 30/06 – 03/07 | Module Quản lý Đơn hàng (Admin): danh sách, chi tiết, cập nhật trạng thái | TV2, TV4 | ✅ Done |

#### 🔴 Giai đoạn 4 — Hoàn thiện & Bảo vệ (Tuần 7–8: 03/07 – 16/07)

| Thời gian | Công việc | Thành viên | Trạng thái |
|---|---|---|:---:|
| 03/07 – 06/07 | Module Quản lý Người dùng: CRUD, phân quyền, kích hoạt/vô hiệu | TV4 | ✅ Done |
| 05/07 – 07/07 | Hoàn thiện giao diện responsive, CSS toàn bộ trang | TV3 | ✅ Done |
| 07/07 – 11/07 | Testing toàn bộ hệ thống & sửa lỗi | TV5, Cả nhóm | 🔄 Đang thực hiện |
| 08/07 – 12/07 | Viết tài liệu báo cáo, slide trình bày | TV5 | 🔄 Đang thực hiện |
| 14/07 – 16/07 | Deploy lên server & Bảo vệ đồ án | Cả nhóm | ⏳ Chưa bắt đầu |

### 📋 Quản Lý Backlog (Product Backlog)

| # | User Story | Sprint | Story Points | Trạng thái |
|:---:|---|:---:|:---:|:---:|
| 1 | Là Admin, tôi muốn đăng nhập để quản lý hệ thống | Sprint 1 | 5 | ✅ Done |
| 2 | Là Khách, tôi muốn đăng ký tài khoản để mua hàng | Sprint 1 | 3 | ✅ Done |
| 3 | Là Admin, tôi muốn thêm/sửa/xóa sản phẩm | Sprint 2 | 8 | ✅ Done |
| 4 | Là Khách, tôi muốn xem danh sách sản phẩm điện máy | Sprint 2 | 5 | ✅ Done |
| 5 | Là Khách, tôi muốn tìm kiếm sản phẩm theo danh mục | Sprint 2 | 3 | ✅ Done |
| 6 | Là Khách, tôi muốn thêm sản phẩm vào giỏ hàng | Sprint 3 | 5 | ✅ Done |
| 7 | Là Khách, tôi muốn thanh toán và đặt hàng | Sprint 3 | 8 | ✅ Done |
| 8 | Là Admin, tôi muốn xem và cập nhật trạng thái đơn hàng | Sprint 3 | 5 | ✅ Done |
| 9 | Là Admin, tôi muốn quản lý danh sách người dùng | Sprint 4 | 5 | ✅ Done |
| 10 | Là Khách, tôi muốn xem lịch sử đơn hàng của tôi | Sprint 4 | 3 | ✅ Done |
| 11 | Là Admin, tôi muốn xem thống kê doanh thu trên Dashboard | Sprint 4 | 5 | ✅ Done |
| 12 | Kiểm thử toàn bộ hệ thống | Sprint 4 | 8 | 🔄 In Progress |
| 13 | Viết tài liệu báo cáo | Sprint 4 | 5 | 🔄 In Progress |

> **Tổng Story Points:** 68 &nbsp; | &nbsp; **Velocity trung bình:** ~17 SP/Sprint &nbsp; | &nbsp; **Số Sprint:** 4 (mỗi sprint 2 tuần)

---

---

## 📌 SLIDE 11 — LỜI CẢM ƠN

### 🙏 Lời Cảm Ơn

---

> Nhóm chúng em xin chân thành cảm ơn **thầy/cô *(tên giảng viên)*** đã tận tình hướng dẫn và hỗ trợ trong suốt quá trình thực hiện đồ án.

---

#### Cảm ơn đặc biệt đến:
- 🎓 **Giảng viên hướng dẫn** — Định hướng kỹ thuật và góp ý chuyên môn
- 🏫 **Khoa Công nghệ Thông tin** — Cung cấp môi trường học tập và tài nguyên
- 👨‍👩‍👧‍👦 **Gia đình & Bạn bè** — Động viên và hỗ trợ tinh thần
- 🌐 **Cộng đồng lập trình** — Tài liệu, hướng dẫn và giải đáp thắc mắc

---

### 📬 Thông Tin Liên Hệ

| Kênh | Thông tin |
|---|---|
| 📧 Email | *(email nhóm trưởng)* |
| 🐙 GitHub | *(link repository)* |
| 📱 Điện thoại | *(SĐT liên hệ)* |

---

> **"Học đi đôi với hành — Từ lý thuyết đến sản phẩm thực tế"** 💪

---

*© 2026 — Nhóm *(Tên nhóm)* — Đồ án Quản Lý Điện Máy*
