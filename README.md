
# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)
>
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức thành 2 Project trong cùng một Solution:

- **MiniSupermarket.API (Backend):** Sử dụng ASP.NET Core Web API để quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API (GET, POST, PUT, DELETE, Search).

- **MiniSupermarket.WinForms (Frontend):** Sử dụng Windows Forms, HttpClient và System.Net.Http.Json để giao tiếp với Web API và hiển thị dữ liệu trên DataGridView.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

- **Ngôn ngữ lập trình:** C#
- **Backend:** ASP.NET Core Web API, Controllers, LINQ
- **Frontend:** Windows Forms, HttpClient
- **Kiểm thử API:** Swagger UI (Swashbuckle.AspNetCore)
- **Lưu trữ dữ liệu:** In-Memory Data
- **Môi trường phát triển:** Visual Studio 2026
- **Quản lý mã nguồn:** Git & GitHub

---

## 📂 3. Cấu trúc Solution

```text
Mini-SuperMarket-LeHoangPhap/
│
├── MiniSupermarket.API/
│   ├── Models/
│   │   ├── Category.cs
│   │   └── Customer.cs
│   ├── Controllers/
│   │   ├── CategoriesController.cs
│   │   └── CustomersController.cs
│   ├── Properties/
│   ├── appsettings.json
│   └── Program.cs
│
├── WinFormsApp1/
│   ├── Form1.cs
│   ├── FromCategoryManagement.cs
│   ├── FormCustomerManagement.cs
│   ├── MiniSupermarket.WinForms.csproj
│   └── Program.cs
│
├── Mini-SuperMarket-LeHoangPhap.sln
├── .gitignore
└── README.md
```

---

## 📋 4. Các chức năng của hệ thống

### 📦 4.1. Quản lý nhóm hàng hóa (Category)

- Lấy danh sách nhóm hàng.
- Lấy nhóm hàng theo ID.
- Thêm mới nhóm hàng.
- Cập nhật thông tin nhóm hàng.
- Xóa nhóm hàng.
- Tìm kiếm nhóm hàng theo từ khóa.

### 👥 4.2. Quản lý khách hàng (Customer)

- Lấy danh sách khách hàng.
- Lấy khách hàng theo ID.
- Thêm mới khách hàng.
- Cập nhật thông tin khách hàng.
- Xóa khách hàng.
- Tìm kiếm theo tên hoặc số điện thoại.
- Kiểm tra trùng số điện thoại.
- Quản lý điểm tích lũy.
- Quản lý hạng thành viên.

---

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


### Category API

| Method | Endpoint | Chức năng |
|---|---|---|
| GET | /api/categories | Lấy danh sách |
| GET | /api/categories/{id} | Lấy theo ID |
| POST | /api/categories | Thêm mới |
| PUT | /api/categories/{id} | Cập nhật |
| DELETE | /api/categories/{id} | Xóa |
| GET | /api/categories/search | Tìm kiếm |

### Customer API

| Method | Endpoint | Chức năng |
|---|---|---|
| GET | /api/customers | Lấy danh sách |
| GET | /api/customers/{id} | Lấy theo ID |
| POST | /api/customers | Thêm mới |
| PUT | /api/customers/{id} | Cập nhật |
| DELETE | /api/customers/{id} | Xóa |
| GET | /api/customers/search | Tìm kiếm |

---

## 🚀 6. Hướng dẫn Chạy và Kiểm thử Dự án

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


1. Mở file Solution (.sln) bằng Visual Studio 2026.
2. Khôi phục các thư viện NuGet.
3. Nhấp chuột phải vào tên Solution.
4. Chọn Configure Startup Projects.
5. Chọn Multiple startup projects.
6. Thiết lập Action cho cả hai Project:

\## 9. Cơ sở dữ liệu

7. Nhấn Apply → OK.
8. Nhấn F5 để khởi chạy chương trình.

### Địa chỉ Backend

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

## 13. THÔNG TIN SINH VIÊN

- Họ và tên: Lê Hoàng pháp 
- MSSV:2124110229
- Đề tài: Hệ thống quản lý siêu thị mini (MiniSupermarket)
- Công nghệ: ASP.NET Core Web API và Windows Forms
---

⭐ MINI SUPERMARKET SYSTEM – C# & ASP.NET CORE
