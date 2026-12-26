# Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API — Siêu thị Mini Zen Mart

## 1. Thông tin môn học

- **Môn học:** Lập trình Ứng dụng .NET Core
- **Mã môn học:** 229162
- **Bài thực hành:** Buổi 1, Buổi 2, Buổi 3, Buổi 4 & Buổi 5
- **Đề tài:** Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API — Siêu thị Mini Zen Mart

## 2. Giới thiệu dự án

Zen Mart là ứng dụng quản lý cửa hàng bán lẻ/siêu thị mini theo mô hình **Client - Server**:

- **Backend:** ASP.NET Core Web API (.NET 9.0), kết nối Microsoft SQL Server bằng Entity Framework Core và ADO.NET.
- **Frontend:** Windows Forms (`MiniSupermarket.WinForms`) giao tiếp với RESTful API qua `HttpClient` kèm xác thực JWT Bearer Token.
- **Cơ sở dữ liệu:** `ZenMartDb` lưu danh mục, sản phẩm, khách hàng, người dùng, hóa đơn và chi tiết hóa đơn; schema được quản lý bằng EF Core Migrations.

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
- `Cashier`: POS, khách hàng và lịch sử bán hàng cá nhân; `Warehouse`: danh mục và sản phẩm/kho.
- Sau khi đăng nhập, Cashier có mục **LỊCH SỬ BÁN HÀNG** để lọc hóa đơn theo ngày, xem tổng tiền/điểm và chi tiết từng hóa đơn do chính tài khoản đó lập.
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
- `Controllers/OrdersController.cs` — API báo cáo doanh thu/ngày và lịch sử bán riêng của Cashier
- `Controllers/AdoProductController.cs` — Thực hành ADO.NET: `ExecuteScalar`, `ExecuteReader`, `ExecuteNonQuery`, `DataTable` và `SqlDataAdapter`
- `Controllers/CheckoutController.cs` — Checkout/hủy hóa đơn bằng `SqlTransaction`, rollback tồn kho và điểm
- `Controllers/ReportsController.cs` — Gọi Stored Procedure báo cáo bằng ADO.NET
- `Database/Buoi5.sql` — Tạo và kiểm tra ba Stored Procedure cho báo cáo Buổi 5
- `Controllers/UsersController.cs` — API quản trị tài khoản dành cho `Admin`
- `appsettings.json` — Chuỗi kết nối `DefaultConnection` và cấu hình JWT
- `Program.cs` — Đăng ký `SupermarketDbContext`, JWT Authentication, Swagger và tự động `MigrateAsync()` khi chạy Development

### `WinFormsApp1` (`MiniSupermarket.WinForms`)
- `FormLogin.cs` — Màn hình đăng nhập
- `FormMainShell.cs` — Sidebar, điều hướng theo vai trò và nhúng form con
- `FormPOS.cs` — Quầy bán hàng, xem sản phẩm, quét mã vạch và thanh toán
- `FormSalesHistory.cs` — Lịch sử hóa đơn và chi tiết bán hàng riêng của Cashier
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
| POST | `/api/orders/checkout` | Lập hóa đơn ADO.NET trong transaction, trừ kho và cộng điểm | `Admin`, `Cashier` |
| GET | `/api/orders/my-sales?fromDate=yyyy-MM-dd&toDate=yyyy-MM-dd&page=1&pageSize=50` | Lịch sử hóa đơn của chính thu ngân đang đăng nhập, kèm chi tiết | `Cashier` |
| DELETE | `/api/checkout/cancel/{orderId}` | Hủy hóa đơn, hoàn kho và điều chỉnh điểm trong transaction | `Admin` |
| GET | `/api/orders/report?date=yyyy-MM-dd` | Báo cáo doanh thu/ngày hiện có | `Admin` |
| GET | `/api/reports/revenue-by-cashier` | Báo cáo doanh thu theo thu ngân (Stored Procedure) | `Admin` |
| GET | `/api/reports/revenue-by-date-range?fromDate=yyyy-MM-dd&toDate=yyyy-MM-dd` | Báo cáo theo khoảng ngày (Stored Procedure) | `Admin` |
| GET | `/api/reports/top-selling-products` | Top 5 sản phẩm bán chạy (Stored Procedure) | `Admin` |
| GET | `/api/ado-products` | Danh sách sản phẩm bằng `SqlDataReader` | `Admin`, `Cashier`, `Warehouse` |
| GET | `/api/ado-products/count` | Đếm sản phẩm bằng `ExecuteScalar` | `Admin`, `Cashier`, `Warehouse` |
| GET | `/api/ado-products/barcode/{barcode}` | Tra mã vạch bằng `SqlDataReader` | `Admin`, `Cashier`, `Warehouse` |
| GET | `/api/ado-products/disconnected-cache` | Nạp `DataTable` bằng `SqlDataAdapter` | `Admin`, `Cashier`, `Warehouse` |
| GET | `/api/ado-products/filter-stock?maxStock=50` | Lọc sản phẩm theo tồn kho | `Admin`, `Cashier`, `Warehouse` |
| PUT | `/api/ado-products/stock/{productId}` | Cập nhật tồn kho bằng `ExecuteNonQuery` | `Admin`, `Warehouse` |
| GET | `/api/ado-products/category-summary` | Thống kê sản phẩm theo danh mục trong `DataTable` | `Admin`, `Cashier`, `Warehouse` |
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

