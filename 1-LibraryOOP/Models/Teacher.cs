namespace LibraryOOP.Models;

// KẾ THỪA: Teacher cũng là một Person nhưng có thuộc tính Department
public class Teacher : Person
{
    public string Department { get; }

    public Teacher(string fullName, string email, string department)
        : base(fullName, email)
    {
        Department = department;
    }

    // Giảng viên được mượn nhiều sách hơn sinh viên (đa hình)
    public override int MaxBorrowLimit => 5;
    public override string RoleName => "Giảng viên";

    public override string GetSummary() => base.GetSummary() + $" - Khoa {Department}";
}
