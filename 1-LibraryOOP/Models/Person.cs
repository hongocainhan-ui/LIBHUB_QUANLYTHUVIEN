namespace LibraryOOP.Models;

// LỚP TRỪU TƯỢNG (abstract): không thể tạo trực tiếp new Person(),
// chỉ dùng làm lớp cha cho Student và Teacher (KẾ THỪA).
public abstract class Person
{
    // ĐÓNG GÓI: Id chỉ đọc từ bên ngoài, không ai gán lại được
    public Guid Id { get; } = Guid.NewGuid();

    // protected set: chỉ lớp con mới được thay đổi
    public string FullName { get; protected set; }
    public string Email { get; protected set; }

    protected Person(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Họ tên không được để trống.");
        FullName = fullName;
        Email = email;
    }

    // PHƯƠNG THỨC TRỪU TƯỢNG: lớp con BẮT BUỘC phải tự định nghĩa
    public abstract int MaxBorrowLimit { get; }
    public abstract string RoleName { get; }

    // PHƯƠNG THỨC ẢO (virtual): lớp con có thể ghi đè (override) nếu cần
    public virtual string GetSummary() => $"[{RoleName}] {FullName} ({Email})";

    public override string ToString() => GetSummary();
}
