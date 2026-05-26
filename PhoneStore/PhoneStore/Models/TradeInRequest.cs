/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Models/TradeInRequest.cs
 * Tầng xử lý     : Model - mô tả bảng/entity dữ liệu
 * Người phụ trách: Đức Anh
 * Chức năng      : Lưu yêu cầu thu cũ lên đời do khách gửi từ website.
 * Cách hoạt động : Khách nhập thông tin máy cũ -> Controller tính giá dự kiến -> lưu TradeInRequest xuống database để admin/nhóm có dữ liệu xử lý.
 * ========================================================= */

using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneStore.Models
{
    /// <summary>
    /// Lớp TradeInRequest lưu một phiếu thu cũ lên đời.
    /// </summary>
    public class TradeInRequest
    {
        public int Id { get; set; }

        public string RequestCode { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string OldDeviceName { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public string Storage { get; set; } = string.Empty;

        public string Condition { get; set; } = string.Empty;

        public string ScreenStatus { get; set; } = string.Empty;

        public string BatteryStatus { get; set; } = string.Empty;

        public bool HasOriginalBox { get; set; }

        public bool HasCharger { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OriginalPurchasePrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal EstimatedTradeInPrice { get; set; }

        public int? TargetProductId { get; set; }

        public string TargetProductName { get; set; } = string.Empty;

        public string Note { get; set; } = string.Empty;

        public string Status { get; set; } = "New";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
