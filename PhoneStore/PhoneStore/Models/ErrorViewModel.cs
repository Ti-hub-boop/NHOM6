/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Models/ErrorViewModel.cs
 * Tầng xử lý     : Model - mô tả bảng/entity dữ liệu
 * Người phụ trách: Đức Anh
 * Chức năng      : File này phục vụ chức năng ErrorViewModel trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

namespace PhoneStore.Models
{
    /// <summary>
    /// Lớp ErrorViewModel.
    /// Cách hoạt động:
    /// - Lớp ErrorViewModel thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class ErrorViewModel
    {
        // Thuộc tính RequestId lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public string? RequestId { get; set; }

        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
