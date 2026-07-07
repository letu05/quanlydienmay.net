# 📁 Cấu Trúc Dự Án - QuanLyDienMay_MVC

> Dự án ASP.NET Core MVC quản lý cửa hàng điện máy.

---

## 🌳 Sơ Đồ Cây Thư Mục

```
QuanLyDienMay_MVC/
│
├── 📄 Program.cs                          # Điểm khởi chạy ứng dụng (2.2 KB)
├── 📄 QuanLyDienMay_MVC.csproj            # File cấu hình dự án .NET (668 B)
├── 📄 appsettings.json                    # Cấu hình ứng dụng chính (307 B)
├── 📄 appsettings.Development.json        # Cấu hình môi trường Development (127 B)
│
├── 📂 Controllers/                        # Tầng Controller - Xử lý request
│   ├── 📄 AccountController.cs            # Xác thực: Đăng nhập, Đăng ký (4.7 KB)
│   ├── 📄 HomeController.cs               # Trang chủ (3.4 KB)
│   ├── 📄 OrdersController.cs             # Quản lý đơn hàng (Admin) (3.9 KB)
│   ├── 📄 ProductsController.cs           # Quản lý sản phẩm (Admin) (5.9 KB)
│   ├── 📄 StoreController.cs              # Cửa hàng: Giỏ hàng, Thanh toán (9.4 KB)
│   └── 📄 UsersController.cs              # Quản lý người dùng (Admin) (6.5 KB)
│
├── 📂 Models/                             # Tầng Model - Dữ liệu & Logic
│   ├── 📄 ErrorViewModel.cs               # ViewModel cho trang lỗi (188 B)
│   │
│   ├── 📂 Entities/                       # Entity classes (ánh xạ DB)
│   │   ├── 📄 Order.cs                    # Entity Đơn hàng (1.0 KB)
│   │   ├── 📄 OrderItem.cs                # Entity Chi tiết đơn hàng (680 B)
│   │   ├── 📄 Product.cs                  # Entity Sản phẩm (1.1 KB)
│   │   └── 📄 User.cs                     # Entity Người dùng (903 B)
│   │
│   └── 📂 ViewModels/                     # ViewModels (dữ liệu cho View)
│       ├── 📄 AuthViewModels.cs           # VM Đăng nhập/Đăng ký (1.4 KB)
│       ├── 📄 OrderViewModels.cs          # VM Đơn hàng (2.4 KB)
│       ├── 📄 ProductViewModels.cs        # VM Sản phẩm (1.9 KB)
│       └── 📄 UserViewModels.cs           # VM Người dùng (2.2 KB)
│
├── 📂 Views/                              # Tầng View - Giao diện người dùng
│   ├── 📄 _ViewImports.cshtml             # Import chung cho Views (199 B)
│   ├── 📄 _ViewStart.cshtml               # Cấu hình Layout mặc định (35 B)
│   │
│   ├── 📂 Account/                        # Views xác thực
│   │   ├── 📄 AccessDenied.cshtml         # Trang từ chối truy cập (553 B)
│   │   ├── 📄 Login.cshtml                # Trang đăng nhập (2.8 KB)
│   │   └── 📄 Register.cshtml             # Trang đăng ký (2.3 KB)
│   │
│   ├── 📂 Home/                           # Views trang chủ
│   │   ├── 📄 Index.cshtml                # Trang chủ chính (10.3 KB)
│   │   └── 📄 Privacy.cshtml              # Chính sách bảo mật (144 B)
│   │
│   ├── 📂 Orders/                         # Views quản lý đơn hàng (Admin)
│   │   ├── 📄 Index.cshtml                # Danh sách đơn hàng (4.2 KB)
│   │   └── 📄 Detail.cshtml               # Chi tiết đơn hàng (5.4 KB)
│   │
│   ├── 📂 Products/                       # Views quản lý sản phẩm (Admin)
│   │   ├── 📄 Index.cshtml                # Danh sách sản phẩm (4.9 KB)
│   │   ├── 📄 Create.cshtml               # Thêm sản phẩm mới (4.1 KB)
│   │   └── 📄 Edit.cshtml                 # Chỉnh sửa sản phẩm (3.9 KB)
│   │
│   ├── 📂 Store/                          # Views cửa hàng (Khách hàng)
│   │   ├── 📄 Index.cshtml                # Trang cửa hàng/sản phẩm (4.6 KB)
│   │   ├── 📄 Detail.cshtml               # Chi tiết sản phẩm (4.0 KB)
│   │   ├── 📄 Cart.cshtml                 # Giỏ hàng (4.9 KB)
│   │   ├── 📄 Checkout.cshtml             # Thanh toán (4.6 KB)
│   │   ├── 📄 MyOrders.cshtml             # Đơn hàng của tôi (3.5 KB)
│   │   └── 📄 Success.cshtml              # Đặt hàng thành công (1.6 KB)
│   │
│   ├── 📂 Users/                          # Views quản lý người dùng (Admin)
│   │   ├── 📄 Index.cshtml                # Danh sách người dùng (5.8 KB)
│   │   ├── 📄 Create.cshtml               # Thêm người dùng (3.3 KB)
│   │   └── 📄 Edit.cshtml                 # Chỉnh sửa người dùng (3.1 KB)
│   │
│   └── 📂 Shared/                         # Views dùng chung
│       ├── 📄 _Layout.cshtml              # Layout chính (6.8 KB)
│       ├── 📄 _Layout.cshtml.css          # CSS cho Layout (925 B)
│       ├── 📄 _ValidationScriptsPartial.cshtml  # Scripts validation (176 B)
│       └── 📄 Error.cshtml                # Trang lỗi (884 B)
│
├── 📂 Data/                               # Tầng Data - Truy cập dữ liệu
│   ├── 📄 AppDbContext.cs                 # DbContext - Kết nối & cấu hình DB (1.6 KB)
│   └── 📄 DbSeeder.cs                    # Seed dữ liệu mẫu ban đầu (7.5 KB)
│
├── 📂 Migrations/                         # EF Core Migrations
│   ├── 📄 20260622072600_InitialCreate.cs             # Migration tạo DB (7.2 KB)
│   ├── 📄 20260622072600_InitialCreate.Designer.cs    # Designer file (9.2 KB)
│   └── 📄 AppDbContextModelSnapshot.cs                # Snapshot hiện tại (9.1 KB)
│
├── 📂 Properties/                         # Thuộc tính dự án
│   └── 📄 launchSettings.json             # Cấu hình chạy/debug (1.0 KB)
│
├── 📂 wwwroot/                            # Static files (tài nguyên tĩnh)
│   ├── 📄 favicon.ico                     # Icon website (5.4 KB)
│   │
│   ├── 📂 css/
│   │   └── 📄 site.css                    # CSS tùy chỉnh chính (21.7 KB)
│   │
│   ├── 📂 js/
│   │   └── 📄 site.js                     # JavaScript tùy chỉnh (106 B)
│   │
│   └── 📂 lib/                            # Thư viện bên thứ 3
│       ├── 📂 bootstrap/                  # Bootstrap CSS/JS framework
│       ├── 📂 jquery/                     # jQuery library
│       ├── 📂 jquery-validation/          # jQuery Validation plugin
│       └── 📂 jquery-validation-unobtrusive/  # Unobtrusive validation
│
├── 📂 bin/                                # Thư mục build output
└── 📂 obj/                                # Thư mục build tạm
```

