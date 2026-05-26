/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Controllers/AccountController.cs
 * Tầng xử lý     : Controller - xử lý request, nghiệp vụ và điều hướng
 * Người phụ trách: Việt Anh
 * Chức năng      : File này xử lý đăng ký, đăng nhập, đăng xuất, phân quyền và trang tài khoản.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using PhoneStore.Security;
using PhoneStore.ViewModels;

namespace PhoneStore.Controllers
{
    /// <summary>
    /// Lớp AccountController.
    /// Cách hoạt động:
    /// - Lớp này nhận dữ liệu đăng nhập/đăng ký, kiểm tra tài khoản, tạo cookie đăng nhập bằng Claims và điều hướng người dùng theo vai trò.
    /// - Người phụ trách: Việt Anh.
    /// </summary>
    public class AccountController : Controller
    {
        // Dòng dưới khai báo biến/hằng dùng chung trong class để các hàm tái sử dụng.
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Mục đích: Hàm/action AccountController dùng để thực hiện nghiệp vụ AccountController bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public AccountController(ApplicationDbContext context)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            _context = context;
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [AllowAnonymous]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action Login dùng để xử lý đăng nhập; GET hiển thị form, POST kiểm tra email/mật khẩu và tạo cookie đăng nhập.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult Login(string? returnUrl = null)
        {
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (User.Identity?.IsAuthenticated == true)
            {
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectByRole(User.FindFirstValue(ClaimTypes.Role));
            }

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(new LoginViewModel
            {
                ReturnUrl = returnUrl
            });
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [AllowAnonymous]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action Login dùng để xử lý đăng nhập; GET hiển thị form, POST kiểm tra email/mật khẩu và tạo cookie đăng nhập.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.Email = NormalizeEmail(model.Email);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!ModelState.IsValid)
            {
                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var user = await _context.UserAccounts
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .FirstOrDefaultAsync(x => x.Email == model.Email);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (user == null || !PasswordHelper.VerifyPassword(model.Password, user.PasswordHash))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!user.IsActive)
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError(string.Empty, "Tài khoản của bạn đang bị khóa.");
                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới tự nâng cấp hash mật khẩu cũ sang PBKDF2 sau khi người dùng đăng nhập đúng.
            if (PasswordHelper.NeedsRehash(user.PasswordHash))
            {
                // Dòng dưới tạo lại hash mạnh hơn từ mật khẩu vừa được xác thực thành công.
                user.PasswordHash = PasswordHelper.HashPassword(model.Password);
                // Dòng dưới lưu hash mới xuống database để lần đăng nhập sau dùng chuẩn bảo mật mới.
                await _context.SaveChangesAsync();
            }

