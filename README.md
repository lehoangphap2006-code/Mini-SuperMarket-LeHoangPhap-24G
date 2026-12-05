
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

## 🔌 5. Danh sách RESTful API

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

### Chạy đồng thời Backend và Frontend

1. Mở file Solution (.sln) bằng Visual Studio 2026.
2. Khôi phục các thư viện NuGet.
3. Nhấp chuột phải vào tên Solution.
4. Chọn Configure Startup Projects.
5. Chọn Multiple startup projects.
6. Thiết lập Action cho cả hai Project:

| Project | Action |
|---|---|
| MiniSupermarket.API | Start |
| MiniSupermarket.WinForms | Start |

7. Nhấn Apply → OK.
8. Nhấn F5 để khởi chạy chương trình.

### Địa chỉ Backend

- **HTTPS:** https://localhost:7251
- **HTTP:** http://localhost:5025
- **Swagger UI:** https://localhost:7251/swagger

> Lưu ý: BaseAddress trong WinForms phải trùng với Port của Backend API.

---

## 🧪 7. Kiểm thử hệ thống

Các nội dung kiểm thử:

- Kiểm thử REST API bằng Swagger UI.
- Kiểm thử tải danh sách trên WinForms.
- Kiểm thử thêm, sửa, xóa và tìm kiếm.
- Kiểm thử trùng số điện thoại.
- Kiểm thử dữ liệu đầu vào không hợp lệ.

---

## ⚠️ 8. Lưu ý

- Dữ liệu được lưu trữ trong RAM (In-Memory).
- Dữ liệu sẽ trở về trạng thái ban đầu khi khởi động lại Backend.
- Chưa sử dụng cơ sở dữ liệu SQL Server.
- Dự án thuộc phạm vi thực hành Buổi 1.

---

## 👨‍💻 9. Tác giả

- **Họ tên sinh viên:** [Điền họ tên]
- **Mã sinh viên:** [Điền MSSV nếu được yêu cầu]
- **Lớp học phần:** [Điền tên lớp]
- **Môn học:** Lập trình Ứng dụng .NET Core
- **Bài thực hành:** Buổi 1

---

⭐ MINI SUPERMARKET SYSTEM – C# & ASP.NET CORE
