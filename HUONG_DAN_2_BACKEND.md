# PHẦN 2: BACKEND – ASP.NET CORE WEB API + EF CORE + SQLITE

## 1. Mục tiêu

- Hiểu **Web API** và kiến trúc **REST**.
- Biết cách **Controller** nhận request, xử lý và trả response.
- Dùng **Entity Framework Core** để thao tác CSDL bằng code C#.
- Hiểu **Dependency Injection** trong ASP.NET Core.
- Thiết kế CSDL có **khóa chính, khóa ngoại, ràng buộc**.

## 2. Kiến thức nền tảng

### 2.1. Web API và REST
Backend không trả về trang HTML, mà trả về **dữ liệu** (thường là JSON). Frontend (project 3) hoặc ứng dụng khác gọi vào các địa chỉ (endpoint) để lấy hoặc thay đổi dữ liệu.

Nguyên tắc REST: mỗi **tài nguyên** có một địa chỉ, và **phương thức HTTP** cho biết hành động.

| Phương thức | Ý nghĩa | Ví dụ trong project |
|-------------|---------|---------------------|
| GET | Lấy dữ liệu | `GET /api/books` |
| POST | Tạo mới | `POST /api/books` |
| PUT | Cập nhật toàn bộ | `PUT /api/books/3` |
| DELETE | Xóa | `DELETE /api/books/3` |
| POST | Hành động nghiệp vụ | `POST /api/loans/borrow` |

### 2.2. Mã trạng thái HTTP thường gặp

| Mã | Ý nghĩa | Khi nào dùng trong project |
|----|---------|----------------------------|
| 200 OK | Thành công, có dữ liệu | Lấy danh sách, mượn sách thành công |
| 201 Created | Đã tạo tài nguyên mới | `CreatedAtAction` khi thêm sách |
| 204 No Content | Thành công, không có dữ liệu | Cập nhật, xóa, trả sách |
| 400 Bad Request | Dữ liệu gửi lên không hợp lệ | Vượt hạn mức mượn |
| 404 Not Found | Không tìm thấy tài nguyên | Id sách không tồn tại |
| 409 Conflict | Xung đột với dữ liệu hiện có | ISBN trùng, sách đang mượn |

### 2.3. Entity Framework Core
- **Entity**: lớp C# đại diện cho một bảng (`Book`, `Member`, `Loan`).
- **DbContext**: quản lý kết nối và theo dõi thay đổi. Ở đây là `LibraryContext`.
- **DbSet<T>**: đại diện cho một bảng. Ví dụ `_db.Books.Where(...)` sinh ra câu lệnh SQL `SELECT ... WHERE`.
- **SaveChanges**: ghi mọi thay đổi xuống CSDL trong một transaction.

### 2.4. Dependency Injection (DI)
ASP.NET Core có sẵn một "container" để tạo và cấp đối tượng. Trong `Program.cs`, `AddDbContext<LibraryContext>()` đăng ký DbContext. Controller chỉ khai báo tham số `LibraryContext db` trong constructor, container sẽ tự truyền vào.

### 2.5. Ràng buộc và khóa
- **Khóa chính** (`Id`): định danh duy nhất của mỗi dòng.
- **Khóa ngoại** (`BookId`, `MemberId` trong `Loan`): liên kết đến bảng khác.
- **Unique index** (`Isbn`, `Email`): không cho trùng.
- **OnDelete Restrict**: không cho xóa dữ liệu cha khi còn dữ liệu con, tránh mất lịch sử mượn.

## 3. Thiết kế CSDL

```mermaid
erDiagram
    BOOKS ||--o{ LOANS : "được mượn trong"
    MEMBERS ||--o{ LOANS : "thực hiện"
    BOOKS {
        int Id PK
        string Title
        string Author
        string Isbn "UNIQUE"
        bool IsAvailable
    }
    MEMBERS {
        int Id PK
        string FullName
        string Email "UNIQUE"
        string Type "Student hoặc Teacher"
        string Info
    }
    LOANS {
        int Id PK
        int BookId FK
        int MemberId FK
        datetime BorrowDate
        datetime DueDate
        datetime ReturnDate "NULL nếu chưa trả"
    }
```

## 4. Cấu trúc thư mục

```
2-LibraryAPI/
├── LibraryAPI.csproj         # Gói EF Core SQLite
├── Program.cs                # Đăng ký dịch vụ, tạo CSDL, cấu hình pipeline
├── appsettings.json          # Chuỗi kết nối, cấu hình log
├── Models/                   # Các thực thể (Book, Member, Loan)
├── Data/
│   ├── LibraryContext.cs     # DbContext và cấu hình bảng
│   └── DbSeeder.cs           # Dữ liệu mẫu
└── Controllers/
    ├── BooksController.cs    # api/books
    ├── MembersController.cs  # api/members
    └── LoansController.cs    # api/loans
```

## 5. Các bước thực hiện

**Bước 1. Khôi phục gói và chạy**
```bash
cd 2-LibraryAPI
dotnet restore
dotnet run
```
Khi thấy `Now listening on: http://localhost:5000` là server đã chạy. File `library.db` được tạo tự động.

**Bước 2. Kiểm thử bằng trình duyệt**
Mở `http://localhost:5000/api/books` để xem danh sách sách.

**Bước 3. Kiểm thử bằng curl** (hoặc dùng Postman, Thunder Client trong VS Code)

