# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINI SUPERMARKET)

## 1. Thông tin môn học

- **Môn học:** Lập trình Ứng dụng .NET Core
- **Mã môn học:** 229162
- **Bài thực hành:** Buổi 1, Buổi 2, Buổi 3 & Buổi 4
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
- Đăng nhập bằng tài khoản trong bảng `Users` qua `FormLogin` (`POST /api/auth/login`); JWT lưu trong `SessionManager`.
- `FormMainShell` giữ một cửa sổ chính và nhúng màn hình nghiệp vụ vào vùng nội dung; menu hiển thị theo vai trò.
- `Admin`: POS, danh mục, sản phẩm, khách hàng, báo cáo và quản trị tài khoản.
- `Cashier`: POS và khách hàng; `Warehouse`: danh mục và sản phẩm/kho.
- Hỗ trợ đăng xuất và đóng màn hình nghiệp vụ đang mở.

### Bán hàng tại quầy (POS)
- Quét mã vạch hoặc xem/tìm danh sách sản phẩm chỉ đọc; nhấp đúp để thêm sản phẩm vào giỏ hàng.
- Tính tổng tiền/tiền thối; hỗ trợ khách lẻ không cần nhập SĐT và khách thành viên nhập SĐT để tích điểm.
- Checkout kiểm tra tồn kho và giá ở API, lưu hóa đơn cùng chi tiết trong transaction, trừ kho; đơn khách lẻ không ghi nhận điểm.

### Quản lý sản phẩm & tài khoản
- Tìm/lọc và CRUD sản phẩm theo danh mục; kiểm tra mã vạch, giá và tồn kho.
- Admin tạo tài khoản, đặt lại mật khẩu và khóa/mở khóa tài khoản.

### Báo cáo
- Admin xem tổng doanh thu, số hóa đơn và sản phẩm bán chạy theo ngày.

### Quản lý nhóm hàng hóa (`Categories`)
- Hiển thị danh sách nhóm hàng từ SQL Server (`GET /api/categories`).
- Lấy chi tiết theo ID (`GET /api/categories/{id}`).
- Tìm kiếm theo từ khóa (`GET /api/categories/search?keyword=...`).
- Thêm mới (`POST /api/categories`), cập nhật (`PUT /api/categories/{id}`), xóa (`DELETE /api/categories/{id}`).
- Phân quyền: `Admin` và `Warehouse` quản lý danh mục; các thay đổi bị từ chối nếu danh mục còn sản phẩm.

### Quản lý khách hàng (`Customers`)
- Hiển thị danh sách khách hàng từ SQL Server (`GET /api/customers`).
- Lấy chi tiết theo ID (`GET /api/customers/{id}`).
- Tìm kiếm theo tên hoặc số điện thoại (`GET /api/customers/search?keyword=...`).
- Thêm khách hàng (`POST /api/customers`), kiểm tra trùng số điện thoại (`409 Conflict` & Unique Index).
- Cập nhật thông tin, điểm tích lũy và hạng thành viên (`Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`) (`PUT /api/customers/{id}`, quyền `Admin`, `Cashier`).
- Xóa khách hàng (`DELETE /api/customers/{id}`, quyền `Admin`, `Cashier`).

## 5. Cấu trúc Solution

### `MiniSupermarket.API`
- `Models/Category.cs` — Thực thể bảng `Categories` (quan hệ 1 - N với `Product`)
- `Models/Product.cs` — Thực thể bảng `Products` (chứa `Barcode`, `Price`, `StockQuantity`, khóa ngoại `CategoryId`)
- `Models/Customer.cs` — Thực thể bảng `Customers` (chứa `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`)
- `Data/SupermarketDbContext.cs` — Lớp `DbContext` ánh xạ bảng và nạp dữ liệu mẫu (Data Seeding)
- `Migrations/` — Các bản ghi EF Core Migrations tạo và cập nhật cấu trúc CSDL
- `Controllers/AuthController.cs` — API đăng nhập cấp phát JWT Token
- `Controllers/CategoriesController.cs` — API danh mục, phân quyền `Admin`/`Warehouse`
- `Controllers/CustomersController.cs` — API CRUD khách hàng cho `Admin`/`Cashier`
- `Controllers/ProductsController.cs` — API lọc, tìm mã vạch và CRUD sản phẩm
- `Controllers/OrdersController.cs` — API checkout giao dịch và báo cáo doanh thu
- `Controllers/UsersController.cs` — API quản trị tài khoản dành cho `Admin`
- `appsettings.json` — Chuỗi kết nối `DefaultConnection` và cấu hình JWT
- `Program.cs` — Đăng ký `SupermarketDbContext`, JWT Authentication, Swagger và tự động `MigrateAsync()` khi chạy Development

