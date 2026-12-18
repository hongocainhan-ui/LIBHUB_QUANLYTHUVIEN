namespace LibraryOOP.Exceptions;

// Lớp ngoại lệ cơ sở: mọi lỗi nghiệp vụ đều kế thừa từ đây,
// nhờ đó Program có thể bắt tất cả bằng MỘT khối catch.
public class LibraryException : Exception
{
    public LibraryException(string message) : base(message) { }
}

public class BookUnavailableException : LibraryException
{
    public BookUnavailableException(string title)
        : base($"Sách '{title}' đang được mượn.") { }
}

public class BorrowLimitExceededException : LibraryException
{
    public BorrowLimitExceededException(string name, int limit)
        : base($"{name} đã mượn tối đa {limit} cuốn.") { }
}

public class NotFoundException : LibraryException
{
    public NotFoundException(string entity)
        : base($"Không tìm thấy {entity}.") { }
}
