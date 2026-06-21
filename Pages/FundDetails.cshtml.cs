using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace QuanLyCLB_Web.Pages
{
    public class FundDetailsModel : PageModel
    {
        public DataTable DsThanhVienDongQuy { get; set; }
        public string TenDotQuay { get; set; }
        public decimal MucPhi { get; set; }
        public int MaDotHienTai { get; set; }

        public IActionResult OnGet(int? maDot)
        {
            if (maDot == null) return RedirectToPage("/Funds");
            MaDotHienTai = maDot.Value;

            // 1. Lấy thông tin tiêu đề của đợt quỹ hiện tại
            string fundQuery = "SELECT TenDot, MucPhi FROM DotThuQuy WHERE MaDot = @MaDot";
            SqlParameter[] p1 = { new SqlParameter("@MaDot", maDot) };
            DataTable dtFund = DbHelper.ExecuteQuery(fundQuery, p1);
            if (dtFund.Rows.Count > 0)
            {
                TenDotQuay = dtFund.Rows[0]["TenDot"].ToString();
                MucPhi = Convert.ToDecimal(dtFund.Rows[0]["MucPhi"]);
            }

            // 2. Câu lệnh SQL kinh điển: Lấy danh sách thành viên và kiểm tra xem họ đã nằm trong bảng NopQuy của đợt này chưa
            string query = @"
                SELECT tv.IDThanhVien, tv.HoTen, tv.MSSV, tv.Class,
                       nq.NgayNop,
                       CASE WHEN nq.IDNop IS NOT NULL THEN N'Đã nộp' ELSE N'Chưa nộp' END AS TrangThai
                FROM ThanhVien tv
                LEFT JOIN NopQuy nq ON tv.IDThanhVien = nq.IDThanhVien AND nq.MaDot = @MaDot";

            SqlParameter[] p2 = { new SqlParameter("@MaDot", maDot) };
            DsThanhVienDongQuy = DbHelper.ExecuteQuery(query, p2);

            return Page();
        }

        // Hàm xử lý khi bấm nút "Xác nhận đã đóng tiền"
        public IActionResult OnPostConfirm(int idThanhVien, int maDot, decimal soTien)
        {
            // Chèn một dòng ghi nhận vào bảng NopQuy
            string insertQuery = "INSERT INTO NopQuy (IDThanhVien, MaDot, NgayNop, SoTien) VALUES (@IDThanhVien, @MaDot, GETDATE(), @SoTien)";
            SqlParameter[] parameters = {
                new SqlParameter("@IDThanhVien", idThanhVien),
                new SqlParameter("@MaDot", maDot),
                new SqlParameter("@SoTien", soTien)
            };
            DbHelper.ExecuteNonQuery(insertQuery, parameters);

            // Tải lại trang hiện tại để cập nhật giao diện
            return RedirectToPage(new { maDot = maDot });
        }
    }
}