### Lược đồ CSDL & dữ liệu mẫu (Data Seeding)
- **`ProjectInfo`**: Lưu tên đề tài chính thức trong cột `ProjectTitle`: “Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API — Siêu thị Mini Zen Mart”.
- **`Categories`**: 15 nhóm hàng bán lẻ, bao phủ thực phẩm, đồ uống, hàng tươi sống, đồ gia dụng và nhu yếu phẩm.
- **`Products`**: 30 mặt hàng mẫu có mã vạch, giá bán, tồn kho và khóa ngoại danh mục; mỗi nhóm có sản phẩm để kiểm tra lọc/tìm kiếm và POS.
- **`Customers`**: 15 khách hàng mẫu; số điện thoại có chỉ mục duy nhất.
- **`Users`**: 15 tài khoản mẫu ban đầu; mật khẩu được lưu dạng PBKDF2 hash và username có chỉ mục duy nhất. Quản trị viên có thể tạo thêm tài khoản.
- **`Orders`**: 15 hóa đơn mẫu ban đầu, liên kết tới khách hàng thành viên hoặc để `CustomerId` trống cho khách lẻ.
- **`OrderDetails`**: 15 dòng chi tiết mẫu, liên kết hóa đơn/sản phẩm và có ràng buộc `Quantity > 0`.
- Chạy `dotnet ef database update --project MiniSupermarket.API` để tạo schema mới hoặc áp dụng migration bổ sung bảng `ProjectInfo` và lưu tên đề tài vào `ZenMartDb`.
- Kiểm tra trực tiếp tên đề tài trong SQL Server bằng `SELECT ProjectTitle FROM dbo.ProjectInfo WHERE ProjectInfoId = 1;`.
- Database đã có schema: chạy script [ZenMartCatalog.sql](MiniSupermarket.API/Database/ZenMartCatalog.sql) để nạp bổ sung, đồng bộ tên đề tài và đối soát danh mục mẫu:
  ```powershell
  sqlcmd -f 65001 -S localhost\SQLEXPRESS -d ZenMartDb -E -b -i "MiniSupermarket.API\Database\ZenMartCatalog.sql"
  ```
- Script chỉ thêm bản ghi thiếu theo ID/barcode; giữ nguyên giá/tồn kho đang vận hành, đơn hàng và dữ liệu lịch sử.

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

## 8. Bài thực hành Buổi 5 — ADO.NET, Stored Procedure và Transaction

### Tiết 1 — ADO.NET cơ bản
- ADO.NET dùng chuỗi kết nối `DefaultConnection`, `SqlConnection`, `SqlCommand` và tham số SQL có kiểu rõ ràng.
- `/api/ado-products/count` dùng `ExecuteScalar`; `/api/ado-products` và `/barcode/{barcode}` dùng `SqlDataReader`; `/stock/{productId}` dùng `ExecuteNonQuery`.
- Mọi truy vấn nhận dữ liệu người dùng đều dùng SQL parameters, không nối chuỗi đầu vào thành SQL.

### Tiết 2 — Barcode và dữ liệu ngắt kết nối
- Tra mã vạch bằng `GET /api/ado-products/barcode/{barcode}`; barcode không tồn tại trả `404`.
- `GET /api/ado-products/disconnected-cache` dùng `SqlDataAdapter.Fill(DataTable)` để lấy snapshot ngắt kết nối.
- Lọc tồn kho bằng `GET /api/ado-products/filter-stock?maxStock=50`; thống kê danh mục dùng `DataTable` tại `GET /api/ado-products/category-summary`.
- Cập nhật tồn kho bằng `PUT /api/ado-products/stock/{productId}` với body `{"stockQuantity": 25}`; chỉ `Admin` và `Warehouse` được phép.

