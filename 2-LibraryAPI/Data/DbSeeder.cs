using LibraryAPI.Models;

namespace LibraryAPI.Data;

// Nạp dữ liệu mẫu để chạy thử ngay (chỉ nạp khi CSDL còn trống)
public static class DbSeeder
{
    public static void Seed(LibraryContext db)
    {
        if (db.Books.Any()) return;   // đã có dữ liệu thì không nạp lại

        db.Books.AddRange(
            new Book { Title = "Lập trình hướng đối tượng", Author = "Nguyễn Văn A", Isbn = "978-0001" },
            new Book { Title = "Cơ sở dữ liệu", Author = "Trần Thị B", Isbn = "978-0002" },
            new Book { Title = "Mạng máy tính", Author = "Lê Văn C", Isbn = "978-0003" },
            new Book { Title = "Phân tích thiết kế hệ thống", Author = "Phạm Thị D", Isbn = "978-0004" });

        db.Members.AddRange(
            new Member { FullName = "Trần Minh", Email = "minh@sv.edu.vn", Type = "Student", Info = "CNTT K20" },
            new Member { FullName = "Lê Thị Hoa", Email = "hoa@edu.vn", Type = "Teacher", Info = "Khoa CNTT" });

        db.SaveChanges();
    }
}
