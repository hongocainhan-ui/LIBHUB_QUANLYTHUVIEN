# PHẦN 1: PHÁT TRIỂN PHẦN MỀM HƯỚNG ĐỐI TƯỢNG (C# Console)

## 1. Mục tiêu

- Phân tích yêu cầu thư viện thành các lớp (class) và quan hệ giữa chúng.
- Vận dụng 4 tính chất OOP: **đóng gói, kế thừa, đa hình, trừu tượng**.
- Dùng **interface** và **repository** để tách nghiệp vụ khỏi cách lưu dữ liệu.
- Xử lý lỗi bằng **exception tự định nghĩa**.

## 2. Kiến thức nền tảng

### 2.1. Đóng gói (Encapsulation)
Giấu trạng thái bên trong, chỉ cho thay đổi qua phương thức có kiểm tra.

Trong `Book.cs`, thuộc tính `IsAvailable` có `private set`, nên bên ngoài không thể gán `book.IsAvailable = false` tùy tiện. Chỉ phương thức `MarkBorrowed()` mới đổi được trạng thái, và nó kiểm tra trước khi đổi.

### 2.2. Kế thừa (Inheritance)
Lớp con dùng lại thuộc tính và phương thức của lớp cha.

```
Person (abstract)
 ├── Student   (MaxBorrowLimit = 3)
 └── Teacher   (MaxBorrowLimit = 5)
```

`Student` gọi `: base(fullName, email)` để chuyển tham số cho constructor của `Person`.

### 2.3. Đa hình (Polymorphism)
Cùng một lời gọi, mỗi đối tượng cho kết quả khác nhau.

- `member.MaxBorrowLimit` trả về 3 hoặc 5 tùy đối tượng thực tế.
- `member.GetSummary()` của `Student` thêm phần "Lớp", của `Teacher` thêm phần "Khoa".
- `LibraryService` không cần biết đó là sinh viên hay giảng viên.

### 2.4. Trừu tượng (Abstraction)
- **Lớp abstract** (`Person`): không tạo trực tiếp được, buộc lớp con định nghĩa `MaxBorrowLimit` và `RoleName`.
- **Interface** (`IRepository<T>`): chỉ khai báo "cần làm gì", không nói "làm thế nào".

### 2.5. Nguyên lý Dependency Inversion (SOLID)
`LibraryService` phụ thuộc vào `IRepository<T>` (interface) chứ không phụ thuộc vào `InMemoryRepository<T>` (lớp cụ thể). Nhờ vậy, sau này đổi sang lưu file hoặc SQL chỉ cần viết một lớp mới, không sửa service.

### 2.6. Generic
`IRepository<T>` và `InMemoryRepository<T>` dùng được cho mọi kiểu dữ liệu. `Pick<T>()` trong `Program.cs` cũng vậy.

### 2.7. Exception tự định nghĩa
`LibraryException` là lớp cha của mọi lỗi nghiệp vụ. Khi `Program` bắt `LibraryException`, nó bắt được cả `BookUnavailableException`, `BorrowLimitExceededException`, `NotFoundException` (đa hình của kiểu ngoại lệ).

## 3. Phân tích yêu cầu

### 3.1. Danh sách chức năng
1. Quản lý sách: xem danh sách, trạng thái còn/đang mượn.
2. Quản lý độc giả: sinh viên và giảng viên.
3. Mượn sách: kiểm tra sách còn trống và hạn mức mượn.
4. Trả sách: cập nhật ngày trả và trạng thái sách.
5. Thống kê: phiếu mượn, phiếu quá hạn.

### 3.2. Sơ đồ lớp UML

```mermaid
classDiagram
    class Person {
        <<abstract>>
        +Guid Id
        +string FullName
        +string Email
        +MaxBorrowLimit* int
        +RoleName* string
        +GetSummary() string
    }
    class Student {
        +string ClassName
        +MaxBorrowLimit = 3
    }
    class Teacher {
        +string Department
        +MaxBorrowLimit = 5
    }
    class Book {
        +Guid Id
        +string Title
        +string Author
        +string Isbn
        +bool IsAvailable
        +MarkBorrowed()
        +MarkReturned()
    }
    class Loan {
        +Guid Id
        +DateTime BorrowDate
        +DateTime DueDate
        +DateTime? ReturnDate
        +IsOverdue bool
        +Return()
    }
    class IRepository~T~ {
        <<interface>>
        +Add(T)
        +GetAll()
        +FindBy(predicate)
    }
    class LibraryService {
        +BorrowBook(bookId, memberId) Loan
        +ReturnBook(loanId)
    }
    Person <|-- Student
    Person <|-- Teacher
    Loan --> Book : mượn
    Loan --> Person : của
    LibraryService --> IRepository~T~ : dùng
```

## 4. Cấu trúc thư mục

