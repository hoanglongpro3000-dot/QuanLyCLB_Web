using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace QuanLyCLB_Web.Pages
{
    public class AddMemberModel : PageModel
    {
        private AccountService _accountService = new AccountService();

        // Khai báo các ô nhập liệu từ giao diện gửi lên
        [BindProperty] public string Username { get; set; }
        [BindProperty] public string Password { get; set; }
        [BindProperty] public string Role { get; set; }
        [BindProperty] public string HoTen { get; set; }
        [BindProperty] public string MSSV { get; set; }
        [BindProperty] public string Class { get; set; }
        [BindProperty] public string Email { get; set; }
        [BindProperty] public string SDT { get; set; }

        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }

        public void OnGet()
        {
            // Kiểm tra quyền: Chỉ cho phép Chủ nhiệm (Admin) vào trang thêm mới này
            //var userRole = HttpContext.Session.GetString("UserRole");
            //if (string.IsNullOrEmpty(userRole) || userRole != "Chủ nhiệm")
            //{
            //    Response.Redirect("/Index");
            //}
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(HoTen) || string.IsNullOrEmpty(MSSV))
            {
                ErrorMessage = "Vui lòng nhập đầy đủ các thông tin bắt buộc (*)!";
                return Page();
            }

            // Gọi hàm RegisterAccount đã viết sẵn trong AccountService của bạn để lưu xuống SQL
            bool result = _accountService.RegisterAccount(Username, Password, Role, HoTen, MSSV, Class, Email, SDT);

            if (result)
            {
                SuccessMessage = "Thêm thành viên mới thành công!";
                // Chuyển hướng về lại trang danh sách sau 1.5 giây
                return RedirectToPage("/Members");
            }
            else
            {
                ErrorMessage = "Lỗi: Tài khoản hoặc MSSV đã tồn tại trên hệ thống!";
                return Page();
            }
        }
    }
}