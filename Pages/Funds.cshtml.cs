using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.Data;

namespace QuanLyCLB_Web.Pages
{
    public class FundsModel : PageModel
    {
        // Khai báo bảng chứa danh sách các đợt thu quỹ
        public DataTable DsDotThu { get; set; }

        public IActionResult OnGet()
        {
            // Kiểm tra bảo mật: Phải đăng nhập mới được xem
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole")))
            {
                return RedirectToPage("/Login");
            }

            // Câu lệnh SQL lấy toàn bộ các đợt thu quỹ, đợt mới tạo xếp lên đầu
            string query = "SELECT * FROM DotThuQuy ORDER BY NgayTao DESC";

            // Gọi hàm ExecuteQuery từ DbHelper của bạn để nạp dữ liệu
            DsDotThu = DbHelper.ExecuteQuery(query);

            return Page();
        }
    }
}