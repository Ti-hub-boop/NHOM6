/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Controllers/AdminController.cs
 * Tầng xử lý     : Controller - xử lý request, nghiệp vụ và điều hướng
 * Người phụ trách: Việt Anh
 * Chức năng      : File này xử lý toàn bộ khu vực quản trị: sản phẩm, danh mục, đơn hàng, người dùng, bài viết, thanh toán.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Models;
using PhoneStore.ViewModels;

namespace PhoneStore.Controllers
{
    // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
    [Authorize(Roles = "Admin")]
    /// <summary>
    /// Lớp AdminController.
    /// Cách hoạt động:
    /// - Lớp này nhận request từ khu vực admin, gọi DbContext để đọc/ghi dữ liệu, kiểm tra dữ liệu đầu vào, xử lý upload ảnh khi cần và trả View/Redirect để giao diện hiển thị kết quả.
    /// - Người phụ trách: Việt Anh.
    /// </summary>
    public class AdminController : Controller
    {
        // Dòng dưới khai báo biến/hằng dùng chung trong class để các hàm tái sử dụng.
        private static readonly HashSet<string> AllowedOrderStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "Pending",
            "Confirmed",
            "Shipping",
            "Completed",
            "Cancelled"
        };

        // Dòng dưới khai báo biến/hằng dùng chung trong class để các hàm tái sử dụng.
        private static readonly HashSet<string> AllowedPaymentStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "Unpaid",
            "Paid"
        };

        // Dòng dưới khai báo danh sách đuôi file ảnh được phép upload.
        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp",
            ".gif"
        };

        // Dòng dưới khai báo danh sách MIME type ảnh được phép upload.
        private static readonly HashSet<string> AllowedImageContentTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg",
            "image/png",
            "image/webp",
            "image/gif"
        };

        // Dòng dưới khai báo biến/hằng dùng chung trong class để các hàm tái sử dụng.
        private const long MaxImageSizeInBytes = 5 * 1024 * 1024;
        // Cấu hình thanh toán là cấu hình dùng chung toàn hệ thống, vì vậy chỉ nên có 1 bản ghi đang hoạt động.
        private const int PaymentSettingsSingletonId = 1;
        // Dòng dưới khai báo biến/hằng dùng chung trong class để các hàm tái sử dụng.
        private readonly ApplicationDbContext _context;
        // Dòng dưới khai báo biến/hằng dùng chung trong class để các hàm tái sử dụng.
        private readonly IWebHostEnvironment _webHostEnvironment;

        /// <summary>
        /// Mục đích: Hàm/action AdminController dùng để thực hiện nghiệp vụ AdminController bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public AdminController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            _context = context;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            _webHostEnvironment = webHostEnvironment;
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action Dashboard dùng để hiển thị trang tổng quan bằng cách truy vấn số liệu, gom dữ liệu và trả về View.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult Dashboard()
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var today = DateTime.Today;
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            int diff = (7 + ((int)today.DayOfWeek - (int)DayOfWeek.Monday)) % 7;
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var startOfWeek = today.AddDays(-diff);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var paidOrders = _context.Orders.Where(o => o.PaymentStatus == "Paid");

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            decimal revenueToday = paidOrders
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Where(o => o.CreatedAt.Date == today)
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .Sum(o => (decimal?)o.TotalAmount) ?? 0;

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            decimal revenueWeek = paidOrders
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Where(o => o.CreatedAt >= startOfWeek)
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .Sum(o => (decimal?)o.TotalAmount) ?? 0;

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            decimal revenueMonth = paidOrders
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Where(o => o.CreatedAt >= startOfMonth)
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .Sum(o => (decimal?)o.TotalAmount) ?? 0;

            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.TotalProducts = _context.Products.Count();
            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.TotalCategories = _context.Categories.Count();
            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.TotalOrders = _context.Orders.Count();
            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.TotalOutOfStock = _context.Products.Count(p => p.Stock == 0);
            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.TotalLowStock = _context.Products.Count(p => p.Stock > 0 && p.Stock <= 5);

            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.RevenueToday = revenueToday;
            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.RevenueWeek = revenueWeek;
            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.RevenueMonth = revenueMonth;

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var latestProducts = _context.Products
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(p => p.Category)
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .OrderByDescending(p => p.Id)
                .Take(5)
                .ToList();

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(latestProducts);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action CategoryList dùng để hiển thị danh sách danh mục để admin quản lý.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult CategoryList(string? keyword)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            keyword = NormalizeText(keyword);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var query = _context.Categories
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(c => c.Products)
                .AsQueryable();

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                query = query.Where(c =>
                    c.Name.Contains(keyword) ||
                    c.Slug.Contains(keyword));
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var categories = query
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .OrderByDescending(c => c.Id)
                .ToList();

            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.Keyword = keyword;

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(categories);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action CreateCategory dùng để thêm danh mục mới sau khi kiểm tra dữ liệu và slug.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult CreateCategory()
        {
            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(new Category());
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action CreateCategory dùng để thêm danh mục mới sau khi kiểm tra dữ liệu và slug.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult CreateCategory(Category model)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.Name = NormalizeText(model.Name);
            model.Slug = string.IsNullOrWhiteSpace(model.Slug)
                ? GenerateSlug(model.Name)
                : GenerateSlug(model.Slug);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Name", "Vui lòng nhập tên danh mục.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.Slug))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Slug", "Slug không hợp lệ.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (_context.Categories.Any(c => c.Slug == model.Slug))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Slug", "Slug đã tồn tại.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!ModelState.IsValid)
            {
                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var category = new Category
            {
                Name = model.Name,
                Slug = model.Slug
            };

            // Dòng dưới đánh dấu thao tác thêm/sửa/xóa dữ liệu trong DbContext.
            _context.Categories.Add(category);
            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Thêm danh mục thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("CategoryList");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action EditCategory dùng để cập nhật tên/slug danh mục rồi lưu database.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult EditCategory(int id)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (category == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(category);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action EditCategory dùng để cập nhật tên/slug danh mục rồi lưu database.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult EditCategory(Category model)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.Name = NormalizeText(model.Name);
            model.Slug = string.IsNullOrWhiteSpace(model.Slug)
                ? GenerateSlug(model.Name)
                : GenerateSlug(model.Slug);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Name", "Vui lòng nhập tên danh mục.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.Slug))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Slug", "Slug không hợp lệ.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (_context.Categories.Any(c => c.Slug == model.Slug && c.Id != model.Id))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Slug", "Slug đã tồn tại.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!ModelState.IsValid)
            {
                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var category = _context.Categories.FirstOrDefault(c => c.Id == model.Id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (category == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            category.Name = model.Name;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            category.Slug = model.Slug;

            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Cập nhật danh mục thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("CategoryList");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action DeleteCategory dùng để xóa danh mục nếu không vi phạm dữ liệu liên quan.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult DeleteCategory(int id)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var category = _context.Categories
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(c => c.Products)
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .FirstOrDefault(c => c.Id == id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (category == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (category.Products != null && category.Products.Any())
            {
                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["ErrorMessage"] = "Không thể xóa danh mục vì vẫn còn sản phẩm thuộc danh mục này.";
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("CategoryList");
            }

            // Dòng dưới đánh dấu thao tác thêm/sửa/xóa dữ liệu trong DbContext.
            _context.Categories.Remove(category);
            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Xóa danh mục thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("CategoryList");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action ProductList dùng để truy vấn và hiển thị danh sách sản phẩm cho admin, có thể lọc theo từ khóa.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult ProductList(string? keyword)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            keyword = NormalizeText(keyword);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var query = _context.Products
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(p => p.Category)
                .AsQueryable();

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                query = query.Where(p =>
                    p.ProductCode.Contains(keyword) ||
                    p.Name.Contains(keyword) ||
                    p.Brand.Contains(keyword));
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var products = query
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .OrderByDescending(p => p.Id)
                .ToList();

            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.Keyword = keyword;

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(products);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action CreateProduct dùng để thêm sản phẩm; GET hiển thị form, POST validate dữ liệu, lưu ảnh và lưu Product vào database.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult CreateProduct()
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var model = new ProductCreateViewModel();
            PopulateCategoryOptions(model);
            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(model);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action CreateProduct dùng để thêm sản phẩm; GET hiển thị form, POST validate dữ liệu, lưu ảnh và lưu Product vào database.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult CreateProduct(ProductCreateViewModel model)
        {
            PopulateCategoryOptions(model);
            NormalizeProductCreateModel(model);

            EnsureCategoriesExist();
            ValidateImageFile(model.ImageFile, nameof(model.ImageFile));
            ValidateImageFiles(model.DetailImageFiles, nameof(model.DetailImageFiles));

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!string.IsNullOrWhiteSpace(model.ProductCode) && _context.Products.Any(p => p.ProductCode == model.ProductCode))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError(nameof(model.ProductCode), "Mã sản phẩm đã tồn tại.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!ModelState.IsValid)
            {
                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            string imagePath = "/favicon.ico";

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                imagePath = SaveProductImage(model.ImageFile);
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var product = new Product
            {
                ProductCode = model.ProductCode,
                Name = model.Name,
                Brand = model.Brand,
                Price = model.Price,
                OriginalPrice = model.OriginalPrice,
                Stock = model.Stock,
                Description = model.Description,
                CategoryId = model.CategoryId,
                ImageUrl = string.IsNullOrWhiteSpace(imagePath) || imagePath == "/favicon.ico" ? "/images/no-image.svg" : imagePath,
                Ram = model.Ram,
                Storage = model.Storage,
                Color = model.Color,
                Screen = model.Screen,
                Camera = model.Camera,
                Battery = model.Battery,
                Chip = model.Chip,
                OperatingSystem = model.OperatingSystem,
                IsFeatured = model.IsFeatured,
                IsFlashSale = model.IsFlashSale,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            // Dòng dưới đánh dấu thao tác thêm/sửa/xóa dữ liệu trong DbContext.
            _context.Products.Add(product);
            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();

            SaveDetailImages(product.Id, model.DetailImageFiles);

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Thêm sản phẩm thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("ProductList");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action EditProduct dùng để sửa sản phẩm; GET nạp dữ liệu cũ, POST cập nhật thông tin/ảnh và lưu database.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult EditProduct(int id)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var product = _context.Products
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(p => p.ProductImages)
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .FirstOrDefault(p => p.Id == id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (product == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var model = new ProductEditViewModel
            {
                Id = product.Id,
                ProductCode = product.ProductCode,
                Name = product.Name,
                Brand = product.Brand,
                Price = product.Price,
                OriginalPrice = product.OriginalPrice,
                Stock = product.Stock,
                Description = product.Description,
                CategoryId = product.CategoryId,
                Ram = product.Ram,
                Storage = product.Storage,
                Color = product.Color,
                Screen = product.Screen,
                Camera = product.Camera,
                Battery = product.Battery,
                Chip = product.Chip,
                OperatingSystem = product.OperatingSystem,
                IsFeatured = product.IsFeatured,
                IsFlashSale = product.IsFlashSale,
                CurrentImageUrl = product.ImageUrl,
                CurrentDetailImageUrls = product.ProductImages
                    // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                    .OrderBy(pi => pi.DisplayOrder)
                    .ThenBy(pi => pi.Id)
                    // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                    .Select(pi => pi.ImageUrl)
                    .ToList()
            };

            PopulateCategoryOptions(model);
            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(model);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action EditProduct dùng để sửa sản phẩm; GET nạp dữ liệu cũ, POST cập nhật thông tin/ảnh và lưu database.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult EditProduct(ProductEditViewModel model)
        {
            PopulateCategoryOptions(model);
            NormalizeProductEditModel(model);

            EnsureCategoriesExist();
            ValidateImageFile(model.ImageFile, nameof(model.ImageFile));
            ValidateImageFiles(model.DetailImageFiles, nameof(model.DetailImageFiles));

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!string.IsNullOrWhiteSpace(model.ProductCode) && _context.Products.Any(p => p.ProductCode == model.ProductCode && p.Id != model.Id))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError(nameof(model.ProductCode), "Mã sản phẩm đã tồn tại.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!ModelState.IsValid)
            {
                model.CurrentDetailImageUrls = _context.ProductImages
                    // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                    .Where(pi => pi.ProductId == model.Id)
                    // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                    .OrderBy(pi => pi.DisplayOrder)
                    .ThenBy(pi => pi.Id)
                    // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                    .Select(pi => pi.ImageUrl)
                    .ToList();

                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var product = _context.Products
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(p => p.ProductImages)
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .FirstOrDefault(p => p.Id == model.Id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (product == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            product.ProductCode = model.ProductCode;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            product.Name = model.Name;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            product.Brand = model.Brand;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            product.Price = model.Price;
            product.OriginalPrice = model.OriginalPrice;
            product.Stock = model.Stock;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            product.Description = model.Description;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            product.CategoryId = model.CategoryId;
            product.Ram = model.Ram;
            product.Storage = model.Storage;
            product.Color = model.Color;
            product.Screen = model.Screen;
            product.Camera = model.Camera;
            product.Battery = model.Battery;
            product.Chip = model.Chip;
            product.OperatingSystem = model.OperatingSystem;
            product.IsFeatured = model.IsFeatured;
            product.IsFlashSale = model.IsFlashSale;
            product.UpdatedAt = DateTime.Now;

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (!string.IsNullOrWhiteSpace(product.ImageUrl) && product.ImageUrl != "/favicon.ico")
                {
                    DeletePhysicalFile(product.ImageUrl);
                }

                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                product.ImageUrl = SaveProductImage(model.ImageFile);
            }

            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();

            SaveDetailImages(product.Id, model.DetailImageFiles);

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Cập nhật sản phẩm thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("EditProduct", new { id = product.Id });
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action DeleteProduct dùng để xóa sản phẩm và các ảnh liên quan khỏi database/hệ thống file.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult DeleteProduct(int id)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var product = _context.Products
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(p => p.ProductImages)
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .FirstOrDefault(p => p.Id == id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (product == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!string.IsNullOrWhiteSpace(product.ImageUrl) && product.ImageUrl != "/favicon.ico")
            {
                DeletePhysicalFile(product.ImageUrl);
            }

            // Dòng dưới lặp qua danh sách để xử lý từng phần tử.
            foreach (var image in product.ProductImages)
            {
                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (!string.IsNullOrWhiteSpace(image.ImageUrl))
                {
                    DeletePhysicalFile(image.ImageUrl);
                }
            }

            // Dòng dưới đánh dấu thao tác thêm/sửa/xóa dữ liệu trong DbContext.
            _context.Products.Remove(product);
            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Xóa sản phẩm thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("ProductList");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action OrderList dùng để hiển thị danh sách đơn hàng, có thể lọc theo trạng thái/từ khóa.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult OrderList(string? keyword)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            keyword = NormalizeText(keyword);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var query = _context.Orders
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(o => o.OrderItems)
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(o => o.UserAccount)
                .AsQueryable();

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                query = query.Where(o =>
                    o.OrderCode.Contains(keyword) ||
                    o.CustomerName.Contains(keyword) ||
                    o.PhoneNumber.Contains(keyword));
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var orders = query
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .OrderByDescending(o => o.Id)
                .ToList();

            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.Keyword = keyword;

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(orders);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action OrderDetails dùng để nạp đơn hàng kèm chi tiết sản phẩm để admin xem đầy đủ.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult OrderDetails(int id)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var order = _context.Orders
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(o => o.OrderItems)
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(o => o.UserAccount)
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .FirstOrDefault(o => o.Id == id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (order == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(order);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action UpdateOrderStatus dùng để kiểm tra trạng thái hợp lệ rồi cập nhật trạng thái đơn/thanh toán.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult UpdateOrderStatus(int id, string status, string paymentStatus)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            status = NormalizeText(status);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            paymentStatus = NormalizeText(paymentStatus);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (order == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!AllowedOrderStatuses.Contains(status))
            {
                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["ErrorMessage"] = "Trạng thái đơn hàng không hợp lệ.";
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("OrderDetails", new { id });
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!AllowedPaymentStatuses.Contains(paymentStatus))
            {
                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["ErrorMessage"] = "Trạng thái thanh toán không hợp lệ.";
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("OrderDetails", new { id });
            }

            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            order.Status = status;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            order.PaymentStatus = paymentStatus;

            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Cập nhật trạng thái đơn hàng thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("OrderDetails", new { id = order.Id });
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action PaymentSettings dùng để hiển thị/cập nhật thông tin thanh toán và ảnh QR.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult PaymentSettings()
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var settings = GetOrCreatePaymentSettings();

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var model = new PaymentSettingsViewModel
            {
                Id = settings.Id,
                BankName = settings.BankName,
                BankAccountNumber = settings.BankAccountNumber,
                BankAccountHolder = settings.BankAccountHolder,
                CurrentBankQrImageUrl = settings.BankQrImageUrl,
                MomoPhoneNumber = settings.MomoPhoneNumber,
                MomoAccountName = settings.MomoAccountName,
                CurrentMomoQrImageUrl = settings.MomoQrImageUrl,
                TransferNotePrefix = settings.TransferNotePrefix
            };

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(model);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action PaymentSettings dùng để hiển thị/cập nhật thông tin thanh toán và ảnh QR.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult PaymentSettings(PaymentSettingsViewModel model)
        {
            NormalizePaymentSettingsModel(model);
            ValidateImageFile(model.BankQrImageFile, nameof(model.BankQrImageFile));
            ValidateImageFile(model.MomoQrImageFile, nameof(model.MomoQrImageFile));

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!ModelState.IsValid)
            {
                HydrateCurrentPaymentImages(model);
                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới luôn lấy đúng bản ghi cấu hình thanh toán đang dùng.
            // Không dùng FirstOrDefault trực tiếp nữa vì nếu database lỡ có nhiều dòng rỗng/cũ,
            // trang người dùng có thể đọc nhầm dòng rỗng nên không thấy QR và thông tin thanh toán.
            var settings = GetOrCreatePaymentSettings();

            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            settings.BankName = model.BankName;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            settings.BankAccountNumber = model.BankAccountNumber;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            settings.BankAccountHolder = model.BankAccountHolder;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            settings.MomoPhoneNumber = model.MomoPhoneNumber;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            settings.MomoAccountName = model.MomoAccountName;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            settings.TransferNotePrefix = model.TransferNotePrefix;

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (model.BankQrImageFile != null && model.BankQrImageFile.Length > 0)
            {
                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (!string.IsNullOrWhiteSpace(settings.BankQrImageUrl))
                {
                    DeletePhysicalFile(settings.BankQrImageUrl);
                }

                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                settings.BankQrImageUrl = SavePaymentImage(model.BankQrImageFile);
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (model.MomoQrImageFile != null && model.MomoQrImageFile.Length > 0)
            {
                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (!string.IsNullOrWhiteSpace(settings.MomoQrImageUrl))
                {
                    DeletePhysicalFile(settings.MomoQrImageUrl);
                }

                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                settings.MomoQrImageUrl = SavePaymentImage(model.MomoQrImageFile);
            }

            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            settings.UpdatedAt = DateTime.Now;

            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Cập nhật cấu hình thanh toán thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("PaymentSettings");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action UserList dùng để hiển thị danh sách tài khoản người dùng.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult UserList(string? keyword)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            keyword = NormalizeText(keyword);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var query = _context.UserAccounts
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(u => u.Orders)
                .AsQueryable();

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                query = query.Where(u =>
                    u.FullName.Contains(keyword) ||
                    u.Email.Contains(keyword) ||
                    u.PhoneNumber.Contains(keyword));
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var users = query
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .OrderByDescending(u => u.Id)
                .ToList();

            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.Keyword = keyword;

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(users);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action UserDetails dùng để hiển thị thông tin người dùng kèm lịch sử đơn hàng.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult UserDetails(int id)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var user = _context.UserAccounts
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Include(u => u.Orders)
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .FirstOrDefault(u => u.Id == id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (user == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(user);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action BlogList dùng để hiển thị danh sách bài viết trong admin.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult BlogList(string? keyword)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            keyword = NormalizeText(keyword);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var query = _context.BlogPosts.AsQueryable();

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                query = query.Where(x =>
                    x.Title.Contains(keyword) ||
                    x.Slug.Contains(keyword) ||
                    x.Summary.Contains(keyword));
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var posts = query
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .OrderByDescending(x => x.PublishedAt)
                .ThenByDescending(x => x.Id)
                .ToList();

            // Dòng dưới truyền dữ liệu phụ từ Controller sang View.
            ViewBag.Keyword = keyword;

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(posts);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action CreateBlog dùng để thêm bài viết mới sau khi chuẩn hóa slug và kiểm tra dữ liệu.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult CreateBlog()
        {
            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(new BlogPost
            {
                IsPublished = true,
                PublishedAt = DateTime.Now
            });
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action CreateBlog dùng để thêm bài viết mới sau khi chuẩn hóa slug và kiểm tra dữ liệu.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult CreateBlog(BlogPost model)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.Title = NormalizeText(model.Title);
            model.Slug = string.IsNullOrWhiteSpace(model.Slug)
                ? GenerateSlug(model.Title)
                : GenerateSlug(model.Slug);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.Summary = NormalizeText(model.Summary);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.ThumbnailUrl = NormalizeText(model.ThumbnailUrl);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.Content = NormalizeText(model.Content);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Title", "Vui lòng nhập tiêu đề.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.Slug))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Slug", "Slug không hợp lệ.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.Content))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Content", "Vui lòng nhập nội dung bài viết.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (_context.BlogPosts.Any(x => x.Slug == model.Slug))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Slug", "Slug đã tồn tại.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!ModelState.IsValid)
            {
                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.CreatedAt = DateTime.Now;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.UpdatedAt = DateTime.Now;

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (model.PublishedAt == default)
            {
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                model.PublishedAt = DateTime.Now;
            }

            // Dòng dưới đánh dấu thao tác thêm/sửa/xóa dữ liệu trong DbContext.
            _context.BlogPosts.Add(model);
            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Thêm bài viết thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("BlogList");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action EditBlog dùng để cập nhật nội dung, slug và trạng thái xuất bản của bài viết.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult EditBlog(int id)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var post = _context.BlogPosts.FirstOrDefault(x => x.Id == id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (post == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(post);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action EditBlog dùng để cập nhật nội dung, slug và trạng thái xuất bản của bài viết.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult EditBlog(BlogPost model)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.Title = NormalizeText(model.Title);
            model.Slug = string.IsNullOrWhiteSpace(model.Slug)
                ? GenerateSlug(model.Title)
                : GenerateSlug(model.Slug);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.Summary = NormalizeText(model.Summary);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.ThumbnailUrl = NormalizeText(model.ThumbnailUrl);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.Content = NormalizeText(model.Content);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Title", "Vui lòng nhập tiêu đề.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.Slug))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Slug", "Slug không hợp lệ.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.Content))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Content", "Vui lòng nhập nội dung bài viết.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (_context.BlogPosts.Any(x => x.Slug == model.Slug && x.Id != model.Id))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError("Slug", "Slug đã tồn tại.");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!ModelState.IsValid)
            {
                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var post = _context.BlogPosts.FirstOrDefault(x => x.Id == model.Id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (post == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            post.Title = model.Title;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            post.Slug = model.Slug;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            post.Summary = model.Summary;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            post.Content = model.Content;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            post.ThumbnailUrl = model.ThumbnailUrl;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            post.IsPublished = model.IsPublished;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            post.PublishedAt = model.PublishedAt == default ? post.PublishedAt : model.PublishedAt;
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            post.UpdatedAt = DateTime.Now;

            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Cập nhật bài viết thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("BlogList");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action DeleteBlog dùng để xóa bài viết theo id.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult DeleteBlog(int id)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var post = _context.BlogPosts.FirstOrDefault(x => x.Id == id);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (post == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới đánh dấu thao tác thêm/sửa/xóa dữ liệu trong DbContext.
            _context.BlogPosts.Remove(post);
            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Xóa bài viết thành công.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("BlogList");
        }


        [HttpGet]
        /// <summary>
        /// Mục đích: Hiển thị danh sách phiếu thu cũ lên đời mà khách đã gửi.
        /// Cách hoạt động: Admin có thể lọc theo từ khóa, xem máy cũ, giá dự kiến và trạng thái xử lý.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult TradeInList(string? keyword)
        {
            keyword = NormalizeText(keyword);

            var query = _context.TradeInRequests.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    x.RequestCode.Contains(keyword) ||
                    x.CustomerName.Contains(keyword) ||
                    x.PhoneNumber.Contains(keyword) ||
                    x.OldDeviceName.Contains(keyword));
            }

            ViewBag.Keyword = keyword;

            var requests = query
                .OrderByDescending(x => x.Id)
                .ToList();

            return View(requests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Cập nhật trạng thái xử lý phiếu thu cũ lên đời.
        /// Cách hoạt động: Admin chọn trạng thái mới, Controller kiểm tra phiếu tồn tại rồi lưu xuống database.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult UpdateTradeInStatus(int id, string status)
        {
            status = NormalizeText(status);

            var request = _context.TradeInRequests.FirstOrDefault(x => x.Id == id);
            if (request == null)
            {
                return NotFound();
            }

            var allowedStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "New",
                "Contacted",
                "Approved",
                "Rejected",
                "Completed"
            };

            if (!allowedStatuses.Contains(status))
            {
                TempData["ErrorMessage"] = "Trạng thái phiếu thu cũ không hợp lệ.";
                return RedirectToAction("TradeInList");
            }

            request.Status = status;
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Cập nhật trạng thái phiếu thu cũ thành công.";
            return RedirectToAction("TradeInList");
        }

        /// <summary>
        /// Mục đích: Hàm/action PopulateCategoryOptions dùng để thực hiện nghiệp vụ PopulateCategoryOptions bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void PopulateCategoryOptions(ProductCreateViewModel model)
        {
            model.Categories = _context.Categories
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .OrderBy(c => c.Name)
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();
        }

        /// <summary>
        /// Mục đích: Hàm/action PopulateCategoryOptions dùng để thực hiện nghiệp vụ PopulateCategoryOptions bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void PopulateCategoryOptions(ProductEditViewModel model)
        {
            model.Categories = _context.Categories
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .OrderBy(c => c.Name)
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();
        }

        /// <summary>
        /// Mục đích: Hàm/action EnsureCategoriesExist dùng để thực hiện nghiệp vụ EnsureCategoriesExist bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void EnsureCategoriesExist()
        {
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!_context.Categories.Any())
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError(nameof(ProductCreateViewModel.CategoryId), "Cần tạo ít nhất 1 danh mục trước khi thêm sản phẩm.");
            }
        }

        /// <summary>
        /// Mục đích: Hàm/action NormalizeProductCreateModel dùng để thực hiện nghiệp vụ NormalizeProductCreateModel bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void NormalizeProductCreateModel(ProductCreateViewModel model)
        {
            model.ProductCode = NormalizeText(model.ProductCode);
            model.Name = NormalizeText(model.Name);
            model.Brand = NormalizeText(model.Brand);
            model.Description = NormalizeText(model.Description);
            model.Ram = NormalizeText(model.Ram);
            model.Storage = NormalizeText(model.Storage);
            model.Color = NormalizeText(model.Color);
            model.Screen = NormalizeText(model.Screen);
            model.Camera = NormalizeText(model.Camera);
            model.Battery = NormalizeText(model.Battery);
            model.Chip = NormalizeText(model.Chip);
            model.OperatingSystem = NormalizeText(model.OperatingSystem);
        }

        /// <summary>
        /// Mục đích: Hàm/action NormalizeProductEditModel dùng để thực hiện nghiệp vụ NormalizeProductEditModel bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void NormalizeProductEditModel(ProductEditViewModel model)
        {
            model.ProductCode = NormalizeText(model.ProductCode);
            model.Name = NormalizeText(model.Name);
            model.Brand = NormalizeText(model.Brand);
            model.Description = NormalizeText(model.Description);
            model.Ram = NormalizeText(model.Ram);
            model.Storage = NormalizeText(model.Storage);
            model.Color = NormalizeText(model.Color);
            model.Screen = NormalizeText(model.Screen);
            model.Camera = NormalizeText(model.Camera);
            model.Battery = NormalizeText(model.Battery);
            model.Chip = NormalizeText(model.Chip);
            model.OperatingSystem = NormalizeText(model.OperatingSystem);
        }

        /// <summary>
        /// Mục đích: Hàm/action NormalizePaymentSettingsModel dùng để thực hiện nghiệp vụ NormalizePaymentSettingsModel bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void NormalizePaymentSettingsModel(PaymentSettingsViewModel model)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.BankName = NormalizeText(model.BankName);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.BankAccountNumber = NormalizeText(model.BankAccountNumber);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.BankAccountHolder = NormalizeText(model.BankAccountHolder);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.MomoPhoneNumber = NormalizeText(model.MomoPhoneNumber);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.MomoAccountName = NormalizeText(model.MomoAccountName);
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            model.TransferNotePrefix = NormalizeText(model.TransferNotePrefix);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.TransferNotePrefix))
            {
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                model.TransferNotePrefix = "THANHTOAN";
            }
        }

        /// <summary>
        /// Mục đích: Hàm/action GetOrCreatePaymentSettings dùng để thực hiện nghiệp vụ GetOrCreatePaymentSettings bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private PaymentSetting GetOrCreatePaymentSettings()
        {
            // Dòng dưới lấy toàn bộ cấu hình thanh toán hiện có trong database.
            // Lý do: các bản trước có thể đã tạo nhiều dòng PaymentSettings; nếu đọc nhầm dòng rỗng thì checkout sẽ không hiện QR.
            var allSettings = _context.PaymentSettings
                .OrderBy(x => x.Id)
                .ToList();

            // Nếu chưa có dòng nào, tạo dòng đầu tiên để admin nhập cấu hình.
            if (!allSettings.Any())
            {
                var newSettings = new PaymentSetting
                {
                    BankName = string.Empty,
                    BankAccountNumber = string.Empty,
                    BankAccountHolder = string.Empty,
                    BankQrImageUrl = string.Empty,
                    MomoPhoneNumber = string.Empty,
                    MomoAccountName = string.Empty,
                    MomoQrImageUrl = string.Empty,
                    TransferNotePrefix = "THANHTOAN",
                    UpdatedAt = DateTime.Now
                };

                _context.PaymentSettings.Add(newSettings);
                _context.SaveChanges();
                return newSettings;
            }

            // Dòng dưới ưu tiên bản ghi có dữ liệu thật và được cập nhật mới nhất.
            // Cách này vá lỗi admin đã cấu hình rồi nhưng checkout vẫn lấy phải bản ghi trống.
            var activeSettings = allSettings
                .OrderByDescending(HasAnyPaymentData)
                .ThenByDescending(x => x.UpdatedAt)
                .ThenByDescending(x => x.Id)
                .First();

            // Nếu tiền tố chuyển khoản bị trống thì tự gán giá trị mặc định.
            if (string.IsNullOrWhiteSpace(activeSettings.TransferNotePrefix))
            {
                activeSettings.TransferNotePrefix = "THANHTOAN";
            }

            // Dòng dưới dọn các bản ghi cấu hình thanh toán thừa để hệ thống chỉ còn 1 nguồn dữ liệu.
            // Việc này giúp admin và trang khách hàng luôn đọc cùng một cấu hình.
            var duplicatedSettings = allSettings
                .Where(x => x.Id != activeSettings.Id)
                .ToList();

            if (duplicatedSettings.Any())
            {
                _context.PaymentSettings.RemoveRange(duplicatedSettings);
                _context.SaveChanges();
            }
            else if (_context.Entry(activeSettings).State == EntityState.Modified)
            {
                _context.SaveChanges();
            }

            return activeSettings;
        }

        private static bool HasAnyPaymentData(PaymentSetting settings)
        {
            // Dòng dưới xác định bản ghi cấu hình có dữ liệu thật hay chỉ là dòng rỗng được tạo tự động.
            return !string.IsNullOrWhiteSpace(settings.BankName) ||
                   !string.IsNullOrWhiteSpace(settings.BankAccountNumber) ||
                   !string.IsNullOrWhiteSpace(settings.BankAccountHolder) ||
                   !string.IsNullOrWhiteSpace(settings.BankQrImageUrl) ||
                   !string.IsNullOrWhiteSpace(settings.MomoPhoneNumber) ||
                   !string.IsNullOrWhiteSpace(settings.MomoAccountName) ||
                   !string.IsNullOrWhiteSpace(settings.MomoQrImageUrl);
        }

        /// <summary>
        /// Mục đích: Hàm/action HydrateCurrentPaymentImages dùng để thực hiện nghiệp vụ HydrateCurrentPaymentImages bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void HydrateCurrentPaymentImages(PaymentSettingsViewModel model)
        {
            // Dòng dưới lấy đúng bản ghi cấu hình đang hoạt động để trả lại View khi validate lỗi.
            var settings = GetOrCreatePaymentSettings();

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.CurrentBankQrImageUrl))
            {
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                model.CurrentBankQrImageUrl = settings.BankQrImageUrl;
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(model.CurrentMomoQrImageUrl))
            {
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                model.CurrentMomoQrImageUrl = settings.MomoQrImageUrl;
            }
        }

        /// <summary>
        /// Mục đích: Hàm/action ValidateImageFiles dùng để thực hiện nghiệp vụ ValidateImageFiles bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void ValidateImageFiles(IEnumerable<IFormFile>? files, string modelKey)
        {
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (files == null)
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return;
            }

            // Dòng dưới lặp qua danh sách để xử lý từng phần tử.
            foreach (var file in files.Where(f => f != null && f.Length > 0))
            {
                ValidateImageFile(file, modelKey);
            }
        }

        /// <summary>
        /// Mục đích: Hàm/action ValidateImageFile dùng để thực hiện nghiệp vụ ValidateImageFile bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void ValidateImageFile(IFormFile? file, string modelKey)
        {
            // Dòng dưới kiểm tra người dùng có chọn file ảnh hay không.
            if (file == null || file.Length == 0)
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return;
            }

            // Dòng dưới lấy đuôi file và chuyển về chữ thường để kiểm tra thống nhất.
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            // Dòng dưới kiểm tra đuôi file có thuộc danh sách ảnh được phép hay không.
            if (string.IsNullOrWhiteSpace(extension) || !AllowedImageExtensions.Contains(extension))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError(modelKey, "Chỉ chấp nhận file ảnh: jpg, jpeg, png, webp, gif.");
            }

            // Dòng dưới kiểm tra MIME type để hạn chế file giả mạo chỉ đổi đuôi thành ảnh.
            if (!AllowedImageContentTypes.Contains(file.ContentType))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError(modelKey, "Nội dung file không đúng định dạng ảnh hợp lệ.");
            }

            // Dòng dưới kiểm tra chữ ký file để xác nhận nội dung thật sự là ảnh.
            if (!string.IsNullOrWhiteSpace(extension) && !HasValidImageSignature(file, extension))
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError(modelKey, "File tải lên không phải ảnh hợp lệ hoặc đã bị đổi đuôi.");
            }

            // Dòng dưới kiểm tra dung lượng ảnh để tránh upload file quá lớn.
            if (file.Length > MaxImageSizeInBytes)
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError(modelKey, "Dung lượng ảnh tối đa là 5MB.");
            }
        }

        private static bool HasValidImageSignature(IFormFile file, string extension)
        {
            try
            {
                // Dòng dưới mở luồng đọc file upload để kiểm tra các byte đầu tiên.
                using var stream = file.OpenReadStream();

                // Dòng dưới đọc tối đa 12 byte đầu file vì đủ để nhận biết jpg/png/gif/webp.
                Span<byte> header = stackalloc byte[12];
                var bytesRead = stream.Read(header);
                var bytes = header[..bytesRead];

                // Dòng dưới nhận biết ảnh JPEG bằng chữ ký FF D8 FF.
                if (extension is ".jpg" or ".jpeg")
                {
                    return bytesRead >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF;
                }

                // Dòng dưới nhận biết ảnh PNG bằng chữ ký 89 50 4E 47 0D 0A 1A 0A.
                if (extension == ".png")
                {
                    return bytesRead >= 8 &&
                           bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47 &&
                           bytes[4] == 0x0D && bytes[5] == 0x0A && bytes[6] == 0x1A && bytes[7] == 0x0A;
                }

                // Dòng dưới nhận biết ảnh GIF bằng chữ ký GIF87a hoặc GIF89a.
                if (extension == ".gif")
                {
                    return bytesRead >= 6 &&
                           bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46 &&
                           bytes[3] == 0x38 && (bytes[4] == 0x37 || bytes[4] == 0x39) && bytes[5] == 0x61;
                }

                // Dòng dưới nhận biết ảnh WEBP bằng định dạng RIFF....WEBP.
                if (extension == ".webp")
                {
                    return bytesRead >= 12 &&
                           bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 &&
                           bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50;
                }

                // Dòng dưới trả false nếu đuôi file không thuộc nhóm đã hỗ trợ kiểm tra chữ ký.
                return false;
            }
            catch
            {
                // Dòng dưới trả false nếu không thể đọc file upload.
                return false;
            }
        }

        /// <summary>
        /// Mục đích: Hàm/action SaveProductImage dùng để thực hiện nghiệp vụ SaveProductImage bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private string SaveProductImage(IFormFile file)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadsFolder);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var fileName = $"{Guid.NewGuid()}{extension}";
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(stream);

            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return $"/images/products/{fileName}";
        }

        /// <summary>
        /// Mục đích: Hàm/action SaveDetailImages dùng để thực hiện nghiệp vụ SaveDetailImages bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void SaveDetailImages(int productId, List<IFormFile>? files)
        {
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (files == null || !files.Any(f => f.Length > 0))
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return;
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products", "details");
            Directory.CreateDirectory(uploadsFolder);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            int currentMaxOrder = _context.ProductImages
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Where(pi => pi.ProductId == productId)
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Select(pi => (int?)pi.DisplayOrder)
                .Max() ?? 0;

            // Dòng dưới lặp qua danh sách để xử lý từng phần tử.
            foreach (var file in files.Where(f => f.Length > 0))
            {
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var fileName = $"{Guid.NewGuid()}{extension}";
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var filePath = Path.Combine(uploadsFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                file.CopyTo(stream);

                currentMaxOrder++;

                // Dòng dưới đánh dấu thao tác thêm/sửa/xóa dữ liệu trong DbContext.
                _context.ProductImages.Add(new ProductImage
                {
                    ProductId = productId,
                    ImageUrl = $"/images/products/details/{fileName}",
                    DisplayOrder = currentMaxOrder
                });
            }

            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            _context.SaveChanges();
        }

        /// <summary>
        /// Mục đích: Hàm/action DeletePhysicalFile dùng để thực hiện nghiệp vụ DeletePhysicalFile bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void DeletePhysicalFile(string relativePath)
        {
            // Dòng dưới bỏ qua đường dẫn rỗng hoặc ảnh lấy từ website bên ngoài.
            if (string.IsNullOrWhiteSpace(relativePath) || relativePath.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return;
            }

            // Dòng dưới lấy đường dẫn tuyệt đối của thư mục images được phép thao tác.
            var imagesRoot = Path.GetFullPath(Path.Combine(_webHostEnvironment.WebRootPath, "images"));

            // Dòng dưới chuẩn hóa đường dẫn tương đối lấy từ database.
            var normalized = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);

            // Dòng dưới lấy đường dẫn tuyệt đối của file cần xóa.
            var fullPath = Path.GetFullPath(Path.Combine(_webHostEnvironment.WebRootPath, normalized));

            // Dòng dưới thêm dấu phân cách để tránh nhầm thư mục images2 là con của images.
            var imagesRootWithSeparator = imagesRoot.EndsWith(Path.DirectorySeparatorChar)
                ? imagesRoot
                : imagesRoot + Path.DirectorySeparatorChar;

            // Dòng dưới chặn xóa file nằm ngoài wwwroot/images để tránh path traversal hoặc xóa nhầm file hệ thống.
            if (!fullPath.Equals(imagesRoot, StringComparison.OrdinalIgnoreCase) &&
                !fullPath.StartsWith(imagesRootWithSeparator, StringComparison.OrdinalIgnoreCase))
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return;
            }

            // Dòng dưới kiểm tra file có tồn tại trước khi xóa để tránh lỗi runtime.
            if (System.IO.File.Exists(fullPath))
            {
                // Dòng dưới xóa file ảnh vật lý khỏi thư mục wwwroot/images.
                System.IO.File.Delete(fullPath);
            }
        }

        /// <summary>
        /// Mục đích: Hàm/action SavePaymentImage dùng để thực hiện nghiệp vụ SavePaymentImage bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private string SavePaymentImage(IFormFile file)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "payments");
            Directory.CreateDirectory(uploadsFolder);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var fileName = $"{Guid.NewGuid()}{extension}";
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(stream);

            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return $"/images/payments/{fileName}";
        }

        /// <summary>
        /// Mục đích: Hàm/action GenerateSlug dùng để thực hiện nghiệp vụ GenerateSlug bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private string GenerateSlug(string input)
        {
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(input))
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return string.Empty;
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var slug = input.Trim().ToLowerInvariant();

            slug = slug
                .Replace("á", "a").Replace("à", "a").Replace("ả", "a").Replace("ã", "a").Replace("ạ", "a")
                .Replace("ă", "a").Replace("ắ", "a").Replace("ằ", "a").Replace("ẳ", "a").Replace("ẵ", "a").Replace("ặ", "a")
                .Replace("â", "a").Replace("ấ", "a").Replace("ầ", "a").Replace("ẩ", "a").Replace("ẫ", "a").Replace("ậ", "a")
                .Replace("é", "e").Replace("è", "e").Replace("ẻ", "e").Replace("ẽ", "e").Replace("ẹ", "e")
                .Replace("ê", "e").Replace("ế", "e").Replace("ề", "e").Replace("ể", "e").Replace("ễ", "e").Replace("ệ", "e")
                .Replace("í", "i").Replace("ì", "i").Replace("ỉ", "i").Replace("ĩ", "i").Replace("ị", "i")
                .Replace("ó", "o").Replace("ò", "o").Replace("ỏ", "o").Replace("õ", "o").Replace("ọ", "o")
                .Replace("ô", "o").Replace("ố", "o").Replace("ồ", "o").Replace("ổ", "o").Replace("ỗ", "o").Replace("ộ", "o")
                .Replace("ơ", "o").Replace("ớ", "o").Replace("ờ", "o").Replace("ở", "o").Replace("ỡ", "o").Replace("ợ", "o")
                .Replace("ú", "u").Replace("ù", "u").Replace("ủ", "u").Replace("ũ", "u").Replace("ụ", "u")
                .Replace("ư", "u").Replace("ứ", "u").Replace("ừ", "u").Replace("ử", "u").Replace("ữ", "u").Replace("ự", "u")
                .Replace("ý", "y").Replace("ỳ", "y").Replace("ỷ", "y").Replace("ỹ", "y").Replace("ỵ", "y")
                .Replace("đ", "d");

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var chars = slug.Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray();
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            slug = new string(chars);

            while (slug.Contains("--"))
            {
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                slug = slug.Replace("--", "-");
            }

            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return slug.Trim('-');
        }

        /// <summary>
        /// Mục đích: Hàm/action NormalizeText dùng để thực hiện nghiệp vụ NormalizeText bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        // Dòng dưới khai báo biến/hằng dùng chung trong class để các hàm tái sử dụng.
        private static string NormalizeText(string? value)
        {
            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return value?.Trim() ?? string.Empty;
        }
    }
}
