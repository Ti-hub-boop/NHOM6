/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : ViewModels/AccountViewModels.cs
 * Tầng xử lý     : ViewModel - dữ liệu trung gian Controller truyền sang View
 * Người phụ trách: Đức Anh
 * Chức năng      : File này phục vụ chức năng AccountViewModels trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using System.ComponentModel.DataAnnotations;
using PhoneStore.Models;

namespace PhoneStore.ViewModels
{
    /// <summary>
    /// Lớp LoginViewModel.
    /// Cách hoạt động:
    /// - Lớp LoginViewModel thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class LoginViewModel
    {
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập email")]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        // Thuộc tính Email lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Email { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [DataType(DataType.Password)]
        // Thuộc tính Password lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Password { get; set; } = string.Empty;

        // Thuộc tính ReturnUrl lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public string? ReturnUrl { get; set; }
    }

    /// <summary>
    /// Lớp RegisterViewModel.
    /// Cách hoạt động:
    /// - Lớp RegisterViewModel thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class RegisterViewModel
    {
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        // Thuộc tính FullName lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string FullName { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập email")]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        // Thuộc tính Email lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Email { get; set; } = string.Empty;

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

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên")]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [DataType(DataType.Password)]
        // Thuộc tính Password lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Password { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [DataType(DataType.Password)]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp")]
        // Thuộc tính ConfirmPassword lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    /// <summary>
    /// Lớp UserDashboardViewModel.
    /// Cách hoạt động:
    /// - Lớp UserDashboardViewModel thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class UserDashboardViewModel
    {
        // Thuộc tính FullName lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string FullName { get; set; } = string.Empty;

        // Thuộc tính Email lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Email { get; set; } = string.Empty;

        // Thuộc tính PhoneNumber lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string PhoneNumber { get; set; } = string.Empty;

        // Thuộc tính Address lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Address { get; set; } = string.Empty;

        // Thuộc tính Role lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Role { get; set; } = "User";

        // Thuộc tính TotalOrders lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int TotalOrders { get; set; }

        // Thuộc tính TotalSpent lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public decimal TotalSpent { get; set; }

        // Thuộc tính RecentOrders lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public List<Order> RecentOrders { get; set; } = new();
    }
}
