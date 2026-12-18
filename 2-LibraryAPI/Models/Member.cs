using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Models;

// Thực thể Độc giả (sinh viên hoặc giảng viên)
public class Member
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(120)]
    public string Email { get; set; } = string.Empty;

    // "Student" hoặc "Teacher" - kiểm tra bằng RegularExpression
    [Required, RegularExpression("Student|Teacher", ErrorMessage = "Loại độc giả phải là Student hoặc Teacher")]
    public string Type { get; set; } = "Student";

    // Lớp (với sinh viên) hoặc khoa (với giảng viên)
    [MaxLength(100)]
    public string Info { get; set; } = string.Empty;

    // Thuộc tính chỉ đọc, không có setter nên EF Core không lưu vào CSDL.
    // Đây là "logic nghiệp vụ" đặt ngay trong model.
    public int MaxBorrow => Type == "Teacher" ? 5 : 3;
}
