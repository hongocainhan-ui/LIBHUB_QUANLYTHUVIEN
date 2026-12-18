using LibraryAPI.Data;
using Microsoft.EntityFrameworkCore;

// ===== 1. ĐĂNG KÝ DỊCH VỤ VÀO CONTAINER (Dependency Injection) =====
var builder = WebApplication.CreateBuilder(args);

// Cố định địa chỉ server để frontend biết gọi tới đâu
builder.WebHost.UseUrls("http://localhost:5000");

// Đăng ký DbContext dùng SQLite; chuỗi kết nối lấy từ appsettings.json
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddControllers();

// CORS: cho phép trang web ở nguồn khác (frontend) gọi API này.
// Đây là cấu hình cho môi trường học tập; thực tế nên giới hạn đúng địa chỉ frontend.
builder.Services.AddCors(options =>
    options.AddPolicy("FrontendPolicy", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// ===== 2. TẠO CSDL VÀ DỮ LIỆU MẪU KHI KHỞI ĐỘNG =====
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    db.Database.EnsureCreated();   // tạo file library.db và các bảng nếu chưa có
    DbSeeder.Seed(db);
}

// ===== 3. PIPELINE XỬ LÝ REQUEST (thứ tự middleware rất quan trọng) =====
app.UseCors("FrontendPolicy");
app.MapControllers();

app.Run();
