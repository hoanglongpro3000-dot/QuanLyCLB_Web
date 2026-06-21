using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Data; // Thư viện giúp C# hiểu chữ DataTable

namespace QuanLyCLB_Web.Pages
{
    public class LoginModel : PageModel
    {
        // Vì tất cả đã chung namespace QuanLyCLB_Web, dòng này sẽ hết sạch gạch đỏ hoàn toàn
        private AccountService _accountService = new AccountService();

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Vui lòng nhập đầy đủ tài khoản và mật khẩu!";
                return Page();
            }

            try
            {
                // Gọi hàm xử lý nghiệp vụ kiểm tra tài khoản
                DataTable dt = _accountService.Login(Username, Password);

                if (dt.Rows.Count > 0)
                {
                    string hoTen = dt.Rows[0]["HoTen"].ToString();
                    string role = dt.Rows[0]["Role"].ToString();

                    // Lưu dữ liệu quyền hạn vào phiên làm việc (Session)
                    HttpContext.Session.SetString("UserRole", role);

                    return RedirectToPage("/Index"); // Đăng nhập đúng, chuyển hướng thẳng vào trang chủ
                }
                else
                {
                    ErrorMessage = "Tài khoản hoặc mật khẩu không chính xác!";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Lỗi kết nối cơ sở dữ liệu: " + ex.Message;
                return Page();
            }
        }
    }
}