using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.Data;

namespace QuanLyCLB_Web.Pages
{
    public class MeetingsModel : PageModel
    {
        public DataTable DsLichHop { get; set; }

        public IActionResult OnGet()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole")))
            {
                return RedirectToPage("/Login");
            }

            // SỬA TẠI ĐÂY: Đổi từ ThoiGian DESC thành Time DESC để khớp với SQL của bạn
            string query = "SELECT * FROM LichHop ORDER BY Time DESC";

            DsLichHop = DbHelper.ExecuteQuery(query);

            return Page();
        }
    }
}