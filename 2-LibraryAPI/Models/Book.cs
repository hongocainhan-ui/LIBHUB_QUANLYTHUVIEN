using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Models;

// Thực thể Sách: EF Core sẽ ánh xạ thành bảng Books trong CSDL
public class Book
{
    // Quy ước: thuộc tính tên "Id" là khóa chính (primary key)
    public int Id { get; set; }

    // Data Annotations: ràng buộc dữ liệu (ASP.NET tự kiểm tra khi nhận request)
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Author { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Isbn { get; set; } = string.Empty;

    // true = đang có trong kho, false = đang được mượn
    public bool IsAvailable { get; set; } = true;
}
