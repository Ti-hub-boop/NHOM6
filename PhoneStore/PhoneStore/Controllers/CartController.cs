/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Controllers/CartController.cs
 * Tầng xử lý     : Controller - xử lý request, nghiệp vụ và điều hướng
 * Người phụ trách: Việt Anh
 * Chức năng      : File này xử lý giỏ hàng, cập nhật số lượng, thanh toán và tạo đơn hàng.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using PhoneStore.Extensions;
using PhoneStore.Models;
using PhoneStore.ViewModels;

namespace PhoneStore.Controllers
{
    /// <summary>
    /// Lớp CartController.
    /// Cách hoạt động:
    /// - Lớp này đọc giỏ hàng từ Session, đồng bộ dữ liệu sản phẩm với database, cập nhật số lượng và tạo đơn hàng khi checkout.
    /// - Người phụ trách: Việt Anh.
    /// </summary>
    public class CartController : Controller
    {
        // Dòng dưới khai báo biến/hằng dùng chung trong class để các hàm tái sử dụng.
        private const string CartSessionKey = "PHONESTORE_CART";

        // Dòng dưới lưu mã đơn vừa tạo để khách chưa đăng nhập chỉ xem được đơn của chính phiên hiện tại.
        private const string LastOrderSessionKey = "PHONESTORE_LAST_ORDER_CODE";

