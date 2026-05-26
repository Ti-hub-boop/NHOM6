/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : ViewModels/ProductEditViewModel.cs
 * Tầng xử lý     : ViewModel - dữ liệu trung gian Controller truyền sang View
 * Người phụ trách: Đức Anh
 * Chức năng      : File này phục vụ chức năng ProductEditViewModel trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace PhoneStore.ViewModels
{
    /// <summary>
    /// Lớp ProductEditViewModel.
    /// Cách hoạt động:
    /// - Lớp ProductEditViewModel thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class ProductEditViewModel
    {
        // Thuộc tính Id lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int Id { get; set; }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập mã sản phẩm")]
        // Thuộc tính ProductCode lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string ProductCode { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        // Thuộc tính Name lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Name { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập hãng")]
        // Thuộc tính Brand lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Brand { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "Giá không hợp lệ")]
        // Thuộc tính Price lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public decimal Price { get; set; }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Range(0, int.MaxValue, ErrorMessage = "Tồn kho không hợp lệ")]
        // Thuộc tính Stock lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int Stock { get; set; }

        [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "Giá gốc không hợp lệ")]
        public decimal? OriginalPrice { get; set; }

        public string Ram { get; set; } = string.Empty;
        public string Storage { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Screen { get; set; } = string.Empty;
        public string Camera { get; set; } = string.Empty;
        public string Battery { get; set; } = string.Empty;
        public string Chip { get; set; } = string.Empty;
        public string OperatingSystem { get; set; } = string.Empty;
        public bool IsFeatured { get; set; }
        public bool IsFlashSale { get; set; }

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Required(ErrorMessage = "Vui lòng nhập mô tả")]
        // Thuộc tính Description lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string Description { get; set; } = string.Empty;

        // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục")]
        // Thuộc tính CategoryId lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public int CategoryId { get; set; }

        // Thuộc tính CurrentImageUrl lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public string CurrentImageUrl { get; set; } = string.Empty;

        // Thuộc tính CurrentDetailImageUrls lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public List<string> CurrentDetailImageUrls { get; set; } = new();

        // Thuộc tính ImageFile lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public IFormFile? ImageFile { get; set; }

        // Thuộc tính DetailImageFiles lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public List<IFormFile>? DetailImageFiles { get; set; }

        // Thuộc tính Categories lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
        public List<SelectListItem> Categories { get; set; } = new();
    }
}