```
1-LibraryOOP/
├── LibraryOOP.csproj          # Cấu hình project .NET
├── Program.cs                 # Giao diện console, lắp ráp các thành phần
├── Models/                    # Các lớp nghiệp vụ
│   ├── Person.cs  Student.cs  Teacher.cs
│   └── Book.cs    Loan.cs
├── Exceptions/
│   └── LibraryExceptions.cs   # Các lỗi nghiệp vụ
├── Interfaces/
│   └── IRepository.cs         # Hợp đồng lưu trữ
├── Repositories/
│   └── InMemoryRepository.cs  # Lưu trong bộ nhớ
└── Services/
    └── LibraryService.cs      # Logic nghiệp vụ
```

## 5. Các bước thực hiện

**Bước 1. Tạo project và kiểm tra**
```bash
cd 1-LibraryOOP
dotnet build
dotnet run
```

**Bước 2. Hiểu luồng chạy**
`Program.Main` → tạo 3 repository → tiêm vào `LibraryService` → vòng lặp menu.

**Bước 3. Đọc và giải thích từng lớp model** (`Person`, `Book`, `Loan`). Với mỗi lớp, trả lời:
- Lớp có những thuộc tính nào? Thuộc tính nào chỉ đọc?
- Ai được phép thay đổi trạng thái? Qua phương thức nào?

**Bước 4. Đọc `LibraryService.BorrowBook`** và vẽ luồng:
```
Tìm sách → Tìm độc giả → Đếm phiếu chưa trả → So với MaxBorrowLimit → Tạo Loan (đánh dấu sách) → Lưu
```

**Bước 5. Chạy các kịch bản kiểm thử** (xem mục 6).

**Bước 6. Thử mở rộng** (xem mục 8).

## 6. Kịch bản kiểm thử

| # | Thao tác | Kết quả mong đợi |
|---|----------|------------------|
| 1 | Mượn sách 1 cho Trần Minh (sinh viên) | Thành công, hạn trả +14 ngày |
| 2 | Mượn lại đúng sách 1 | Lỗi: sách đang được mượn |
| 3 | Mượn liên tiếp 3 cuốn cho sinh viên, rồi cuốn thứ 4 | Lỗi: vượt quá 3 cuốn |
| 4 | Mượn 4 cuốn cho giảng viên Lê Thị Hoa | Thành công (giới hạn 5) |
| 5 | Trả sách 1 rồi mượn lại | Thành công |
| 6 | Trả một phiếu đã trả | Lỗi: đã được trả |
| 7 | Chọn số ngoài danh sách | Thông báo "Số không hợp lệ" |

## 7. Câu hỏi ôn tập

1. Phân biệt `abstract class` và `interface`. Khi nào dùng loại nào?
2. Tại sao `Book.IsAvailable` có `private set`? Nếu bỏ đi thì điều gì có thể xảy ra?
3. `base(fullName, email)` trong constructor của `Student` có tác dụng gì?
4. Đa hình xuất hiện ở đâu trong project? Chỉ ra dòng code cụ thể.
5. Vì sao `LibraryService` nhận `IRepository<Book>` thay vì `InMemoryRepository<Book>`?
6. Tại sao `Loan` gọi `book.MarkBorrowed()` ngay trong constructor? Nếu sách đang mượn, điều gì xảy ra với đối tượng `Loan`?
7. `T? FindBy(...)` có ý nghĩa gì? `?? throw` hoạt động như thế nào?
8. `IReadOnlyList<T>` khác `List<T>` ở điểm nào? Vì sao `GetAll()` trả về kiểu này?

**Gợi ý đáp án ngắn:**
1. Abstract class có thể chứa code chung và trạng thái; interface chỉ khai báo hợp đồng. Một lớp chỉ kế thừa được một lớp cha nhưng cài được nhiều interface.
2. Để tránh đổi trạng thái sai cách. Mọi thay đổi phải đi qua `MarkBorrowed()` có kiểm tra.
3. Gọi constructor của lớp cha để khởi tạo các thuộc tính `FullName`, `Email`.
4. `MaxBorrowLimit` và `GetSummary()` trong các lớp con `Student` và `Teacher`.
5. Để service không phụ thuộc cách lưu dữ liệu cụ thể (nguyên lý Dependency Inversion).
6. Để kiểm tra và đánh dấu sách trước khi tạo phiếu. Nếu sách đang mượn, constructor ném lỗi, phiếu không được tạo.
7. Trả về phần tử đầu tiên thỏa điều kiện hoặc `null`. `??` dùng giá trị bên phải khi bên trái là `null`, `throw` ném lỗi.
8. `IReadOnlyList<T>` chỉ cho đọc, bên ngoài không thêm/xóa được. Giúp bảo vệ dữ liệu bên trong.

## 8. Bài tập mở rộng

1. Thêm thuộc tính `Category` cho sách và tính năng tìm sách theo thể loại (dùng LINQ).
2. Thêm lớp `Librarian` (thủ thư) kế thừa `Person` với giới hạn mượn là 0.
3. Thêm phương thức gia hạn `Loan.Extend(int days)`, chỉ cho gia hạn tối đa 1 lần.
4. Viết `FileRepository<T>` lưu dữ liệu ra file JSON mà **không sửa** `LibraryService`. Đây là bài tập tốt nhất để hiểu Dependency Inversion.
5. Viết thêm unit test (xUnit) cho `LibraryService.BorrowBook`.
