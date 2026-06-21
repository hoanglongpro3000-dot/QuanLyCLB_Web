using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace QuanLyCLB_Web.Pages
{
    public class RegisterCLBModel : PageModel
    {
        [BindProperty] public string HoTen { get; set; }
        [BindProperty] public string MSSV { get; set; }
        [BindProperty] public string Class { get; set; }
        [BindProperty] public string LyDo { get; set; }

        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(HoTen) || string.IsNullOrEmpty(MSSV) || string.IsNullOrEmpty(Class))
            {
                ErrorMessage = "Vui lòng điền đầy đủ các thông tin bắt buộc (*)!";
                return Page();
            }

            try
            {
                // Kiểm tra xem MSSV này đã gửi đơn đăng ký hoặc đã là thành viên chưa để tránh trùng lặp
                string checkQuery = "SELECT COUNT(*) FROM DangKyCLB WHERE MSSV = @MSSV AND TrangThai = N'Chờ duyệt'";
                SqlParameter[] pCheck = { new SqlParameter("@MSSV", MSSV) };

                // Sử dụng hàm ExecuteQuery để lấy dữ liệu kiểm tra
                System.Data.DataTable dt = DbHelper.ExecuteQuery(checkQuery, pCheck);
                if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0)
                {
                    ErrorMessage = "Mã số sinh viên này đã gửi đơn đăng ký trước đó và đang chờ duyệt!";
                    return Page();
                }

                // Chèn đơn đăng ký mới vào bảng với trạng thái mặc định là 'Chờ duyệt'
                string insertQuery = @"INSERT INTO DangKyCLB (HoTen, MSSV, Class, LyDo, TrangThai) 
                                       VALUES (@HoTen, @MSSV, @Class, @LyDo, N'Chờ duyệt')";

                SqlParameter[] parameters = {
                    new SqlParameter("@HoTen", HoTen),
                    new SqlParameter("@MSSV", MSSV),
                    new SqlParameter("@Class", Class),
                    new SqlParameter("@LyDo", string.IsNullOrEmpty(LyDo) ? (object)DBNull.Value : LyDo)
                };

                DbHelper.ExecuteNonQuery(insertQuery, parameters);

                SuccessMessage = "Đăng ký thành công! Đơn của bạn đã được gửi tới Ban chủ nhiệm để phê duyệt.";

                // Xóa sạch form sau khi đăng ký thành công
                HoTen = MSSV = Class = LyDo = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = "Lỗi hệ thống: " + ex.Message;
            }

            return Page();
        }
    }
}