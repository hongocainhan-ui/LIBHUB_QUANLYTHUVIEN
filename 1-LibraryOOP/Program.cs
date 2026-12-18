using LibraryOOP.Exceptions;
using LibraryOOP.Models;
using LibraryOOP.Repositories;
using LibraryOOP.Services;

namespace LibraryOOP;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Lắp ráp các thành phần (Dependency Injection thủ công):
        // tạo repository cụ thể rồi truyền vào service
        var service = new LibraryService(
            new InMemoryRepository<Book>(),
            new InMemoryRepository<Person>(),
            new InMemoryRepository<Loan>());

        SeedData(service);

        bool running = true;
        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine() ?? "";
            try
            {
                switch (choice)
                {
                    case "1": ShowBooks(service); break;
                    case "2": ShowMembers(service); break;
                    case "3": BorrowBook(service); break;
                    case "4": ReturnBook(service); break;
                    case "5": ShowLoans(service); break;
                    case "6": ShowOverdue(service); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
                }
            }
            catch (LibraryException ex)
            {
                // Bắt mọi lỗi nghiệp vụ bằng một khối catch
                Console.WriteLine($"Lỗi: {ex.Message}");
            }
            Console.WriteLine();
        }
        Console.WriteLine("Tạm biệt!");
    }

    private static void ShowMenu()
    {
        Console.WriteLine("===== QUẢN LÝ THƯ VIỆN =====");
        Console.WriteLine("1. Danh sách sách");
        Console.WriteLine("2. Danh sách độc giả");
        Console.WriteLine("3. Mượn sách");
        Console.WriteLine("4. Trả sách");
        Console.WriteLine("5. Danh sách phiếu mượn");
        Console.WriteLine("6. Phiếu quá hạn");
        Console.WriteLine("0. Thoát");
        Console.Write("Chọn: ");
    }

    private static void ShowBooks(LibraryService service)
    {
        foreach (var book in service.GetAllBooks())
            Console.WriteLine(book);   // gọi ToString() của Book
    }

    private static void ShowMembers(LibraryService service)
    {
        foreach (var member in service.GetAllMembers())
            Console.WriteLine(member); // ĐA HÌNH: mỗi loại in thông tin riêng
    }

    private static void BorrowBook(LibraryService service)
    {
        var book = Pick(service.GetAvailableBooks().ToList(), "sách");
        if (book is null) return;

        var member = Pick(service.GetAllMembers(), "độc giả");
        if (member is null) return;

        var loan = service.BorrowBook(book.Id, member.Id);
        Console.WriteLine($"Mượn thành công. Hạn trả: {loan.DueDate:dd/MM/yyyy}");
    }

    private static void ReturnBook(LibraryService service)
    {
        var active = service.GetAllLoans().Where(l => !l.IsReturned).ToList();
        var loan = Pick(active, "phiếu mượn");
        if (loan is null) return;

        service.ReturnBook(loan.Id);
        Console.WriteLine("Trả sách thành công.");
    }

    private static void ShowLoans(LibraryService service)
    {
        foreach (var loan in service.GetAllLoans())
            Console.WriteLine(loan);
    }

    private static void ShowOverdue(LibraryService service)
    {
        var overdue = service.GetOverdueLoans().ToList();
        if (overdue.Count == 0) Console.WriteLine("Không có phiếu quá hạn.");
        foreach (var loan in overdue)
            Console.WriteLine(loan);
    }

    // Generic method: hiển thị danh sách bất kỳ và để người dùng chọn theo số thứ tự
    private static T? Pick<T>(IReadOnlyList<T> items, string label) where T : class
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Danh sách trống.");
            return null;
        }

        for (int i = 0; i < items.Count; i++)
            Console.WriteLine($"  {i + 1}. {items[i]}");

        Console.Write($"Chọn {label} (nhập số): ");
        if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= items.Count)
            return items[n - 1];

        Console.WriteLine("Số không hợp lệ.");
        return null;
    }

    // Dữ liệu mẫu để chạy thử ngay
    private static void SeedData(LibraryService s)
    {
        s.AddBook(new Book("Lập trình hướng đối tượng", "Nguyễn Văn A", "978-0001"));
        s.AddBook(new Book("Cơ sở dữ liệu", "Trần Thị B", "978-0002"));
        s.AddBook(new Book("Mạng máy tính", "Lê Văn C", "978-0003"));
        s.AddBook(new Book("Phân tích thiết kế hệ thống", "Phạm Thị D", "978-0004"));

        s.AddMember(new Student("Trần Minh", "minh@sv.edu.vn", "CNTT K20"));
        s.AddMember(new Teacher("Lê Thị Hoa", "hoa@edu.vn", "Khoa CNTT"));
    }
}