        // Dòng dưới khai báo biến/hằng dùng chung trong class để các hàm tái sử dụng.
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Mục đích: Hàm/action CartController dùng để thực hiện nghiệp vụ CartController bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public CartController(ApplicationDbContext context)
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
        public IActionResult Index()
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var cart = GetCart();
            SyncCart(cart);
            SaveCart(cart);

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(new CartIndexViewModel
            {
                Items = cart
            });
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action Add dùng để thực hiện nghiệp vụ Add bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult Add(int productId, int quantity = 1, string? returnUrl = null)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var product = _context.Products.FirstOrDefault(x => x.Id == productId);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (product == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (product.Stock <= 0)
            {
                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["ErrorMessage"] = "Sản phẩm hiện đã hết hàng.";
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("Details", "Home", new { id = productId });
            }

            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            quantity = Math.Max(1, quantity);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var cart = GetCart();
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (item == null)
            {
                cart.Add(new CartItemViewModel
                {
                    ProductId = product.Id,
                    ProductCode = product.ProductCode,
                    ProductName = product.Name,
                    ProductImageUrl = product.ImageUrl,
                    UnitPrice = product.Price,
                    OriginalUnitPrice = product.Price,
                    IsBundleAccessory = false,
                    Quantity = Math.Min(quantity, product.Stock),
                    Stock = product.Stock
                });
            }
            // Dòng dưới xử lý trường hợp còn lại khi điều kiện phía trên không đúng.
            else
            {
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.ProductCode = product.ProductCode;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.ProductName = product.Name;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.ProductImageUrl = product.ImageUrl;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.UnitPrice = product.Price;
                // Dòng dưới gán giá gốc để tránh nhầm sản phẩm thường với phụ kiện mua kèm.
                item.OriginalUnitPrice = product.Price;
                // Dòng dưới tắt đánh dấu mua kèm khi khách thêm sản phẩm theo cách thông thường.
                item.IsBundleAccessory = false;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.Stock = product.Stock;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.Quantity = Math.Min(item.Quantity + quantity, product.Stock);
            }

            SaveCart(cart);

            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Đã thêm vào giỏ hàng.";

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return LocalRedirect(returnUrl);
            }

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("Index");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action BuyNow dùng để thực hiện nghiệp vụ BuyNow bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult BuyNow(int productId, int quantity = 1)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var product = _context.Products.FirstOrDefault(x => x.Id == productId);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (product == null)
            {
                // Dòng dưới trả kết quả không tìm thấy khi dữ liệu không tồn tại.
                return NotFound();
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (product.Stock <= 0)
            {
                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["ErrorMessage"] = "Sản phẩm hiện đã hết hàng.";
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("Details", "Home", new { id = productId });
            }

            // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
            quantity = Math.Max(1, quantity);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var cart = GetCart();
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (item == null)
            {
                cart.Add(new CartItemViewModel
                {
                    ProductId = product.Id,
                    ProductCode = product.ProductCode,
                    ProductName = product.Name,
                    ProductImageUrl = product.ImageUrl,
                    UnitPrice = product.Price,
                    OriginalUnitPrice = product.Price,
                    IsBundleAccessory = false,
                    Quantity = Math.Min(quantity, product.Stock),
                    Stock = product.Stock
                });
            }
            // Dòng dưới xử lý trường hợp còn lại khi điều kiện phía trên không đúng.
            else
            {
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.ProductCode = product.ProductCode;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.ProductName = product.Name;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.ProductImageUrl = product.ImageUrl;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.UnitPrice = product.Price;
                // Dòng dưới gán giá gốc để tránh nhầm sản phẩm thường với phụ kiện mua kèm.
                item.OriginalUnitPrice = product.Price;
                // Dòng dưới tắt đánh dấu mua kèm khi khách thêm sản phẩm theo cách thông thường.
                item.IsBundleAccessory = false;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.Stock = product.Stock;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.Quantity = Math.Min(item.Quantity + quantity, product.Stock);
            }

            SaveCart(cart);

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("Checkout");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: AddBundle dùng để thêm sản phẩm chính kèm các phụ kiện khách chọn ở trang chi tiết.
        /// Cách hoạt động: Nhận productId và danh sách accessoryIds từ form; kiểm tra tồn kho từng sản phẩm; thêm vào Session giỏ hàng rồi chuyển sang trang giỏ hàng.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult AddBundle(int productId, int[]? accessoryIds)
        {
            var cart = GetCart();
            var ids = new List<int> { productId };

            if (accessoryIds != null)
            {
                ids.AddRange(accessoryIds.Where(x => x > 0 && x != productId));
            }

            ids = ids.Distinct().ToList();

            var products = _context.Products
                .Include(x => x.Category)
                .Where(x => ids.Contains(x.Id))
                .ToList();

            var mainProduct = products.FirstOrDefault(x => x.Id == productId);
            if (mainProduct == null)
            {
                return NotFound();
            }

            foreach (var product in products)
            {
                if (product.Stock <= 0)
                {
                    continue;
                }

                var item = cart.FirstOrDefault(x => x.ProductId == product.Id);
                if (item == null)
                {
                    cart.Add(new CartItemViewModel
                    {
                        ProductId = product.Id,
                        ProductCode = product.ProductCode,
                        ProductName = product.Name,
                        ProductImageUrl = product.ImageUrl,
                        UnitPrice = product.Id == productId ? product.Price : GetBundleAccessoryPrice(product.Price),
                        OriginalUnitPrice = product.Price,
                        IsBundleAccessory = product.Id != productId,
                        Quantity = 1,
                        Stock = product.Stock
                    });
                }
                else
                {
                    item.ProductCode = product.ProductCode;
                    item.ProductName = product.Name;
                    item.ProductImageUrl = product.ImageUrl;
                    item.UnitPrice = product.Id == productId ? product.Price : GetBundleAccessoryPrice(product.Price);
                    item.OriginalUnitPrice = product.Price;
                    item.IsBundleAccessory = product.Id != productId;
                    item.Stock = product.Stock;
                    item.Quantity = Math.Min(item.Quantity + 1, product.Stock);
                }
            }

            SaveCart(cart);
            TempData["SuccessMessage"] = "Đã thêm sản phẩm và phụ kiện mua kèm vào giỏ hàng.";
            return RedirectToAction("Index");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action UpdateQuantity dùng để cập nhật số lượng sản phẩm trong giỏ hàng.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var cart = GetCart();
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (item == null)
            {
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("Index");
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var product = _context.Products.FirstOrDefault(x => x.Id == productId);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (product == null)
            {
                cart.Remove(item);
                SaveCart(cart);
                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["ErrorMessage"] = "Sản phẩm không còn tồn tại.";
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("Index");
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (quantity <= 0)
            {
                cart.Remove(item);
            }
            // Dòng dưới xử lý trường hợp còn lại khi điều kiện phía trên không đúng.
            else
            {
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.Quantity = Math.Min(quantity, product.Stock);
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.Stock = product.Stock;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.UnitPrice = product.Price;
            }

            SaveCart(cart);
            // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
            TempData["SuccessMessage"] = "Đã cập nhật giỏ hàng.";

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("Index");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action Remove dùng để xóa một sản phẩm khỏi giỏ hàng.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult Remove(int productId)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var cart = GetCart();
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["SuccessMessage"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            }

            // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
            return RedirectToAction("Index");
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action Checkout dùng để xử lý thanh toán, tạo Order và OrderItem từ giỏ hàng.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult Checkout()
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var cart = GetCart();
            SyncCart(cart);
            SaveCart(cart);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!cart.Any())
            {
                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["ErrorMessage"] = "Giỏ hàng đang trống.";
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("Index");
            }

            // Dòng dưới tạo ViewModel thanh toán từ dữ liệu giỏ hàng đang lưu trong Session.
            var model = new CheckoutViewModel
            {
                Items = cart,
                TotalAmount = cart.Sum(x => x.LineTotal),
                PaymentMethod = "CashOnDelivery"
            };

            // Dòng dưới nạp cấu hình thanh toán do admin lưu để trang khách hàng hiển thị QR ngân hàng/MoMo.
            HydrateCheckoutPaymentSettings(model);

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var userId = GetCurrentUserId();
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (userId != null)
            {
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var user = _context.UserAccounts.FirstOrDefault(x => x.Id == userId.Value);
                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (user != null)
                {
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    model.CustomerName = user.FullName;
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    model.PhoneNumber = user.PhoneNumber;
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    model.Address = user.Address;
                }
            }

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(model);
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpPost]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Mục đích: Hàm/action Checkout dùng để xử lý thanh toán, tạo Order và OrderItem từ giỏ hàng.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult Checkout(CheckoutViewModel model)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var cart = GetCart();
            SyncCart(cart);
            SaveCart(cart);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!cart.Any())
            {
                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["ErrorMessage"] = "Giỏ hàng đang trống.";
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("Index");
            }

            // Dòng dưới chuẩn hóa dữ liệu người dùng nhập để tránh lưu khoảng trắng thừa.
            model.CustomerName = Normalize(model.CustomerName);
            // Dòng dưới chuẩn hóa số điện thoại trước khi lưu đơn hàng.
            model.PhoneNumber = Normalize(model.PhoneNumber);
            // Dòng dưới chuẩn hóa địa chỉ giao hàng trước khi lưu đơn hàng.
            model.Address = Normalize(model.Address);
            // Dòng dưới chuẩn hóa ghi chú trước khi lưu đơn hàng.
            model.Note = Normalize(model.Note);
            // Dòng dưới chuẩn hóa phương thức thanh toán để kiểm tra whitelist.
            model.PaymentMethod = Normalize(model.PaymentMethod);
            // Dòng dưới gán lại danh sách sản phẩm từ Session để không tin dữ liệu client gửi lên.
            model.Items = cart;
            // Dòng dưới tính lại tổng tiền ở server để tránh người dùng sửa giá trong form.
            model.TotalAmount = cart.Sum(x => x.LineTotal);

            // Dòng dưới kiểm tra phương thức thanh toán có thuộc danh sách hệ thống cho phép hay không.
            if (model.PaymentMethod != "CashOnDelivery" &&
                model.PaymentMethod != "BankTransfer" &&
                model.PaymentMethod != "MoMo")
            {
                // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                ModelState.AddModelError(nameof(model.PaymentMethod), "Phương thức thanh toán không hợp lệ.");
            }

            // Dòng dưới kiểm tra dữ liệu form trước khi mở transaction ghi database.
            if (!ModelState.IsValid)
            {
                // Dòng dưới nạp lại thông tin QR khi View phải render lại vì dữ liệu nhập chưa hợp lệ.
                HydrateCheckoutPaymentSettings(model);
                // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                return View(model);
            }

            // Dòng dưới mở transaction Serializable để hạn chế lỗi 2 người cùng đặt vượt quá tồn kho.
            using var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                // Dòng dưới lặp qua giỏ hàng và kiểm tra tồn kho ngay bên trong transaction.
                foreach (var item in cart)
                {
                    // Dòng dưới lấy sản phẩm mới nhất từ database thay vì tin số lượng trong Session.
                    var product = _context.Products.FirstOrDefault(x => x.Id == item.ProductId);

                    // Dòng dưới kiểm tra sản phẩm có còn tồn tại trong database không.
                    if (product == null)
                    {
                        // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                        ModelState.AddModelError(string.Empty, $"Sản phẩm {item.ProductName} không còn tồn tại.");
                        continue;
                    }

                    // Dòng dưới kiểm tra tồn kho thực tế để không bán quá số lượng đang có.
                    if (product.Stock < item.Quantity)
                    {
                        // Dòng dưới thêm lỗi validate để View hiển thị thông báo.
                        ModelState.AddModelError(string.Empty, $"Sản phẩm {product.Name} chỉ còn {product.Stock} trong kho.");
                    }
                }

                // Dòng dưới dừng tạo đơn nếu phát hiện lỗi tồn kho hoặc sản phẩm không tồn tại.
                if (!ModelState.IsValid)
                {
                    // Dòng dưới nạp lại thông tin QR khi View phải render lại vì lỗi tồn kho hoặc sản phẩm không tồn tại.
                    HydrateCheckoutPaymentSettings(model);
                    // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
                    return View(model);
                }

                // Dòng dưới tạo mã đơn có thêm Guid ngắn để tránh trùng nếu nhiều đơn được tạo trong cùng một giây.
                var orderCode = $"ORD{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

                // Dòng dưới tạo entity Order để lưu thông tin chung của đơn hàng.
                var order = new Order
                {
                    OrderCode = orderCode,
                    CustomerName = model.CustomerName,
                    PhoneNumber = model.PhoneNumber,
                    Address = model.Address,
                    Note = model.Note,
                    PaymentMethod = model.PaymentMethod,
                    PaymentStatus = "Unpaid",
                    Status = "Pending",
                    TotalAmount = model.TotalAmount,
                    CreatedAt = DateTime.Now,
                    UserAccountId = GetCurrentUserId()
                };

                // Dòng dưới lặp qua từng dòng trong giỏ hàng để tạo OrderItem và trừ kho.
                foreach (var item in cart)
                {
                    // Dòng dưới lấy lại sản phẩm trong transaction để đảm bảo dữ liệu nhất quán.
                    var product = _context.Products.First(x => x.Id == item.ProductId);

                    // Dòng dưới trừ số lượng tồn kho sau khi đã kiểm tra đủ hàng.
                    product.Stock -= item.Quantity;

                    // Dòng dưới thêm chi tiết đơn hàng, lưu lại tên/giá tại thời điểm mua.
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = product.Id,
                        ProductCode = product.ProductCode,
                        ProductName = product.Name,
                        ProductImageUrl = product.ImageUrl,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    });
                }

