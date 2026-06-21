using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace QuanLyCLB_Web.Pages
{
    public class AttendanceModel : PageModel
    {
        public DataTable DsDiemDanh { get; set; }
        public string TieuDeCuocHop { get; set; }

        [BindProperty(SupportsGet = true)]
        public int IdHop { get; set; } // Đảm bảo dùng đúng IdHop thống nhất với trang Meetings

        public IActionResult OnGet(int? idHop)
        {
            // Nếu không nhận được mã cuộc họp, đá về trang danh sách
            if (idHop == null) return RedirectToPage("/Meetings");
            IdHop = idHop.Value;

            // 1. Lấy tiêu đề cuộc họp
            string meetingQuery = "SELECT TieuDe FROM LichHop WHERE IDHop = @IDHop";
            SqlParameter[] p1 = { new SqlParameter("@IDHop", IdHop) };
            DataTable dtMeeting = DbHelper.ExecuteQuery(meetingQuery, p1);
            if (dtMeeting.Rows.Count > 0)
            {
                TieuDeCuocHop = dtMeeting.Rows[0]["TieuDe"].ToString();
            }

            // 2. LẤY TRẠNG THÁI: Kết nối chuẩn bảng ThanhVien với ThamGiaHop dựa trên đúng cuộc họp hiện tại
            string query = @"
                SELECT tv.IDThanhVien, tv.HoTen, tv.MSSV, tv.Class,
                       ISNULL(tgh.CoMat, 0) AS CoMat
                FROM ThanhVien tv
                LEFT JOIN ThamGiaHop tgh ON tv.IDThanhVien = tgh.IDThanhVien AND tgh.IDHop = @IDHop";

            SqlParameter[] p2 = { new SqlParameter("@IDHop", IdHop) };
            DsDiemDanh = DbHelper.ExecuteQuery(query, p2);

            return Page();
        }

        // Hàm xử lý bấm nút đảo trạng thái
        public IActionResult OnPostToggle(int idThanhVien, int idHop, int trangThaiHienTai)
        {
            // Kiểm tra xem thành viên này đã có dòng nào trong cuộc họp này chưa
            string checkQuery = "SELECT IDThamGia FROM ThamGiaHop WHERE IDHop = @IDHop AND IDThanhVien = @IDThanhVien";
            SqlParameter[] pCheck = {
                new SqlParameter("@IDHop", idHop),
                new SqlParameter("@IDThanhVien", idThanhVien)
            };
            DataTable dt = DbHelper.ExecuteQuery(checkQuery, pCheck);

            // Đảo trạng thái: nếu đang 1 (Có mặt) thì thành 0 (Vắng), ngược lại đang 0 thì thành 1
            int trangThaiMoi = (trangThaiHienTai == 1) ? 0 : 1;

            if (dt.Rows.Count > 0)
            {
                // Có rồi thì UPDATE
                string updateQuery = "UPDATE ThamGiaHop SET CoMat = @CoMat WHERE IDHop = @IDHop AND IDThanhVien = @IDThanhVien";
                SqlParameter[] pUpdate = {
                    new SqlParameter("@CoMat", trangThaiMoi),
                    new SqlParameter("@IDHop", idHop),
                    new SqlParameter("@IDThanhVien", idThanhVien)
                };
                DbHelper.ExecuteNonQuery(updateQuery, pUpdate);
            }
            else
            {
                // Chưa có thì INSERT
                string insertQuery = "INSERT INTO ThamGiaHop (IDHop, IDThanhVien, CoMat) VALUES (@IDHop, @IDThanhVien, @CoMat)";
                SqlParameter[] pInsert = {
                    new SqlParameter("@IDHop", idHop),
                    new SqlParameter("@IDThanhVien", idThanhVien),
                    new SqlParameter("@CoMat", trangThaiMoi)
                };
                DbHelper.ExecuteNonQuery(insertQuery, pInsert);
            }

            // Tải lại trang kèm theo đúng ID cuộc họp để cập nhật giao diện
            return RedirectToPage(new { idHop = idHop });
        }
    }
}