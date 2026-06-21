using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace QuanLyCLB_Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public IActionResult OnGet()
        {
            // Kiểm tra bảo mật: Nếu chưa đăng nhập (Session trống) thì đá văng về trang Login ngay
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole")))
            {
                return RedirectToPage("/Login");
            }

            return Page();
        }

        // ĐẦY ĐỦ NGHIỆP VỤ: Hàm đón nhận và xử lý sự kiện Đăng xuất từ Layout gửi về
        public IActionResult OnPostLogout()
        {
            // Xóa sạch toàn bộ dữ liệu Session của người dùng
            HttpContext.Session.Clear();

            // Điều hướng đưa người dùng quay trở lại trang Đăng nhập
            return RedirectToPage("/Login");
        }
    }
}