            // Dòng dưới tạo phiên đăng nhập bằng cookie.
            await SignInAsync(user);

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Đăng nhập thành công.";

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return LocalRedirect(model.ReturnUrl);
            }

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectByRole(user.Role);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [AllowAnonymous]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action Register dùng để xử lý đăng ký; GET hiển thị form, POST validate, kiểm tra email trùng, băm mật khẩu và lưu tài khoản.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult Register()
        {
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (User.Identity?.IsAuthenticated == true)
            {
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectByRole(User.FindFirstValue(ClaimTypes.Role));
            }

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(new RegisterViewModel());
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [AllowAnonymous]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action Register dùng để xử lý đăng ký; GET hiển thị form, POST validate, kiểm tra email trùng, băm mật khẩu và lưu tài khoản.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            NormalizeRegisterModel(model);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (await _context.UserAccounts.AnyAsync(x => x.Email == model.Email))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError(nameof(model.Email), "Email đã được sử dụng.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!ModelState.IsValid)
            {
                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var user = new UserAccount
            {
                FullName = model.FullName,
                Email = model.Email,
                // Dòng dưới xử lý mật khẩu bằng cơ chế bảo mật.
                PasswordHash = PasswordHelper.HashPassword(model.Password),
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            // Dòng dưới đánh dấu thao tác thêm/sửa/xóa dữ liệu trong DbContext.
            _context.UserAccounts.Add(user);
            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            await _context.SaveChangesAsync();

            // Dòng dưới tạo phiên đăng nhập bằng cookie.
            await SignInAsync(user);

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Đăng ký thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction(nameof(Dashboard));
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Authorize]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action Dashboard dùng để hiển thị trang tổng quan bằng cách truy vấn số liệu, gom dữ liệu và trả về View.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public async Task<IActionResult> Dashboard()
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var userId = GetCurrentUserId();
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (userId == null)
            {
                // Dòng dưới xóa phiên đăng nhập hiện tại.
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction(nameof(Login));
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var user = await _context.UserAccounts
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(x => x.Orders)
                    .ThenInclude(o => o.OrderItems)
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .FirstOrDefaultAsync(x => x.Id == userId.Value);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (user == null)
            {
                // Dòng dưới xóa phiên đăng nhập hiện tại.
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction(nameof(Login));
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var model = new UserDashboardViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                Role = user.Role,
                TotalOrders = user.Orders.Count,
                TotalSpent = user.Orders
                    // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                    .Where(o => o.PaymentStatus == "Paid")
                    .Sum(o => o.TotalAmount),
                RecentOrders = user.Orders
                    // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(5)
                    .ToList()
            };

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(model);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Authorize]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action Logout dùng để đăng xuất bằng cách xóa cookie đăng nhập rồi chuyển về trang chủ.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public async Task<IActionResult> Logout()
        {
            // Dòng dưới xóa phiên đăng nhập hiện tại.
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Đã đăng xuất.";
            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("Index", "Home");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [AllowAnonymous]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action Denied dùng để thực hiện nghiệp vụ Denied bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult Denied()
        {
            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["ErrorMessage"] = "Bạn không có quyền truy cập chức năng này.";

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (User.Identity?.IsAuthenticated == true)
            {
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction(nameof(Dashboard));
            }

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Mục đích: Hàm/action SignInAsync dùng để thực hiện nghiệp vụ SignInAsync bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        // Dòng dưới tạo phiên đăng nhập bằng cookie.
        private async Task SignInAsync(UserAccount user)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role)
            };

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var principal = new ClaimsPrincipal(identity);

            // Dòng dưới tạo phiên đăng nhập bằng cookie.
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                });
        }

        /// <summary>
        /// Mục đích: Hàm/action RedirectByRole dùng để thực hiện nghiệp vụ RedirectByRole bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private IActionResult RedirectByRole(string? role)
        {
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("Dashboard", "Admin");
            }

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction(nameof(Dashboard));
        }

        /// <summary>
        /// Mục đích: Hàm/action GetCurrentUserId dùng để thực hiện nghiệp vụ GetCurrentUserId bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private int? GetCurrentUserId()
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (int.TryParse(claim, out var userId))
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return userId;
            }

            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return null;
        }

        /// <summary>
        /// Mục đích: Hàm/action NormalizeRegisterModel dùng để thực hiện nghiệp vụ NormalizeRegisterModel bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void NormalizeRegisterModel(RegisterViewModel model)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.FullName = NormalizeText(model.FullName);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.Email = NormalizeEmail(model.Email);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.PhoneNumber = NormalizeText(model.PhoneNumber);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.Address = NormalizeText(model.Address);
        }

        /// <summary>
        /// Mục đích: Hàm/action NormalizeEmail dùng để thực hiện nghiệp vụ NormalizeEmail bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private string NormalizeEmail(string? email)
        {
            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return NormalizeText(email).ToLowerInvariant();
        }

        /// <summary>
        /// Mục đích: Hàm/action NormalizeText dùng để thực hiện nghiệp vụ NormalizeText bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private string NormalizeText(string? value)
        {
            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
        }
    }
}
