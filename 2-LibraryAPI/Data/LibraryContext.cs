using LibraryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Data;

// DbContext: "cầu nối" giữa code C# và CSDL.
// Mỗi DbSet<T> tương ứng một bảng.
public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Loan> Loans => Set<Loan>();

    // Cấu hình chi tiết bảng bằng Fluent API
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Mỗi ISBN và mỗi email chỉ xuất hiện một lần
        modelBuilder.Entity<Book>().HasIndex(b => b.Isbn).IsUnique();
        modelBuilder.Entity<Member>().HasIndex(m => m.Email).IsUnique();

        // Restrict: không cho xóa sách/độc giả đang có lịch sử mượn
        // (tránh mất dữ liệu lịch sử do xóa dây chuyền - cascade delete)
        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Book).WithMany()
            .HasForeignKey(l => l.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Member).WithMany()
            .HasForeignKey(l => l.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
