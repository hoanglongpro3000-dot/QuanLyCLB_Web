using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace QuanLyCLB_Web.Pages
{
    public class MembersModel : PageModel
    {
        // Khai báo một bảng DataTable để chứa danh sách thành viên lấy từ SQL
        public DataTable DsthachVien { get; set; }

        public IActionResult OnGet()
        {
            // Kiểm tra bảo mật: Nếu chưa đăng nhập thì không cho xem, đá về trang Login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole")))
            {
                return RedirectToPage("/Login");
            }

            // Câu lệnh SQL lấy toàn bộ thông tin thành viên và tên tài khoản của họ
            string query = @"SELECT tv.IDThanhVien, tv.HoTen, tv.MSSV, tv.Class, tv.Email, tv.SDT, tk.Username, tk.Role 
                             FROM ThanhVien tv
                             INNER JOIN TaiKhoan tk ON tv.IDTaiKhoan = tk.IDTaiKhoan";

            // Gọi hàm ExecuteQuery từ DbHelper thần thánh của bạn để lấy dữ liệu dạng bảng
            DsthachVien = DbHelper.ExecuteQuery(query);

            return Page();
        }
    }
}