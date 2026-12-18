namespace LibraryOOP.Models;

// KẾ THỪA: Student "là một" Person, có thêm thuộc tính ClassName
public class Student : Person
{
    public string ClassName { get; }

    public Student(string fullName, string email, string className)
        : base(fullName, email)   // gọi constructor của lớp cha
    {
        ClassName = className;
    }

    // ĐA HÌNH: ghi đè thuộc tính trừu tượng của lớp cha
    public override int MaxBorrowLimit => 3;
    public override string RoleName => "Sinh viên";

    // ĐA HÌNH: ghi đè phương thức ảo, vẫn gọi lại bản của cha bằng base
    public override string GetSummary() => base.GetSummary() + $" - Lớp {ClassName}";
}
