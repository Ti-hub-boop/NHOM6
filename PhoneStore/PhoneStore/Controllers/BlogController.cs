/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Controllers/BlogController.cs
 * Tầng xử lý     : Controller - xử lý request, nghiệp vụ và điều hướng
 * Người phụ trách: Việt Anh
 * Chức năng      : File này hiển thị danh sách và chi tiết bài viết.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using Microsoft.AspNetCore.Mvc;
using PhoneStore.Data;

namespace PhoneStore.Controllers
{
    /// <summary>
    /// Lớp BlogController.
    /// Cách hoạt động:
    /// - Lớp này truy vấn bài viết đã xuất bản, lọc theo slug hoặc danh sách và truyền dữ liệu sang View blog.
    /// - Người phụ trách: Việt Anh.
    /// </summary>
    public class BlogController : Controller
    {
        // Dòng dưới khai báo biến/hằng dùng chung trong class để các hàm tái sử dụng.
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Mục đích: Hàm/action BlogController dùng để thực hiện nghiệp vụ BlogController bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public BlogController(ApplicationDbContext context)
        {
            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            _context = context;
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action Index dùng để hiển thị danh sách/trang chính bằng cách nhận bộ lọc, truy vấn dữ liệu và trả về View.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult Index(string? keyword)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var query = _context.BlogPosts
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Where(x => x.IsPublished)
                .AsQueryable();

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                query = query.Where(x =>
                    x.Title.Contains(keyword) ||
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
        /// Mục đích: Hàm/action Details dùng để hiển thị chi tiết bằng cách tìm dữ liệu theo id/slug, nếu không có thì trả NotFound.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult Details(string slug)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var post = _context.BlogPosts
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .FirstOrDefault(x => x.IsPublished && x.Slug == slug);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (post == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(post);
        }
    }
}
