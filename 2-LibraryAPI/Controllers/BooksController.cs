using LibraryAPI.Data;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Controllers;

// Controller: nhận HTTP request, gọi CSDL, trả HTTP response.
// Route: api/books
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    // DEPENDENCY INJECTION: ASP.NET tự truyền LibraryContext vào constructor
    private readonly LibraryContext _db;

    public BooksController(LibraryContext db) => _db = db;

    // GET api/books?keyword=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetAll([FromQuery] string? keyword)
    {
        // IQueryable: câu lệnh SQL chỉ được tạo khi gọi ToListAsync
        var query = _db.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(b => b.Title.Contains(keyword) || b.Author.Contains(keyword));

        return Ok(await query.OrderBy(b => b.Title).ToListAsync());
    }

    // GET api/books/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> GetById(int id)
    {
        var book = await _db.Books.FindAsync(id);
        return book is null ? NotFound(new { message = "Không tìm thấy sách." }) : Ok(book);
    }

    // POST api/books
    [HttpPost]
    public async Task<ActionResult<Book>> Create(Book book)
    {
        if (await _db.Books.AnyAsync(b => b.Isbn == book.Isbn))
            return Conflict(new { message = "ISBN này đã tồn tại." });

        _db.Books.Add(book);
        await _db.SaveChangesAsync();   // ghi xuống CSDL, EF Core tự sinh Id

        // Trả về 201 Created kèm đường dẫn tới tài nguyên vừa tạo
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    // PUT api/books/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Book input)
    {
        if (id != input.Id)
            return BadRequest(new { message = "Id trên đường dẫn không khớp với dữ liệu." });

        var book = await _db.Books.FindAsync(id);
        if (book is null) return NotFound(new { message = "Không tìm thấy sách." });

        // Chỉ cập nhật các trường được phép sửa (không cho sửa trạng thái mượn trực tiếp)
        book.Title = input.Title;
        book.Author = input.Author;
        book.Isbn = input.Isbn;

        await _db.SaveChangesAsync();
        return NoContent();   // 204: thành công, không có nội dung trả về
    }

    // DELETE api/books/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return NotFound(new { message = "Không tìm thấy sách." });

        if (!book.IsAvailable)
            return BadRequest(new { message = "Sách đang được mượn, không thể xóa." });

        if (await _db.Loans.AnyAsync(l => l.BookId == id))
            return Conflict(new { message = "Sách đã có lịch sử mượn, không thể xóa." });

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
