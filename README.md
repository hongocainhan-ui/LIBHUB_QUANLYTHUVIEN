# Hệ thống Quản lý Thư viện Trường học

Bài tập lớn gồm **3 project** nối tiếp nhau, mỗi project là một phần của cùng một hệ thống:

| # | Project | Công nghệ | Nội dung học |
|---|---------|-----------|--------------|
| 1 | `1-LibraryOOP` | C# (.NET 8), Console | Lập trình hướng đối tượng, UML, interface, repository, exception |
| 2 | `2-LibraryAPI` | ASP.NET Core Web API, EF Core, SQLite | REST API, CSDL, Dependency Injection, Controller |
| 3 | `3-LibraryWeb` | HTML, CSS, JavaScript | Giao diện, DOM, fetch/async, gọi API |

## Thứ tự học đề xuất

1. Đọc `HUONG_DAN_1_OOP.md` rồi chạy project 1 để hiểu **nghiệp vụ và lớp**.
2. Đọc `HUONG_DAN_2_BACKEND.md` rồi chạy project 2 để hiểu **API và CSDL**.
3. Đọc `HUONG_DAN_3_FRONTEND.md` rồi mở project 3 để hiểu **giao diện gọi API**.

## Yêu cầu môi trường

- .NET 8 SDK (tải tại trang chính thức của Microsoft)
- Visual Studio 2022 hoặc VS Code (có extension C#)
- Trình duyệt web (Chrome, Edge...)
- Node.js (không bắt buộc, chỉ cần nếu muốn kiểm tra cú pháp JavaScript)

## Lưu ý quan trọng

- Project 2 và 3 cần chạy **cùng lúc**: backend ở `http://localhost:5000`, frontend mở bằng trình duyệt hoặc Live Server.
- Project 2 dùng `EnsureCreated()` để tự tạo CSDL khi khởi động. Khi học sâu hơn, nên chuyển sang **Migrations** (xem mục mở rộng trong hướng dẫn 2).
- Mình **chưa biên dịch được C#** trong môi trường viết code này (không có .NET SDK). Code đã được viết cẩn thận và tuân theo đúng cú pháp .NET 8, nhưng nếu khi `dotnet build` báo lỗi, bạn hãy gửi nguyên văn thông báo lỗi để mình sửa.
- Frontend đã được kiểm tra cú pháp JavaScript và thẻ HTML.
