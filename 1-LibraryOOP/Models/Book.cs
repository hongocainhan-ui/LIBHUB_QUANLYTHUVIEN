using LibraryOOP.Exceptions;

namespace LibraryOOP.Models;

public class Book
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Title { get; }
    public string Author { get; }
    public string Isbn { get; }

    // Trạng thái nội bộ: chỉ đổi qua các phương thức có kiểm tra (đóng gói)
    public bool IsAvailable { get; private set; } = true;

    public Book(string title, string author, string isbn)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Tên sách không được để trống.");
        Title = title;
        Author = author;
        Isbn = isbn;
    }

    // internal: chỉ các lớp trong cùng project (ví dụ Loan) mới gọi được
    internal void MarkBorrowed()
    {
        if (!IsAvailable)
            throw new BookUnavailableException(Title);
        IsAvailable = false;
    }

    internal void MarkReturned() => IsAvailable = true;

    public override string ToString() =>
        $"{Title} - {Author} {(IsAvailable ? "[Còn]" : "[Đã mượn]")}";
}
