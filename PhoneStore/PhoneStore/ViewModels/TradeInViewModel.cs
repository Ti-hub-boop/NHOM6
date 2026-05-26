/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : ViewModels/TradeInViewModel.cs
 * Tầng xử lý     : ViewModel - dữ liệu trung gian Controller truyền sang View
 * Người phụ trách: Đức Anh
 * Chức năng      : Nhận dữ liệu form thu cũ lên đời và truyền kết quả ước tính ra giao diện.
 * Cách hoạt động : View gửi form -> Controller validate ViewModel -> tính giá dự kiến -> lưu Model TradeInRequest.
 * ========================================================= */

using System.ComponentModel.DataAnnotations;

namespace PhoneStore.ViewModels
{
    public class TradeInViewModel
    {
        public int? TargetProductId { get; set; }

        public string TargetProductName { get; set; } = string.Empty;

        public decimal TargetProductPrice { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên máy cũ")]
        public string OldDeviceName { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public string Storage { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn tình trạng máy")]
        public string Condition { get; set; } = "Good";

        public string ScreenStatus { get; set; } = "Normal";

        public string BatteryStatus { get; set; } = "Normal";

        public bool HasOriginalBox { get; set; }

        public bool HasCharger { get; set; }

        [Range(0, 200000000, ErrorMessage = "Giá mua ban đầu không hợp lệ")]
        public decimal OriginalPurchasePrice { get; set; }

        public decimal EstimatedTradeInPrice { get; set; }

        public string Note { get; set; } = string.Empty;
    }
}
