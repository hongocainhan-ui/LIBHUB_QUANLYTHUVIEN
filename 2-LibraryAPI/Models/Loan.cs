namespace LibraryAPI.Models;

// Phiếu mượn: khóa ngoại (foreign key) BookId và MemberId trỏ tới bảng Books và Members
public class Loan
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public Book? Book { get; set; }      // navigation property: EF Core tự nạp khi cần Include

    public int MemberId { get; set; }
    public Member? Member { get; set; }

    public DateTime BorrowDate { get; set; } = DateTime.Today;
    public DateTime DueDate { get; set; }

    // null = chưa trả sách
    public DateTime? ReturnDate { get; set; }
}
