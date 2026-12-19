# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINI SUPERMARKET)

## 1. Thông tin môn học

- **Môn học:** Lập trình Ứng dụng .NET Core
- **Mã môn học:** 229162
- **Bài thực hành:** Buổi 1, Buổi 2 & Buổi 3
- **Đề tài:** Mini SuperMarket

## 2. Giới thiệu dự án

Hệ thống quản lý siêu thị mini được xây dựng theo mô hình **Client - Server**:

- **Backend:** ASP.NET Core Web API (.NET 9.0) kết nối **Microsoft SQL Server** thông qua **Entity Framework Core Code-First**.
- **Frontend:** Windows Forms (`MiniSupermarket.WinForms`) giao tiếp với RESTful API qua `HttpClient` kèm xác thực JWT Bearer Token.
- **Lưu trữ bền vững:** Toàn bộ dữ liệu Nhóm hàng hóa (`Categories`), Sản phẩm (`Products`) và Khách hàng (`Customers`) được lưu trữ vĩnh viễn trong cơ sở dữ liệu `ZenMartDb` trên SQL Server (`localhost\SQLEXPRESS`).

## 3. Công nghệ sử dụng

- **Ngôn ngữ:** C# (.NET 9.0)
- **IDE:** Visual Studio
- **Backend:** ASP.NET Core Web API
- **ORM & CSDL:** Entity Framework Core 9 (`SqlServer`, `Tools`, `Design`), Microsoft SQL Server Express (`localhost\SQLEXPRESS`)
- **Frontend:** Windows Forms (`net9.0-windows`)
- **Bảo mật:** JWT Bearer Authentication (`Admin`, `Cashier`)
- **Kiểm thử API:** Swagger UI / OpenAPI
- **Giao tiếp API:** `HttpClient` & JSON (`System.Net.Http.Json`)
- **Quản lý mã nguồn:** Git & GitHub

## 4. Các chức năng chính

### Đăng nhập & Phân quyền (RBAC)
- Đăng nhập lấy JWT token qua `FormLogin` (`POST /api/auth/login`).
- Quản lý phiên làm việc bằng `SessionManager` và `ApiClientService`.
- Hỗ trợ đăng xuất quay lại màn hình đăng nhập.

### Quản lý nhóm hàng hóa (`Categories`)
- Hiển thị danh sách nhóm hàng từ SQL Server (`GET /api/categories`).
- Lấy chi tiết theo ID (`GET /api/categories/{id}`).
- Tìm kiếm theo từ khóa (`GET /api/categories/search?keyword=...`).
- Thêm mới (`POST /api/categories`), cập nhật (`PUT /api/categories/{id}`), xóa (`DELETE /api/categories/{id}`).
- Phân quyền trên WinForms: `Admin` có toàn quyền thêm/sửa/xóa; `Cashier` được xem và tìm kiếm.

### Quản lý khách hàng (`Customers`)
- Hiển thị danh sách khách hàng từ SQL Server (`GET /api/customers`).
- Lấy chi tiết theo ID (`GET /api/customers/{id}`).
- Tìm kiếm theo tên hoặc số điện thoại (`GET /api/customers/search?keyword=...`).
- Thêm khách hàng (`POST /api/customers`), kiểm tra trùng số điện thoại (`409 Conflict` & Unique Index).
- Cập nhật thông tin, điểm tích lũy và hạng thành viên (`Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`) (`PUT /api/customers/{id}`, yêu cầu quyền `Admin`).
- Xóa khách hàng (`DELETE /api/customers/{id}`, yêu cầu quyền `Admin`).

## 5. Cấu trúc Solution

### `MiniSupermarket.API`
- `Models/Category.cs` — Thực thể bảng `Categories` (quan hệ 1 - N với `Product`)
- `Models/Product.cs` — Thực thể bảng `Products` (chứa `Barcode`, `Price`, `StockQuantity`, khóa ngoại `CategoryId`)
- `Models/Customer.cs` — Thực thể bảng `Customers` (chứa `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`)
- `Data/SupermarketDbContext.cs` — Lớp `DbContext` ánh xạ bảng và nạp dữ liệu mẫu (Data Seeding)
- `Migrations/` — Các bản ghi EF Core Migrations tạo và cập nhật cấu trúc CSDL
- `Controllers/AuthController.cs` — API đăng nhập cấp phát JWT Token
- `Controllers/CategoriesController.cs` — API CRUD & tìm kiếm nhóm hàng (EF Core `async/await`)
- `Controllers/CustomersController.cs` — API CRUD & tìm kiếm khách hàng (EF Core `async/await`)
- `appsettings.json` — Chuỗi kết nối `DefaultConnection` và cấu hình JWT
- `Program.cs` — Đăng ký `SupermarketDbContext`, JWT Authentication, Swagger và tự động `MigrateAsync()` khi chạy Development

### `WinFormsApp1` (`MiniSupermarket.WinForms`)
- `FormLogin.cs` — Màn hình đăng nhập
- `Form1.cs` — Menu điều hướng chính và nút đăng xuất
- `FromCategoryManagement.cs` — Giao diện quản lý nhóm hàng hóa
- `FormCustomerManagement.cs` — Giao diện quản lý khách hàng
- `SessionManager.cs` — Lưu JWT Token, Role và helper gọi Web API (`ApiClientService`)
- `Program.cs` — Điểm khởi chạy ứng dụng (`FormLogin`)

