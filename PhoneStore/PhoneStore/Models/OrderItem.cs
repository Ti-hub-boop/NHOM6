/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Models/OrderItem.cs
 * Tầng xử lý     : Model - mô tả bảng/entity dữ liệu
 * Người phụ trách: Đức Anh
 * Chức năng      : File này phục vụ chức năng OrderItem trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneStore.Models
{
    /// <summary>
    /// Lớp OrderItem.
    /// Cách hoạt động:
    /// - Lớp OrderItem thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class OrderItem
    {
        // Thuộc tính Id lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int Id { get; set; }

        // Thuộc tính OrderId lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int OrderId { get; set; }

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

        // Thuộc tính Quantity lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int Quantity { get; set; }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Column(TypeName = "decimal(18,2)")]
        // Thuộc tính UnitPrice lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public decimal UnitPrice { get; set; }

        // Thuộc tính Order lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public Order? Order { get; set; }
    }
}
