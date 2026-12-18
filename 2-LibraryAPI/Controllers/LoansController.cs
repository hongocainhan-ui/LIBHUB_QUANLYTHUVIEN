using LibraryAPI.Data;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Controllers;

// Dữ liệu gửi lên khi mượn sách (record: kiểu dữ liệu bất biến, ngắn gọn)
public record BorrowRequest(int BookId, int MemberId);

// Route: api/loans
[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private const int LoanDays = 14;   // thời hạn mượn: 14 ngày
    private readonly LibraryContext _db;

    public LoansController(LibraryContext db) => _db = db;

    // GET api/loans: danh sách phiếu mượn kèm thông tin sách và độc giả
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Loan>>> GetAll()
    {
        // Include: nạp dữ liệu bảng liên quan (JOIN) để trả về Book và Member
        var loans = await _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .OrderByDescending(l => l.BorrowDate)
            .ToListAsync();
        return Ok(loans);
    }

    // POST api/loans/borrow
    [HttpPost("borrow")]
    public async Task<ActionResult<Loan>> Borrow(BorrowRequest req)
    {
        var book = await _db.Books.FindAsync(req.BookId);
        if (book is null) return NotFound(new { message = "Không tìm thấy sách." });

        var member = await _db.Members.FindAsync(req.MemberId);
        if (member is null) return NotFound(new { message = "Không tìm thấy độc giả." });

        // Quy tắc nghiệp vụ 1: sách phải đang có sẵn
        if (!book.IsAvailable)
            return Conflict(new { message = "Sách đang được mượn." });

        // Quy tắc nghiệp vụ 2: không vượt quá hạn mức của loại độc giả
        int activeLoans = await _db.Loans.CountAsync(l => l.MemberId == member.Id && l.ReturnDate == null);
        if (activeLoans >= member.MaxBorrow)
            return BadRequest(new { message = $"Độc giả đã mượn tối đa {member.MaxBorrow} cuốn." });

        var loan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            BorrowDate = DateTime.Today,
            DueDate = DateTime.Today.AddDays(LoanDays)
        };

        // Hai thay đổi (tạo phiếu + đổi trạng thái sách) được ghi trong MỘT SaveChanges,
        // EF Core chạy chúng trong một transaction: hoặc cả hai thành công, hoặc cả hai bị hủy.
        book.IsAvailable = false;
        _db.Loans.Add(loan);
        await _db.SaveChangesAsync();

        return Ok(loan);
    }

    // POST api/loans/5/return
    [HttpPost("{id:int}/return")]
    public async Task<IActionResult> Return(int id)
    {
        var loan = await _db.Loans.FindAsync(id);
        if (loan is null) return NotFound(new { message = "Không tìm thấy phiếu mượn." });

        if (loan.ReturnDate != null)
            return BadRequest(new { message = "Phiếu này đã được trả." });

        loan.ReturnDate = DateTime.Today;

        var book = await _db.Books.FindAsync(loan.BookId);
        if (book is not null) book.IsAvailable = true;

        await _db.SaveChangesAsync();
        return NoContent();
    }
}