## 6. Danh sách REST API

### Auth API
| Method | Endpoint | Chức năng | Phân quyền |
|---|---|---|---|
| POST | `/api/auth/login` | Đăng nhập nhận JWT Token | Công khai |

### Category API
| Method | Endpoint | Chức năng | Phân quyền |
|---|---|---|---|
| GET | `/api/categories` | Lấy toàn bộ danh mục | Đã đăng nhập |
| GET | `/api/categories/{id}` | Lấy danh mục theo ID | Đã đăng nhập |
| GET | `/api/categories/search?keyword=...` | Tìm kiếm theo tên nhóm hàng | Đã đăng nhập |
| POST | `/api/categories` | Thêm mới nhóm hàng | Đã đăng nhập |
| PUT | `/api/categories/{id}` | Cập nhật nhóm hàng | `Admin` |
| DELETE | `/api/categories/{id}` | Xóa nhóm hàng | `Admin` |
| GET | `/api/categories/admin-dashboard` | Kiểm tra endpoint dành cho Admin | `Admin` |
| GET | `/api/categories/staff-pos` | Kiểm tra endpoint quầy POS | `Admin`, `Cashier` |

### Customer API
| Method | Endpoint | Chức năng | Phân quyền |
|---|---|---|---|
| GET | `/api/customers` | Lấy danh sách khách hàng | `Admin`, `Cashier` |
| GET | `/api/customers/{id}` | Lấy thông tin khách hàng theo ID | `Admin`, `Cashier` |
| GET | `/api/customers/search?keyword=...` | Tìm kiếm theo tên hoặc SĐT | `Admin`, `Cashier` |
| POST | `/api/customers` | Thêm khách hàng mới | `Admin`, `Cashier` |
| PUT | `/api/customers/{id}` | Cập nhật thông tin khách hàng | `Admin` |
| DELETE | `/api/customers/{id}` | Xóa khách hàng | `Admin` |

## 7. Tích hợp SQL Server & EF Core Code-First (Buổi 3)

### Cấu hình chuỗi kết nối (`MiniSupermarket.API/appsettings.json`)
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=ZenMartDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```
*(Nếu dùng tài khoản `sa` hoặc LocalDB, có thể cập nhật `DefaultConnection` thành `Server=.\SQLEXPRESS;Database=ZenMartDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True` hoặc `(localdb)\MSSQLLocalDB`).*

### Lược đồ CSDL & Dữ liệu mồi (Data Seeding)
- **`Categories`**: Nạp sẵn 5 nhóm hàng mẫu (`CategoryId` 1–5).
- **`Products`**: Liên kết khóa ngoại `CategoryId` tới `Categories`, nạp sẵn 10 sản phẩm mẫu kèm mã vạch `Barcode`.
- **`Customers`**: Nạp sẵn 3 khách hàng mẫu (`Nguyễn Văn A` - Vàng/150đ, `Trần Thị B` - Bạc/50đ, `Lê Văn C` - Chuẩn/10đ) với chỉ mục duy nhất (`UNIQUE`) trên `PhoneNumber`.
- **`Users`**: Nạp 15 tài khoản mẫu, lưu mật khẩu dạng PBKDF2 hash và đảm bảo `Username` là duy nhất.
- **`Orders`**: Nạp 15 hóa đơn mẫu, liên kết khách hàng qua `CustomerId` và dùng mã hóa đơn duy nhất.
- **`OrderDetails`**: Nạp 15 dòng chi tiết mẫu, liên kết hóa đơn/sản phẩm, kiểm tra `Quantity > 0`.

### Lệnh EF Core Migrations
- **Trong Visual Studio (Package Manager Console - Default project: `MiniSupermarket.API`):**
  ```powershell
  Add-Migration <TenMigration>
  Update-Database
  ```
- **Trong Terminal (.NET CLI tại thư mục gốc Solution):**
  ```powershell
  dotnet ef migrations add <TenMigration> --project MiniSupermarket.API
  dotnet ef database update --project MiniSupermarket.API
  ```

## 8. Hướng dẫn chạy dự án

1. Mở tệp `Mini-SuperMarket-LeHoangPhap.sln` bằng Visual Studio.
2. Khôi phục các gói NuGet (`dotnet restore`).
3. Chọn **Configure Startup Projects...** -> **Multiple startup projects**:
   - `MiniSupermarket.API`: **Start**
   - `MiniSupermarket.WinForms`: **Start**
4. Nhấn **F5** để khởi chạy (Backend tự động chạy `MigrateAsync()` áp dụng Migrations vào SQL Server ở môi trường Development).

## 9. Địa chỉ Backend & Tài khoản kiểm thử

- **HTTPS:** `https://localhost:7123`
- **HTTP:** `http://localhost:5025`
- **Swagger UI:** `https://localhost:7123/swagger`
- **Admin:** `admin` / `123456`
- **Cashier:** `cashier` / `123456`

## 10. THÔNG TIN SINH VIÊN

- Họ và tên: Lê Hoàng Pháp
- MSSV:2124110229
- Đề tài: Hệ thống quản lý siêu thị mini (MiniSupermarket)
- Công nghệ: ASP.NET Core Web API và Windows Forms
