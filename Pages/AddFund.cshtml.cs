using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace QuanLyCLB_Web.Pages
{
    public class AddFundModel : PageModel
    {
        // Khai báo các thuộc tính liên kết trực tiếp với Form nhập liệu
        [BindProperty] public string TenDot { get; set; }
        [BindProperty] public decimal MucPhi { get; set; }
        [BindProperty] public DateTime HanNop { get; set; } = DateTime.Now.AddDays(7); // Mặc định hạn nộp là 7 ngày sau

        public string ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            // Bảo mật: Chỉ tài khoản có quyền 'Chủ nhiệm' hoặc 'Thủ quỹ' mới được phép tạo đợt thu quỹ
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Chủ nhiệm" && userRole != "Thủ quỹ"))
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            // 1. Kiểm tra dữ liệu đầu vào xem có bị trống không
            if (string.IsNullOrEmpty(TenDot) || MucPhi <= 0)
            {
                ErrorMessage = "Vui lòng nhập tên đợt quỹ và mức phí hợp lý (lớn hơn 0)!";
                return Page();
            }

            try
            {
                // 2. Viết câu lệnh SQL chèn đợt thu mới vào bảng DotThuQuy
                // Sử dụng tiền tố N'...' để lưu Tiếng Việt có dấu không bị lỗi font
                string query = @"INSERT INTO DotThuQuy (TenDot, MucPhi, HanNop, NgayTao) 
                                 VALUES (@TenDot, @MucPhi, @HanNop, GETDATE())";

                SqlParameter[] parameters = {
                    new SqlParameter("@TenDot", TenDot),
                    new SqlParameter("@MucPhi", MucPhi),
                    new SqlParameter("@HanNop", HanNop)
                };

                // 3. Thực thi câu lệnh xuống SQL Server thông qua DbHelper
                DbHelper.ExecuteNonQuery(query, parameters);

                // Thêm thành công thì tự động chuyển hướng quay lại trang danh sách quỹ
                return RedirectToPage("/Funds");
            }
            catch (Exception ex)
            {
                ErrorMessage = "Đã xảy ra lỗi hệ thống: " + ex.Message;
                return Page();
            }
        }
    }
}