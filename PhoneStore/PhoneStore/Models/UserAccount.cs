/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Models/UserAccount.cs
 * Tầng xử lý     : Model - mô tả bảng/entity dữ liệu
 * Người phụ trách: Đức Anh
 * Chức năng      : File này phục vụ chức năng UserAccount trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using System.ComponentModel.DataAnnotations;

namespace PhoneStore.Models
{
    /// <summary>
    /// Lớp UserAccount.
    /// Cách hoạt động:
    /// - Lớp UserAccount thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class UserAccount
    {
        // Thuộc tính Id lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int Id { get; set; }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required]
        // Thuộc tính FullName lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string FullName { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [EmailAddress]
        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [MaxLength(255)]
        // Thuộc tính Email lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Email { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required]
        // Thuộc tính PasswordHash lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string PasswordHash { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required]
        // Thuộc tính PhoneNumber lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string PhoneNumber { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required]
        // Thuộc tính Address lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Address { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required]
        // Thuộc tính Role lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Role { get; set; } = "User";

        // Thuộc tính IsActive lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public bool IsActive { get; set; } = true;

        // Thuộc tính CreatedAt lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Thuộc tính Orders lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    }
}