### Tiết 3 — Stored Procedure báo cáo
1. Chạy script [Buoi5.sql](MiniSupermarket.API/Database/Buoi5.sql) trong SSMS, chọn đúng SQL Server `localhost\SQLEXPRESS` và database `ZenMartDb`.
2. Script tạo/cập nhật `sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts`, sau đó chạy thử báo cáo theo thu ngân và truy vấn đối soát Products.
3. API gọi các procedure bằng `CommandType.StoredProcedure` và `SqlDataReader`:
   - `GET /api/reports/revenue-by-cashier`
   - `GET /api/reports/revenue-by-date-range?fromDate=2026-01-01&toDate=2026-12-31`
   - `GET /api/reports/top-selling-products`
4. Tài khoản phải có JWT role `Admin`. Báo cáo lấy dữ liệu thật trong database; số dòng thu ngân không cố định theo ví dụ hướng dẫn.

Có thể chạy script không cần mở SSMS từ PowerShell ở thư mục solution:

```powershell
sqlcmd -S localhost\SQLEXPRESS -d ZenMartDb -E -b -i "MiniSupermarket.API\Database\Buoi5.sql"
```

### Tiết 4 — ACID và rollback
- Checkout và hủy hóa đơn chạy trong `SqlTransaction` với isolation level `Serializable`.
- Nếu thiếu sản phẩm, thiếu tồn kho, dữ liệu khách hàng không hợp lệ hoặc câu lệnh SQL lỗi, transaction rollback để không lưu hóa đơn/chi tiết, không trừ kho và không cộng điểm một phần.
- Tên thu ngân lấy từ JWT; giá bán luôn đọc lại từ `Products.SellingPrice`, không tin giá do client gửi.

### Tiết 5 — Thanh toán và hủy hóa đơn
1. Đăng nhập bằng Admin/Cashier, mở Swagger, gọi `POST /api/orders/checkout` với body mẫu:

```json
{
  "customerPhone": "0903123456",
  "items": [
    { "productId": 1, "quantity": 1 },
    { "productId": 3, "quantity": 2 }
  ]
}
```

2. Thành công trả `orderId`, `orderCode`, `totalItems`, `finalAmount`, `rewardPointsAdded`. Với khách lẻ bỏ `customerPhone` hoặc gửi chuỗi rỗng; không cần dùng ID khách vãng lai giả.
3. Quy tắc điểm của bài này là 1 điểm cho mỗi 10.000 đồng; điểm/hạng thành viên được cập nhật trong cùng transaction. Đây là quy tắc Buổi 5.
4. Để thử rollback, ghi nhớ tồn kho/đơn hàng/điểm, gửi giỏ hàng có một sản phẩm hợp lệ rồi một sản phẩm có số lượng lớn hơn tồn kho; API trả lỗi và toàn bộ dữ liệu phải giữ nguyên.
5. Hủy hóa đơn kiểm thử bằng `DELETE /api/checkout/cancel/{orderId}` với Admin; API xóa hóa đơn và chi tiết, hoàn kho, trừ lại điểm trong một transaction.
6. Đối soát `Orders`, `OrderDetails`, `Products.StockQuantity`, `Customers.RewardPoints` trước/sau; nên hủy hóa đơn thử nghiệm sau khi kiểm tra để hoàn nguyên dữ liệu.

> **Schema thực tế:** database `ZenMartDb` dùng cột `Products.SellingPrice` (không phải `Price`) và hiện có 13 nhóm `CashierUsername`; script và kết quả báo cáo đã căn theo database này. SQL script chỉ tạo/cập nhật Stored Procedure và chạy truy vấn đọc đối soát; không thêm hóa đơn mẫu hay sửa dữ liệu lịch sử.

## 9. Hướng dẫn chạy dự án

1. Mở tệp `Mini-SuperMarket-LeHoangPhap.sln` bằng Visual Studio.
2. Khôi phục các gói NuGet (`dotnet restore`).
3. Chọn **Configure Startup Projects...** -> **Multiple startup projects**:
   - `MiniSupermarket.API`: **Start**
   - `MiniSupermarket.WinForms`: **Start**
4. Nhấn **F5** để khởi chạy (Backend tự động chạy `MigrateAsync()` áp dụng Migrations vào SQL Server ở môi trường Development).

## 10. Địa chỉ Backend & Tài khoản kiểm thử

- **HTTPS:** `https://localhost:7123`
- **HTTP:** `http://localhost:5025`
- **Swagger UI:** `https://localhost:7123/swagger`
- **Admin:** `admin01` / `123456`
- **Cashier:** `cashier01` / `123456`
- **Warehouse:** `ware01` / `123456`

## 11. THÔNG TIN SINH VIÊN

- Họ và tên: Lê Hoàng Pháp
- MSSV:2124110229
- Đề tài: Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API — Siêu thị Mini Zen Mart
- Công nghệ: ASP.NET Core Web API và Windows Forms
