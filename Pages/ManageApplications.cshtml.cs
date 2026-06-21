using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace QuanLyCLB_Web.Pages
{
    public class ManageApplicationsModel : PageModel
    {
        public DataTable DsChoDuyet { get; set; }
        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            // Bảo mật: Chỉ chủ nhiệm mới được vào trang quản lý duyệt đơn này
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Chủ nhiệm")
            {
                return RedirectToPage("/Index");
            }

            LoadData();
            return Page();
        }

        private void LoadData()
        {
            string query = "SELECT * FROM DangKyCLB WHERE TrangThai = N'Chờ duyệt' ORDER BY NgayDangKy DESC";
            DsChoDuyet = DbHelper.ExecuteQuery(query);
        }

        // Xử lý khi chủ nhiệm bấm DUYỆT đơn
        public IActionResult OnPostApprove(int idDangKy, string hoTen, string mssv, string classRoom)
        {
            try
            {
                // 1. Kiểm tra xem MSSV này đã tồn tại trong CLB chưa
                string checkQuery = "SELECT COUNT(*) FROM ThanhVien WHERE MSSV = @MSSV";
                SqlParameter[] pCheck = { new SqlParameter("@MSSV", mssv) };
                DataTable dtCheck = DbHelper.ExecuteQuery(checkQuery, pCheck);
                if (dtCheck.Rows.Count > 0 && Convert.ToInt32(dtCheck.Rows[0][0]) > 0)
                {
                    ErrorMessage = $"Sinh viên có MSSV {mssv} đã là thành viên chính thức của CLB từ trước!";
                    LoadData();
                    return Page();
                }

                // 2. Chèn vào bảng ThanhVien
                string insertTvQuery = "INSERT INTO ThanhVien (HoTen, MSSV, Class, Role) VALUES (@HoTen, @MSSV, @Class, N'Thành viên')";
                SqlParameter[] pTv = {
                    new SqlParameter("@HoTen", hoTen),
                    new SqlParameter("@MSSV", mssv),
                    new SqlParameter("@Class", classRoom)
                };
                DbHelper.ExecuteNonQuery(insertTvQuery, pTv);

                // 3. Tạo tài khoản đăng nhập mặc định (Tài khoản = MSSV, Mật khẩu = MSSV, Quyền = Thành viên)
                string insertTkQuery = "INSERT INTO TaiKhoan (Username, Password, Role) VALUES (@Username, @Password, N'Thành viên')";
                SqlParameter[] pTk = {
                    new SqlParameter("@Username", mssv),
                    new SqlParameter("@Password", mssv) // Có thể mã hóa hoặc để thô tùy hệ thống cũ của bạn
                };
                DbHelper.ExecuteNonQuery(insertTkQuery, pTk);

                // 4. Cập nhật trạng thái đơn thành 'Đã duyệt'
                string updateQuery = "UPDATE DangKyCLB SET TrangThai = N'Đã duyệt' WHERE IDDangKy = @IDDangKy";
                SqlParameter[] pUpdate = { new SqlParameter("@IDDangKy", idDangKy) };
                DbHelper.ExecuteNonQuery(updateQuery, pUpdate);

                SuccessMessage = $"Đã duyệt thành công sinh viên {hoTen} vào CLB!";
            }
            catch (Exception ex)
            {
                ErrorMessage = "Lỗi khi xử lý duyệt: " + ex.Message;
            }

            LoadData();
            return Page();
        }

        // Xử lý khi chủ nhiệm bấm TỪ CHỐI đơn
        public IActionResult OnPostReject(int idDangKy)
        {
            string query = "UPDATE DangKyCLB SET TrangThai = N'Từ chối' WHERE IDDangKy = @IDDangKy";
            SqlParameter[] parameters = { new SqlParameter("@IDDangKy", idDangKy) };
            DbHelper.ExecuteNonQuery(query, parameters);

            SuccessMessage = "Đã từ chối đơn đăng ký thành công.";
            LoadData();
            return Page();
        }
    }
}