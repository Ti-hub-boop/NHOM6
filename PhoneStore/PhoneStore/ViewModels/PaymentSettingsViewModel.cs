/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : ViewModels/PaymentSettingsViewModel.cs
 * Tầng xử lý     : ViewModel - dữ liệu trung gian Controller truyền sang View
 * Người phụ trách: Đức Anh
 * Chức năng      : File này phục vụ chức năng PaymentSettingsViewModel trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PhoneStore.ViewModels
{
    /// <summary>
    /// Lớp PaymentSettingsViewModel.
    /// Cách hoạt động:
    /// - Lớp PaymentSettingsViewModel thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class PaymentSettingsViewModel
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

        // Thuộc tính CurrentBankQrImageUrl chỉ dùng để HIỂN THỊ ảnh QR hiện tại ở trang admin.
        // Đây không phải dữ liệu admin bắt buộc phải nhập mỗi lần lưu, nên không được để MVC validate Required.
        // [ValidateNever] giúp tránh lỗi "The CurrentBankQrImageUrl field is required" khi chưa có QR hoặc khi không upload ảnh mới.
        [ValidateNever]
        public string? CurrentBankQrImageUrl { get; set; }

        // Thuộc tính BankQrImageFile lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public IFormFile? BankQrImageFile { get; set; }

        // Thuộc tính MomoPhoneNumber lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string MomoPhoneNumber { get; set; } = string.Empty;

        // Thuộc tính MomoAccountName lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string MomoAccountName { get; set; } = string.Empty;

        // Thuộc tính CurrentMomoQrImageUrl chỉ dùng để HIỂN THỊ ảnh QR MoMo hiện tại ở trang admin.
        // Đây không phải dữ liệu admin bắt buộc phải nhập mỗi lần lưu, nên không được để MVC validate Required.
        // [ValidateNever] giúp tránh lỗi "The CurrentMomoQrImageUrl field is required" khi chưa có QR hoặc khi không upload ảnh mới.
        [ValidateNever]
        public string? CurrentMomoQrImageUrl { get; set; }

        // Thuộc tính MomoQrImageFile lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public IFormFile? MomoQrImageFile { get; set; }

        // Thuộc tính TransferNotePrefix lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string TransferNotePrefix { get; set; } = string.Empty;
    }
}
