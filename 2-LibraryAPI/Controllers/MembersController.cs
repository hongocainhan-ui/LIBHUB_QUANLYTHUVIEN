using LibraryAPI.Data;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Controllers;

// Route: api/members
[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly LibraryContext _db;

    public MembersController(LibraryContext db) => _db = db;

    // GET api/members
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Member>>> GetAll()
    {
        return Ok(await _db.Members.OrderBy(m => m.FullName).ToListAsync());
    }

    // GET api/members/3
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Member>> GetById(int id)
    {
        var member = await _db.Members.FindAsync(id);
        return member is null ? NotFound(new { message = "Không tìm thấy độc giả." }) : Ok(member);
    }

    // POST api/members
    [HttpPost]
    public async Task<ActionResult<Member>> Create(Member member)
    {
        // [ApiController] đã tự kiểm tra các [Required], [EmailAddress]... trước khi vào hàm này
        if (await _db.Members.AnyAsync(m => m.Email == member.Email))
            return Conflict(new { message = "Email này đã được đăng ký." });

        _db.Members.Add(member);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
    }

    // PUT api/members/3
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Member input)
    {
        if (id != input.Id)
            return BadRequest(new { message = "Id không khớp." });

        var member = await _db.Members.FindAsync(id);
        if (member is null) return NotFound(new { message = "Không tìm thấy độc giả." });

        member.FullName = input.FullName;
        member.Email = input.Email;
        member.Type = input.Type;
        member.Info = input.Info;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/members/3
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var member = await _db.Members.FindAsync(id);
        if (member is null) return NotFound(new { message = "Không tìm thấy độc giả." });

        if (await _db.Loans.AnyAsync(l => l.MemberId == id))
            return Conflict(new { message = "Độc giả đã có lịch sử mượn, không thể xóa." });

        _db.Members.Remove(member);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
