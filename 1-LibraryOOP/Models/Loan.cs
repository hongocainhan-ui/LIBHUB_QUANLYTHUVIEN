using LibraryOOP.Exceptions;

namespace LibraryOOP.Models;

// Phiếu mượn: liên kết một Book với một Person (quan hệ "có")
public class Loan
{
    public Guid Id { get; } = Guid.NewGuid();
    public Book Book { get; }
    public Person Member { get; }
    public DateTime BorrowDate { get; }
    public DateTime DueDate { get; }
    public DateTime? ReturnDate { get; private set; }   // null = chưa trả

    public bool IsReturned => ReturnDate.HasValue;
    public bool IsOverdue => !IsReturned && DateTime.Today > DueDate.Date;

    public Loan(Book book, Person member, int days = 14)
    {
        // Đặt sách trước: nếu sách đang mượn thì ném lỗi và phiếu KHÔNG được tạo
        book.MarkBorrowed();
        Book = book;
        Member = member;
        BorrowDate = DateTime.Today;
        DueDate = BorrowDate.AddDays(days);
    }

    public void Return()
    {
        if (IsReturned)
            throw new LibraryException("Phiếu mượn này đã được trả trước đó.");
        ReturnDate = DateTime.Today;
        Book.MarkReturned();
    }

    public override string ToString()
    {
        string status = IsOverdue ? " [QUÁ HẠN]" : "";
        return $"{Member.FullName} mượn '{Book.Title}' - hạn {DueDate:dd/MM/yyyy}{status}";
    }
}
