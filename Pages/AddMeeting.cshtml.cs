using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace QuanLyCLB_Web.Pages
{
    public class AddMeetingModel : PageModel
    {
        // Liên kết các ô nhập liệu từ Form giao diện
        [BindProperty] public string TieuDe { get; set; }
        [BindProperty] public string Description { get; set; }
        [BindProperty] public DateTime Time { get; set; } = DateTime.Now.AddDays(1); // Mặc định là ngày mai
        [BindProperty] public string Address { get; set; }

        public string ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            // Bảo mật: Chỉ Chủ nhiệm mới được quyền lên lịch họp
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Chủ nhiệm")
            {
                return RedirectToPage("/Index");
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(TieuDe) || string.IsNullOrEmpty(Address))
            {
                ErrorMessage = "Vui lòng nhập đầy đủ tiêu đề và địa điểm cuộc họp!";
                return Page();
            }

            try
            {
                // Câu lệnh SQL chèn chuẩn xác theo tên cột trong Database của bạn (TieuDe, Description, Time, Address)
                string query = @"INSERT INTO LichHop (TieuDe, Description, Time, Address) 
                                 VALUES (@TieuDe, @Description, @Time, @Address)";

                SqlParameter[] parameters = {
                    new SqlParameter("@TieuDe", TieuDe),
                    new SqlParameter("@Description", string.IsNullOrEmpty(Description) ? (object)DBNull.Value : Description),
                    new SqlParameter("@Time", Time),
                    new SqlParameter("@Address", Address)
                };

                DbHelper.ExecuteNonQuery(query, parameters);

                // Thêm xong quay về trang danh sách cuộc họp
                return RedirectToPage("/Meetings");
            }
            catch (Exception ex)
            {
                ErrorMessage = "Lỗi hệ thống khi lưu lịch họp: " + ex.Message;
                return Page();
            }
        }
    }
}