### `WinFormsApp1` (`MiniSupermarket.WinForms`)
- `FormLogin.cs` — Màn hình đăng nhập
- `FormMainShell.cs` — Sidebar, điều hướng theo vai trò và nhúng form con
- `FormPOS.cs` — Quầy bán hàng, xem sản phẩm, quét mã vạch và thanh toán
- `FromCategoryManagement.cs` — Giao diện quản lý nhóm hàng hóa
- `FormProductManagement.cs` — Quản lý sản phẩm và tồn kho
- `FormCustomerManagement.cs` — Giao diện quản lý khách hàng
- `FormUserManagement.cs` — Quản trị tài khoản
- `FormQuickReport.cs` — Báo cáo doanh thu theo ngày
- `SessionManager.cs` — Lưu JWT, thông tin người dùng và helper gọi Web API
- `Program.cs` — Điểm khởi chạy ứng dụng (`FormLogin`)

## 6. Danh sách REST API

### Auth API
| Method | Endpoint | Chức năng | Phân quyền |
|---|---|---|---|
| POST | `/api/auth/login` | Đăng nhập nhận JWT Token | Công khai |

### Category API
| Method | Endpoint | Chức năng | Phân quyền |
|---|---|---|---|
| GET | `/api/categories` | Lấy toàn bộ danh mục | `Admin`, `Warehouse` |
| GET | `/api/categories/{id}` | Lấy danh mục theo ID | `Admin`, `Warehouse` |
| GET | `/api/categories/search?keyword=...` | Tìm kiếm theo tên nhóm hàng | `Admin`, `Warehouse` |
| POST | `/api/categories` | Thêm mới nhóm hàng | `Admin`, `Warehouse` |
| PUT | `/api/categories/{id}` | Cập nhật nhóm hàng | `Admin`, `Warehouse` |
| DELETE | `/api/categories/{id}` | Xóa nhóm hàng | `Admin`, `Warehouse` |
| GET | `/api/categories/admin-dashboard` | Kiểm tra endpoint dành cho Admin | `Admin` |
| GET | `/api/categories/staff-pos` | Kiểm tra endpoint quầy POS | `Admin`, `Cashier` |

### Customer API
| Method | Endpoint | Chức năng | Phân quyền |
|---|---|---|---|
| GET | `/api/customers` | Lấy danh sách khách hàng | `Admin`, `Cashier` |
| GET | `/api/customers/{id}` | Lấy thông tin khách hàng theo ID | `Admin`, `Cashier` |
| GET | `/api/customers/search?keyword=...` | Tìm kiếm theo tên hoặc SĐT | `Admin`, `Cashier` |
| POST | `/api/customers` | Thêm khách hàng mới | `Admin`, `Cashier` |
| PUT | `/api/customers/{id}` | Cập nhật thông tin khách hàng | `Admin`, `Cashier` |
| DELETE | `/api/customers/{id}` | Xóa khách hàng | `Admin`, `Cashier` |

### Product, Order & User API
| Method | Endpoint | Chức năng | Phân quyền |
|---|---|---|---|
| GET | `/api/products` | Xem/lọc sản phẩm (Cashier chỉ đọc) | `Admin`, `Cashier`, `Warehouse` |
| GET | `/api/products/barcode/{barcode}` | Tra cứu mã vạch tại POS | `Admin`, `Cashier` |
| POST | `/api/products` | Thêm sản phẩm | `Admin`, `Warehouse` |
| PUT | `/api/products/{id}` | Cập nhật sản phẩm | `Admin`, `Warehouse` |
| DELETE | `/api/products/{id}` | Xóa sản phẩm | `Admin`, `Warehouse` |
| POST | `/api/orders/checkout` | Lập hóa đơn, trừ kho và cộng điểm | `Admin`, `Cashier` |
| GET | `/api/orders/report?date=yyyy-MM-dd` | Báo cáo doanh thu/ngày | `Admin` |
| GET | `/api/users` | Danh sách tài khoản | `Admin` |
| POST | `/api/users` | Tạo tài khoản | `Admin` |
| PATCH | `/api/users/{id}/lock` | Khóa/mở khóa tài khoản | `Admin` |
| POST | `/api/users/{id}/reset-password` | Đặt lại mật khẩu | `Admin` |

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
- **`Customers`**: Nạp sẵn 15 khách hàng mẫu, với chỉ mục duy nhất (`UNIQUE`) trên `PhoneNumber`.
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
- **Admin:** `admin01` / `123456`
- **Cashier:** `cashier01` / `123456`
- **Warehouse:** `ware01` / `123456`

## 10. THÔNG TIN SINH VIÊN

- Họ và tên: Lê Hoàng Pháp
- MSSV:2124110229
- Đề tài: Hệ thống quản lý siêu thị mini (MiniSupermarket)
- Công nghệ: ASP.NET Core Web API và Windows Forms
