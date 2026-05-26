/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Program.cs
 * Tầng xử lý     : Cấu hình khởi chạy ứng dụng
 * Người phụ trách: Việt Anh
 * Chức năng      : File này cấu hình service, database, session, xác thực cookie, middleware và route mặc định.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;

// Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        options.LoginPath = "/Account/Login";
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        options.AccessDeniedPath = "/Account/Denied";
        // Dòng dưới gán tên cookie đăng nhập riêng cho website để dễ quản lý.
        options.Cookie.Name = "PhoneStore.Auth";
        // Dòng dưới chặn JavaScript phía trình duyệt đọc cookie đăng nhập, giảm rủi ro khi có XSS.
        options.Cookie.HttpOnly = true;
        // Dòng dưới hạn chế gửi cookie trong request cross-site, giảm rủi ro CSRF.
        options.Cookie.SameSite = SameSiteMode.Lax;
        // Dòng dưới yêu cầu HTTPS khi chạy production, còn development cho phép theo request để dễ test local.
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        options.SlidingExpiration = true;
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

builder.Services.AddAuthorization();

builder.Services.AddSession(options =>
{
    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
    options.IdleTimeout = TimeSpan.FromHours(2);
    // Dòng dưới chặn JavaScript đọc cookie Session.
    options.Cookie.HttpOnly = true;
    // Dòng dưới hạn chế gửi cookie Session trong request cross-site.
    options.Cookie.SameSite = SameSiteMode.Lax;
    // Dòng dưới yêu cầu HTTPS khi chạy production, còn development cho phép theo request để dễ test local.
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    // Dòng dưới đánh dấu Session là cookie thiết yếu để giỏ hàng hoạt động ổn định.
    options.Cookie.IsEssential = true;
});

// Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
var app = builder.Build();

// Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
    var services = scope.ServiceProvider;
    // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
    var context = services.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
    DbSeeder.Seed(context);
}

app.Run();
