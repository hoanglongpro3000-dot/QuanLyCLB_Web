using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace QuanLyCLB_Web.Pages
{
    public class ManageExpensesModel : PageModel
    {
        public DataTable DsGiaoDich { get; set; }
        public decimal TongThu { get; set; }
        public decimal TongChi { get; set; }
        public decimal SoDuHienTai { get; set; }

        [BindProperty] public string NoiDung { get; set; }
        [BindProperty] public decimal SoTien { get; set; }

        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            // Bảo mật: Chỉ Thủ quỹ hoặc Chủ nhiệm mới được vào quản lý tài chính
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Thủ quỹ" && userRole != "Chủ nhiệm"))
            {
                return RedirectToPage("/Index");
            }

            LoadData();
            return Page();
        }

        private void LoadData()
        {
            // 1. Lấy danh sách toàn bộ các giao dịch
            string query = "SELECT * FROM GiaoDich ORDER BY DateGiaoDich DESC";
            DsGiaoDich = DbHelper.ExecuteQuery(query);

            // 2. Tính tổng số tiền đã Thu
            string sqlThu = "SELECT ISNULL(SUM(Amount), 0) FROM GiaoDich WHERE GiaoDichType = 'Thu'";
            DataTable dtThu = DbHelper.ExecuteQuery(sqlThu);
            TongThu = Convert.ToDecimal(dtThu.Rows[0][0]);

            // 3. Tính tổng số tiền đã Chi
            string sqlChi = "SELECT ISNULL(SUM(Amount), 0) FROM GiaoDich WHERE GiaoDichType = 'Chi'";
            DataTable dtChi = DbHelper.ExecuteQuery(sqlChi);
            TongChi = Convert.ToDecimal(dtChi.Rows[0][0]);

            // 4. Số dư quỹ thực tế còn lại
            SoDuHienTai = TongThu - TongChi;
        }

        // Xử lý khi bấm nút "Thêm khoản chi"
        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(NoiDung) || SoTien <= 0)
            {
                ErrorMessage = "Vui lòng nhập lý do và số tiền hợp lệ!";
                LoadData();
                return Page();
            }

            LoadData(); // Load trước để lấy số dư hiện tại kiểm tra xem có đủ tiền chi không
            if (SoTien > SoDuHienTai)
            {
                ErrorMessage = "Số dư quỹ không đủ để thực hiện khoản chi này!";
                return Page();
            }

            try
            {
                var username = HttpContext.Session.GetString("Username") ?? "Thủ quỹ";

                // Chèn một bản ghi giao dịch có loại (GiaoDichType) là 'Chi'
                string insertQuery = @"INSERT INTO GiaoDich (GiaoDichType, Description, Amount, NguoiThucHien) 
                                       VALUES ('Chi', @Description, @Amount, @NguoiThucHien)";

                SqlParameter[] parameters = {
                    new SqlParameter("@Description", NoiDung),
                    new SqlParameter("@Amount", SoTien),
                    new SqlParameter("@NguoiThucHien", username)
                };

                DbHelper.ExecuteNonQuery(insertQuery, parameters);
                SuccessMessage = "Đã ghi nhận khoản chi thành công!";
                NoiDung = string.Empty;
                SoTien = 0;
            }
            catch (Exception ex)
            {
                ErrorMessage = "Lỗi hệ thống: " + ex.Message;
            }

            LoadData();
            return Page();
        }
    }
}