/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Models/Category.cs
 * Tầng xử lý     : Model - mô tả bảng/entity dữ liệu
 * Người phụ trách: Đức Anh
 * Chức năng      : File này phục vụ chức năng Category trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

namespace PhoneStore.Models
{
    /// <summary>
    /// Lớp Category.
    /// Cách hoạt động:
    /// - Lớp Category thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class Category
    {
        // Thuộc tính Id lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int Id { get; set; }

        // Thuộc tính Name lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Name { get; set; } = string.Empty;

        // Thuộc tính Slug lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Slug { get; set; } = string.Empty;

        // Thuộc tính Products lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public ICollection<Product>? Products { get; set; }
    }
}