```bash
# Lấy danh sách sách
curl http://localhost:5000/api/books

# Tìm sách có chữ "Cơ sở"
curl "http://localhost:5000/api/books?keyword=Cơ sở"

# Thêm sách mới
curl -X POST http://localhost:5000/api/books \
  -H "Content-Type: application/json" \
  -d '{"title":"Trí tuệ nhân tạo","author":"Nguyễn D","isbn":"978-0010"}'

# Mượn sách id=1 cho độc giả id=1
curl -X POST http://localhost:5000/api/loans/borrow \
  -H "Content-Type: application/json" \
  -d '{"bookId":1,"memberId":1}'

# Trả sách, phiếu mượn id=1
curl -X POST http://localhost:5000/api/loans/1/return
```

**Bước 4. Đọc và giải thích từng Controller**, trả lời:
- Hàm nào dùng `[HttpGet]`, `[HttpPost]`... và route là gì?
- Hàm nào trả `Ok`, `NotFound`, `Conflict`, `NoContent`? Vì sao chọn mã đó?
- Hàm `Borrow` kiểm tra những quy tắc nghiệp vụ nào, theo thứ tự nào?

**Bước 5. Hiểu transaction trong `Borrow`**: hai thay đổi (tạo phiếu và đổi trạng thái sách) nằm trong **một** `SaveChangesAsync()`, nên hoặc cả hai thành công hoặc không cái nào được ghi.

## 6. Kịch bản kiểm thử

| # | Yêu cầu | Kết quả mong đợi |
|---|---------|------------------|
| 1 | GET /api/books | 200, danh sách 4 sách mẫu |
| 2 | GET /api/books/999 | 404 |
| 3 | POST /api/books với ISBN đã có | 409 |
| 4 | POST /api/books thiếu Title | 400 (do `[ApiController]` tự kiểm tra) |
| 5 | Mượn sách đang mượn | 409 |
| 6 | Mượn cuốn thứ 4 của sinh viên | 400 |
| 7 | Trả phiếu đã trả | 400 |
| 8 | Xóa sách đã có lịch sử mượn | 409 |

## 7. Câu hỏi ôn tập

1. REST là gì? Giải thích vì sao dùng `PUT` cho cập nhật và `POST` cho mượn sách.
2. Phân biệt 400, 404, 409. Cho ví dụ trong project.
3. `DbContext` và `DbSet<T>` khác nhau thế nào? Mỗi cái đại diện cho gì?
4. `Include(l => l.Book)` làm gì? Nếu bỏ đi thì JSON trả về sẽ thế nào?
5. Vì sao `FindAsync` không cần gọi `SaveChanges`, còn `Add` thì cần?
6. Dependency Injection giúp gì? Controller nhận `LibraryContext` bằng cách nào?
7. `OnDelete(DeleteBehavior.Restrict)` khác `Cascade` ở điểm nào? Vì sao chọn `Restrict` ở đây?
8. Tại sao `ReturnDate` là `DateTime?` (có dấu `?`)?
9. Vì sao kiểm tra `IsAvailable` và tạo phiếu trong cùng một `SaveChanges`? Điều gì xảy ra nếu hai người cùng mượn một cuốn sách vào cùng lúc? (gợi ý: tìm hiểu về *concurrency* và *optimistic locking*)

**Gợi ý đáp án ngắn:**
1. REST là kiểu thiết kế API theo tài nguyên và phương thức HTTP. PUT thay thế toàn bộ tài nguyên đã có; POST tạo mới hoặc thực hiện một hành động.
2. 400: dữ liệu sai hoặc vi phạm quy tắc; 404: không tồn tại; 409: xung đột trạng thái hiện tại.
3. DbContext quản lý toàn bộ kết nối và thay đổi; DbSet là một bảng cụ thể.
4. Nạp dữ liệu của bảng liên quan (JOIN). Nếu bỏ đi, trường `book` và `member` sẽ là null.
5. `FindAsync` chỉ đọc; `Add` chỉ đánh dấu để thêm, phải `SaveChanges` mới ghi xuống CSDL.
6. Giảm phụ thuộc, dễ thay thế và kiểm thử. Container tự tạo `LibraryContext` và truyền vào constructor.
7. `Cascade` xóa luôn dữ liệu con; `Restrict` chặn việc xóa. Chọn `Restrict` để giữ lịch sử mượn.
8. Vì sách chưa trả thì ngày trả chưa có, giá trị là `null`.
9. Trong ví dụ này, hai request cùng lúc có thể cùng đọc `IsAvailable = true` rồi cùng ghi. Cần xử lý đồng thời (concurrency), ví dụ dùng cột `RowVersion` của EF Core.

## 8. Bài tập mở rộng

1. **Tách DTO**: tạo `BookDto`, `CreateBookRequest` để không để lộ thực thể EF ra API.
2. **Tầng Service**: chuyển logic trong `LoansController.Borrow` sang `LoanService`, controller chỉ gọi service.
3. **Migrations**: thay `EnsureCreated()` bằng migrations:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
4. **Xác thực (Authentication)**: thêm JWT để chỉ thủ thư được thêm/xóa sách.
5. **Phân trang**: API `GET /api/books?page=1&pageSize=10`.
6. **Thống kê**: API `GET /api/loans/overdue` trả về các phiếu quá hạn.
