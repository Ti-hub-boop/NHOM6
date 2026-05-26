/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : ViewModels/CartViewModels.cs
 * Tầng xử lý     : ViewModel - dữ liệu trung gian Controller truyền sang View
 * Người phụ trách: Đức Anh
 * Chức năng      : File này phục vụ chức năng CartViewModels trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using System.ComponentModel.DataAnnotations;

namespace PhoneStore.ViewModels
{
    /// <summary>
    /// Lớp CartItemViewModel.
    /// Cách hoạt động:
    /// - Lớp CartItemViewModel thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class CartItemViewModel
    {
        // Thuộc tính ProductId lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int ProductId { get; set; }

        // Thuộc tính ProductCode lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string ProductCode { get; set; } = string.Empty;

        // Thuộc tính ProductName lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string ProductName { get; set; } = string.Empty;

        // Thuộc tính ProductImageUrl lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string ProductImageUrl { get; set; } = string.Empty;

        // Thuộc tính UnitPrice lưu đơn giá đang áp dụng cho giỏ hàng; phụ kiện mua kèm có thể dùng giá ưu đãi.
        public decimal UnitPrice { get; set; }

        // Thuộc tính OriginalUnitPrice lưu giá gốc trước ưu đãi để giao diện biết đây là sản phẩm mua kèm được giảm giá.
        public decimal OriginalUnitPrice { get; set; }

        // Thuộc tính IsBundleAccessory đánh dấu sản phẩm là phụ kiện được thêm từ chức năng mua kèm.
        public bool IsBundleAccessory { get; set; }

        // Thuộc tính Quantity lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int Quantity { get; set; }

        // Thuộc tính Stock lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int Stock { get; set; }

        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public decimal LineTotal => UnitPrice * Quantity;
    }

    /// <summary>
    /// Lớp CartIndexViewModel.
    /// Cách hoạt động:
    /// - Lớp CartIndexViewModel thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class CartIndexViewModel
    {
        // Thuộc tính Items lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public List<CartItemViewModel> Items { get; set; } = new();

        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public int TotalQuantity => Items.Sum(x => x.Quantity);

        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public decimal TotalAmount => Items.Sum(x => x.LineTotal);
    }

    /// <summary>
    /// Lớp CheckoutViewModel.
    /// Cách hoạt động:
    /// - Lớp CheckoutViewModel thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class CheckoutViewModel
    {
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        // Thuộc tính CustomerName lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string CustomerName { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        // Thuộc tính PhoneNumber lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string PhoneNumber { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        // Thuộc tính Address lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Address { get; set; } = string.Empty;

        // Thuộc tính Note lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Note { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        // Thuộc tính PaymentMethod lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string PaymentMethod { get; set; } = "CashOnDelivery";

        // Thuộc tính Items lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public List<CartItemViewModel> Items { get; set; } = new();

        // Thuộc tính TotalAmount lưu tổng tiền được server tính lại từ giỏ hàng, không lấy theo dữ liệu client gửi lên.
        public decimal TotalAmount { get; set; }

        // Nhóm thuộc tính bên dưới chứa cấu hình thanh toán do admin nhập ở trang Admin/PaymentSettings.
        // Controller sẽ nạp dữ liệu này từ bảng PaymentSettings để trang khách hàng hiển thị QR ngân hàng hoặc QR MoMo.
        public string BankName { get; set; } = string.Empty;

        // Thuộc tính BankAccountNumber lưu số tài khoản ngân hàng nhận chuyển khoản.
        public string BankAccountNumber { get; set; } = string.Empty;

        // Thuộc tính BankAccountHolder lưu tên chủ tài khoản ngân hàng nhận chuyển khoản.
        public string BankAccountHolder { get; set; } = string.Empty;

        // Thuộc tính BankQrImageUrl lưu đường dẫn ảnh QR ngân hàng đã upload ở trang admin.
        public string BankQrImageUrl { get; set; } = string.Empty;

        // Thuộc tính MomoPhoneNumber lưu số điện thoại ví MoMo nhận thanh toán.
        public string MomoPhoneNumber { get; set; } = string.Empty;

        // Thuộc tính MomoAccountName lưu tên tài khoản MoMo nhận thanh toán.
        public string MomoAccountName { get; set; } = string.Empty;

        // Thuộc tính MomoQrImageUrl lưu đường dẫn ảnh QR MoMo đã upload ở trang admin.
        public string MomoQrImageUrl { get; set; } = string.Empty;

        // Thuộc tính TransferNotePrefix là tiền tố nội dung chuyển khoản, ví dụ: THANHTOAN.
        public string TransferNotePrefix { get; set; } = "THANHTOAN";
    }
}