                // Dòng dưới đánh dấu thêm đơn hàng mới vào DbContext.
                _context.Orders.Add(order);
                // Dòng dưới lưu đơn hàng, chi tiết đơn hàng và số lượng tồn kho xuống SQL Server.
                _context.SaveChanges();
                // Dòng dưới xác nhận transaction thành công.
                transaction.Commit();

                // Dòng dưới xóa giỏ hàng sau khi đơn đã tạo thành công.
                HttpContext.Session.Remove(CartSessionKey);
                // Dòng dưới lưu mã đơn mới nhất trong Session để khách vãng lai chỉ xem được đơn vừa đặt.
                HttpContext.Session.SetString(LastOrderSessionKey, order.OrderCode);

                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["SuccessMessage"] = $"Đặt hàng thành công. Mã đơn: {order.OrderCode}.";

                // Dòng dưới chuyển hướng sang trang thông báo đặt hàng thành công.
                return RedirectToAction("OrderSuccess", new { orderCode = order.OrderCode });
            }
            catch
            {
                // Dòng dưới cố gắng hủy transaction nếu có lỗi trong quá trình tạo đơn.
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                    // Dòng dưới bỏ qua lỗi rollback phụ để vẫn trả thông báo thân thiện cho người dùng.
                }

                // Dòng dưới lưu thông báo lỗi thân thiện cho người dùng.
                TempData["ErrorMessage"] = "Có lỗi khi đặt hàng. Vui lòng thử lại.";
                // Dòng dưới quay lại trang thanh toán để người dùng thao tác lại.
                return RedirectToAction("Checkout");
            }
        }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [HttpGet]
        /// <summary>
        /// Mục đích: Hàm/action OrderSuccess dùng để hiển thị thông báo đặt hàng thành công.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        public IActionResult OrderSuccess(string orderCode)
        {
            // Dòng dưới kiểm tra mã đơn có được truyền lên hay không.
            if (string.IsNullOrWhiteSpace(orderCode))
            {
                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["ErrorMessage"] = "Không tìm thấy mã đơn hàng.";
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("Index", "Home");
            }

            // Dòng dưới lấy id người dùng đang đăng nhập nếu có.
            var userId = GetCurrentUserId();

            // Dòng dưới tạo query đơn hàng và nạp chi tiết đơn hàng đi kèm.
            var query = _context.Orders
                .Include(x => x.OrderItems)
                .AsQueryable();

            // Dòng dưới xử lý trường hợp người dùng đã đăng nhập.
            if (userId.HasValue)
            {
                // Dòng dưới chỉ cho user xem đơn hàng thuộc tài khoản của chính họ.
                query = query.Where(x => x.UserAccountId == userId.Value);
            }
            else
            {
                // Dòng dưới lấy mã đơn vừa đặt trong Session của khách chưa đăng nhập.
                var lastOrderCode = HttpContext.Session.GetString(LastOrderSessionKey);

                // Dòng dưới chặn khách vãng lai xem đơn hàng không thuộc phiên đặt hàng hiện tại.
                if (!string.Equals(lastOrderCode, orderCode, StringComparison.Ordinal))
                {
                    // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                    TempData["ErrorMessage"] = "Bạn không có quyền xem đơn hàng này.";
                    // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                    return RedirectToAction("Index", "Home");
                }
            }

            // Dòng dưới tìm đơn hàng theo mã đơn sau khi đã áp dụng điều kiện quyền xem.
            var order = query.FirstOrDefault(x => x.OrderCode == orderCode);

            // Dòng dưới kiểm tra đơn hàng có tồn tại hoặc có thuộc quyền xem của người dùng không.
            if (order == null)
            {
                // Dòng dưới lưu thông báo tạm để hiển thị sau khi chuyển trang.
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng hoặc bạn không có quyền xem đơn hàng này.";
                // Dòng dưới chuyển hướng sang action/trang khác sau khi xử lý xong.
                return RedirectToAction("Index", "Home");
            }

            // Dòng dưới truyền cấu hình thanh toán sang trang thành công để khách chuyển khoản/scan MoMo sau khi có mã đơn.
            ViewBag.PaymentSetting = GetActivePaymentSettings();

            // Dòng dưới trả dữ liệu sang View để Razor render giao diện.
            return View(order);
        }

        /// <summary>
        /// Mục đích: Hàm/action GetCart dùng để thực hiện nghiệp vụ GetCart bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private List<CartItemViewModel> GetCart()
        {
            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return HttpContext.Session.GetObject<List<CartItemViewModel>>(CartSessionKey) ?? new List<CartItemViewModel>();
        }

        /// <summary>
        /// Mục đích: Hàm/action SaveCart dùng để thực hiện nghiệp vụ SaveCart bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void SaveCart(List<CartItemViewModel> cart)
        {
            // Dòng dưới đọc/ghi dữ liệu Session, thường dùng cho giỏ hàng.
            HttpContext.Session.SetObject(CartSessionKey, cart);
        }

        /// <summary>
        /// Mục đích: Hàm/action SyncCart dùng để thực hiện nghiệp vụ SyncCart bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void SyncCart(List<CartItemViewModel> cart)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var ids = cart.Select(x => x.ProductId).ToList();
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!ids.Any())
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return;
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var products = _context.Products
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Where(x => ids.Contains(x.Id))
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                .ToDictionary(x => x.Id, x => x);

            // Dòng dưới lặp qua danh sách để xử lý từng phần tử.
            foreach (var item in cart.ToList())
            {
                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (!products.TryGetValue(item.ProductId, out var product))
                {
                    cart.Remove(item);
                    continue;
                }

                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.ProductCode = product.ProductCode;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.ProductName = product.Name;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.ProductImageUrl = product.ImageUrl;
                // Dòng dưới lưu giá gốc mới nhất của sản phẩm.
                item.OriginalUnitPrice = product.Price;
                // Dòng dưới nếu là phụ kiện mua kèm thì giữ giá ưu đãi 15%, ngược lại dùng giá niêm yết.
                item.UnitPrice = item.IsBundleAccessory ? GetBundleAccessoryPrice(product.Price) : product.Price;
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.Stock = product.Stock;

                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (product.Stock <= 0)
                {
                    cart.Remove(item);
                    continue;
                }

                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (item.Quantity > product.Stock)
                {
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    item.Quantity = product.Stock;
                }
            }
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
            if (int.TryParse(claim, out var id))
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return id;
            }

            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return null;
        }

        /// <summary>
        /// Mục đích: Tính giá ưu đãi cho phụ kiện mua kèm theo chính sách giảm 15%.
        /// Cách hoạt động: Lấy giá gốc, nhân 85% và làm tròn theo nghìn đồng để hiển thị đẹp.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private static decimal GetBundleAccessoryPrice(decimal originalPrice)
        {
            return Math.Round((originalPrice * 0.85m) / 1000m, 0) * 1000m;
        }

        private PaymentSetting? GetActivePaymentSettings()
        {
            // Dòng dưới lấy cấu hình thanh toán về bộ nhớ trước khi sắp xếp.
            // Làm vậy để tránh lỗi EF không dịch được string.IsNullOrWhiteSpace sang SQL.
            var settings = _context.PaymentSettings
                .AsNoTracking()
                .ToList();

            // Không dùng FirstOrDefault trực tiếp vì database có thể còn bản ghi rỗng/cũ khiến khách không thấy QR.
            return settings
                .OrderByDescending(HasAnyPaymentData)
                .ThenByDescending(x => x.UpdatedAt)
                .ThenByDescending(x => x.Id)
                .FirstOrDefault();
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
        /// Mục đích: Hàm/action HydrateCheckoutPaymentSettings dùng để nạp cấu hình thanh toán từ database sang ViewModel thanh toán.
        /// Cách hoạt động: Đọc bản ghi đầu tiên trong bảng PaymentSettings, sau đó gán thông tin ngân hàng, MoMo và ảnh QR vào CheckoutViewModel để View hiển thị cho khách hàng.
        /// Dữ liệu vào: CheckoutViewModel đang chuẩn bị trả sang View.
        /// Kết quả: ViewModel có thêm thông tin QR ngân hàng/MoMo nếu admin đã cấu hình.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private void HydrateCheckoutPaymentSettings(CheckoutViewModel model)
        {
            // Dòng dưới đọc cấu hình thanh toán hiện tại nhưng không tracking vì chỉ dùng để hiển thị.
            var settings = GetActivePaymentSettings();

            // Dòng dưới bỏ qua nếu admin chưa tạo cấu hình thanh toán.
            if (settings == null)
            {
                return;
            }

            // Các dòng dưới chuyển dữ liệu ngân hàng từ entity sang ViewModel để View hiển thị cho khách chọn chuyển khoản.
            model.BankName = settings.BankName;
            model.BankAccountNumber = settings.BankAccountNumber;
            model.BankAccountHolder = settings.BankAccountHolder;
            model.BankQrImageUrl = settings.BankQrImageUrl;

            // Các dòng dưới chuyển dữ liệu MoMo từ entity sang ViewModel để View hiển thị cho khách chọn ví MoMo.
            model.MomoPhoneNumber = settings.MomoPhoneNumber;
            model.MomoAccountName = settings.MomoAccountName;
            model.MomoQrImageUrl = settings.MomoQrImageUrl;

            // Dòng dưới dùng tiền tố nội dung chuyển khoản; nếu admin để trống thì dùng giá trị mặc định an toàn.
            model.TransferNotePrefix = string.IsNullOrWhiteSpace(settings.TransferNotePrefix)
                ? "THANHTOAN"
                : settings.TransferNotePrefix.Trim();
        }

        /// <summary>
        /// Mục đích: Hàm/action Normalize dùng để thực hiện nghiệp vụ Normalize bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Việt Anh.
        /// </summary>
        private string Normalize(string? value)
        {
            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return value?.Trim() ?? string.Empty;
        }
    }
}