---

## 🏗️ Kiến Trúc MVC

```mermaid
graph TD
    A["🌐 Client (Browser)"] -->|HTTP Request| B["Controllers"]
    B -->|Truy vấn dữ liệu| C["Models / Entities"]
    C -->|EF Core| D["📦 Database (SQL Server)"]
    B -->|Truyền ViewModel| E["Views (.cshtml)"]
    E -->|HTML Response| A
    B -->|Sử dụng| F["Data / AppDbContext"]
    F -->|Kết nối| D
```

---

## 📋 Mô Tả Các Tầng

### 🎮 Controllers (Điều khiển)

| Controller | Chức năng | Quyền truy cập |
|---|---|---|
| `HomeController` | Trang chủ, Dashboard thống kê | Công khai |
| `AccountController` | Đăng nhập, Đăng ký, Đăng xuất | Công khai |
| `StoreController` | Cửa hàng, Giỏ hàng, Thanh toán, Đơn hàng | Khách hàng |
| `ProductsController` | CRUD Sản phẩm | Admin |
| `OrdersController` | Quản lý Đơn hàng | Admin |
| `UsersController` | CRUD Người dùng | Admin |

### 📊 Models (Mô hình dữ liệu)

#### Entities (Thực thể)
| Entity | Mô tả |
|---|---|
| `User` | Người dùng hệ thống (Admin/Customer) |
| `Product` | Sản phẩm điện máy |
| `Order` | Đơn đặt hàng |
| `OrderItem` | Chi tiết từng mặt hàng trong đơn |

#### ViewModels
| ViewModel | Mục đích |
|---|---|
| `AuthViewModels` | Dữ liệu cho form đăng nhập/đăng ký |
| `ProductViewModels` | Dữ liệu cho quản lý sản phẩm |
| `OrderViewModels` | Dữ liệu cho quản lý đơn hàng |
| `UserViewModels` | Dữ liệu cho quản lý người dùng |

### 🖼️ Views (Giao diện)

| Thư mục | Số views | Chức năng |
|---|---|---|
| `Account/` | 3 | Đăng nhập, Đăng ký, Từ chối truy cập |
| `Home/` | 2 | Trang chủ, Chính sách bảo mật |
| `Store/` | 6 | Cửa hàng, Chi tiết SP, Giỏ hàng, Thanh toán, Đơn hàng, Thành công |
| `Products/` | 3 | Danh sách, Thêm mới, Chỉnh sửa sản phẩm |
| `Orders/` | 2 | Danh sách, Chi tiết đơn hàng |
| `Users/` | 3 | Danh sách, Thêm mới, Chỉnh sửa người dùng |
| `Shared/` | 4 | Layout, CSS, Validation, Error |

### 💾 Data (Dữ liệu)

| File | Chức năng |
|---|---|
| `AppDbContext.cs` | Cấu hình Entity Framework Core, định nghĩa DbSet |
| `DbSeeder.cs` | Tạo dữ liệu mẫu (sản phẩm, tài khoản admin) |

---

## 🛠️ Công Nghệ Sử Dụng

| Thành phần | Công nghệ |
|---|---|
| **Framework** | ASP.NET Core MVC |
| **ORM** | Entity Framework Core |
| **Database** | SQL Server |
| **Frontend** | Bootstrap, jQuery |
| **Validation** | jQuery Validation + Unobtrusive |
| **Language** | C# / Razor (.cshtml) |

---

## 📊 Thống Kê Dự Án

| Loại | Số lượng |
|---|---|
| Controllers | 6 |
| Entities | 4 |
| ViewModels | 4 |
| Views | 21 |
| Migrations | 1 (InitialCreate) |
| Tổng file source code | ~40+ files |

---

> 📅 Cập nhật lần cuối: 23/06/2026
