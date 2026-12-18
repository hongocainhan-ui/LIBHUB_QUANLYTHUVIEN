using LibraryOOP.Exceptions;
using LibraryOOP.Interfaces;
using LibraryOOP.Models;

namespace LibraryOOP.Services;

// Lớp nghiệp vụ (business logic): điều phối các đối tượng,
// không quan tâm dữ liệu được lưu ở đâu.
public class LibraryService
{
    private readonly IRepository<Book> _books;
    private readonly IRepository<Person> _members;
    private readonly IRepository<Loan> _loans;

    // Constructor injection: các repository được truyền từ ngoài vào
    public LibraryService(IRepository<Book> books,
                          IRepository<Person> members,
                          IRepository<Loan> loans)
    {
        _books = books;
        _members = members;
        _loans = loans;
    }

    public void AddBook(Book book) => _books.Add(book);
    public void AddMember(Person member) => _members.Add(member);

    public IReadOnlyList<Book> GetAllBooks() => _books.GetAll();
    public IReadOnlyList<Person> GetAllMembers() => _members.GetAll();
    public IReadOnlyList<Loan> GetAllLoans() => _loans.GetAll();

    // LINQ: lọc dữ liệu theo điều kiện
    public IEnumerable<Book> GetAvailableBooks() => _books.GetAll().Where(b => b.IsAvailable);
    public IEnumerable<Loan> GetOverdueLoans() => _loans.GetAll().Where(l => l.IsOverdue);

    public Loan BorrowBook(Guid bookId, Guid memberId)
    {
        var book = _books.FindBy(b => b.Id == bookId)
                   ?? throw new NotFoundException("sách");
        var member = _members.FindBy(m => m.Id == memberId)
                     ?? throw new NotFoundException("độc giả");

        // Đếm số sách độc giả đang mượn chưa trả
        int activeLoans = _loans.GetAll()
                                .Count(l => l.Member.Id == member.Id && !l.IsReturned);

        // ĐA HÌNH: MaxBorrowLimit là 3 hoặc 5 tùy loại đối tượng thực tế
        if (activeLoans >= member.MaxBorrowLimit)
            throw new BorrowLimitExceededException(member.FullName, member.MaxBorrowLimit);

        var loan = new Loan(book, member);   // constructor của Loan tự đánh dấu sách đã mượn
        _loans.Add(loan);
        return loan;
    }

    public void ReturnBook(Guid loanId)
    {
        var loan = _loans.FindBy(l => l.Id == loanId)
                   ?? throw new NotFoundException("phiếu mượn");
        loan.Return();
    }
}
