/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Models/PaymentSetting.cs
 * Tầng xử lý     : Model - mô tả bảng/entity dữ liệu
 * Người phụ trách: Đức Anh
 * Chức năng      : File này phục vụ chức năng PaymentSetting trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

namespace PhoneStore.Models
{
    /// <summary>
    /// Lớp PaymentSetting.
    /// Cách hoạt động:
    /// - Lớp PaymentSetting thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class PaymentSetting
    {
        // Thuộc tính Id lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int Id { get; set; }
        // Thuộc tính BankName lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string BankName { get; set; } = string.Empty;
        // Thuộc tính BankAccountNumber lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string BankAccountNumber { get; set; } = string.Empty;
        // Thuộc tính BankAccountHolder lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string BankAccountHolder { get; set; } = string.Empty;
        // Thuộc tính BankQrImageUrl lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string BankQrImageUrl { get; set; } = string.Empty;
        // Thuộc tính MomoPhoneNumber lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string MomoPhoneNumber { get; set; } = string.Empty;
        // Thuộc tính MomoAccountName lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string MomoAccountName { get; set; } = string.Empty;
        // Thuộc tính MomoQrImageUrl lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string MomoQrImageUrl { get; set; } = string.Empty;
        // Thuộc tính TransferNotePrefix lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string TransferNotePrefix { get; set; } = string.Empty;
        // Thuộc tính UpdatedAt lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
