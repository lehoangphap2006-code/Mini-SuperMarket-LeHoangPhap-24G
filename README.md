

\# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI



\## 1. Thông tin môn học



\- Môn học: Lập trình Ứng dụng .NET Core

\- Mã môn học: 229162

\- Bài thực hành: Buổi 1

\- Đề tài: Mini SuperMarket



\## 2. Giới thiệu dự án



Hệ thống quản lý siêu thị mini được xây dựng

theo mô hình Client - Server.



Backend sử dụng ASP.NET Core Web API.

Frontend sử dụng Windows Forms và HttpClient

để giao tiếp với RESTful API.



\## 3. Công nghệ sử dụng



\- Ngôn ngữ: C#

\- IDE: Visual Studio 2026

\- Backend: ASP.NET Core Web API

\- Frontend: Windows Forms

\- Kiểm thử API: Swagger UI

\- Giao tiếp API: HttpClient

\- Định dạng dữ liệu: JSON

\- Lưu trữ: Microsoft SQL Server

\- Quản lý mã nguồn: GitHub



\## 4. Các chức năng



\### Quản lý nhóm hàng hóa



\- Hiển thị danh sách nhóm hàng

\- Thêm nhóm hàng

\- Cập nhật nhóm hàng

\- Xóa nhóm hàng

\- Tìm kiếm nhóm hàng



\### Quản lý khách hàng



\- Hiển thị danh sách khách hàng

\- Thêm khách hàng

\- Cập nhật khách hàng

\- Xóa khách hàng

\- Tìm kiếm theo tên hoặc số điện thoại

\- Kiểm tra trùng số điện thoại

\- Quản lý điểm tích lũy

\- Quản lý hạng thành viên



\## 5. Cấu trúc Solution



\### MiniSupermarket.API



\- Models/Category.cs

\- Models/Customer.cs

\- Controllers/CategoriesController.cs

\- Controllers/CustomersController.cs

\- Program.cs



\### MiniSupermarket.WinForms



\- Form1.cs

\- FromCategoryManagement.cs

\- FormCustomerManagement.cs

\- Program.cs



\## 6. Danh sách REST API



\### Category API



| Method | Endpoint | Chức năng |

|---|---|---|

| GET | /api/categories | Lấy danh sách |

| GET | /api/categories/{id} | Lấy theo ID |

| POST | /api/categories | Thêm mới |

| PUT | /api/categories/{id} | Cập nhật |

| DELETE | /api/categories/{id} | Xóa |

| GET | /api/categories/search | Tìm kiếm |



\### Customer API



| Method | Endpoint | Chức năng |

|---|---|---|

| GET | /api/customers | Lấy danh sách |

| GET | /api/customers/{id} | Lấy theo ID |

| POST | /api/customers | Thêm mới |

| PUT | /api/customers/{id} | Cập nhật |

| DELETE | /api/customers/{id} | Xóa |

| GET | /api/customers/search | Tìm kiếm |



\## 7. Hướng dẫn chạy dự án



1\. Mở file Solution (.sln).

2\. Khôi phục các thư viện NuGet.

3\. Chọn Configure Startup Projects.

4\. Chọn Multiple startup projects.

5\. Đặt MiniSupermarket.API thành Start.

6\. Đặt MiniSupermarket.WinForms thành Start.

7\. Nhấn F5 để chạy chương trình.



\## 8. Địa chỉ Backend



\- HTTPS: https://localhost:7123

\- HTTP: http://localhost:5025

\- Swagger: https://localhost:7123/swagger



\## 9. Cơ sở dữ liệu



Dữ liệu được lưu trong SQL Server LocalDB bằng EF Core Code-First.



- Database: `MiniSupermarketDb`

- Chuỗi kết nối: `DefaultConnection`

- Bảng chính: `Categories`, `Products`, `Customers`

- Migration: `dotnet ef migrations add <TenMigration>`

- Cập nhật database: `dotnet ef database update`



## 10. Bảo mật Buổi 2

- `AuthController` cấp JWT tại `POST /api/auth/login` cho tài khoản `admin` hoặc `cashier`, mật khẩu mẫu `123456`.
- API nhóm hàng yêu cầu JWT hợp lệ; `admin-dashboard` chỉ dành cho Admin và `staff-pos` dành cho Admin/Cashier.
- API khách hàng cho phép Admin và Cashier xem, tìm kiếm, thêm và sửa; chỉ Admin được xóa.
- Model khách hàng kiểm tra tên, số điện thoại, địa chỉ và điểm tích lũy bằng Data Annotations.
- WinForms đăng nhập qua `FormLogin`, lưu token trong `SessionManager` và dùng `ApiClientService` để gửi Bearer Token.
- Dùng nút **Authorize** trên Swagger UI để thử token; API HTTPS chạy tại `https://localhost:7123`.

## 11. Tài khoản kiểm thử

- Admin: `admin` / `123456`
- Cashier: `cashier` / `123456`

## 12. Buổi thực hành 3

- Thêm Entity Framework Core SQL Server và EF Core Tools.
- Tạo `MiniSupermarketDbContext` và quan hệ Category - Product.
- Tạo migration và cập nhật database bằng `Update-Database`.
- Chuyển Customers/Categories API sang EF Core async.
- Kiểm tra CRUD bằng Swagger và WinForms.


