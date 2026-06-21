using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCLB_Web // Đưa về namespace chung để toàn dự án nhận diện được nhau
{
    public class AccountService
    {
        // Hàm xử lý Đăng nhập
        public DataTable Login(string username, string password)
        {
            string query = @"SELECT tk.IDTaiKhoan, tk.Username, tk.Role, tv.IDThanhVien, tv.HoTen 
                             FROM TaiKhoan tk 
                             LEFT JOIN ThanhVien tv ON tk.IDTaiKhoan = tv.IDTaiKhoan 
                             WHERE tk.Username = @User AND tk.Password = @Pass";

            SqlParameter[] p = {
                new SqlParameter("@User", username),
                new SqlParameter("@Pass", password)
            };

            return DbHelper.ExecuteQuery(query, p);
        }

        // Hàm xử lý Đăng ký tài khoản
        public bool RegisterAccount(string username, string password, string role, string hoTen, string mssv, string @class, string email, string sdt)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        string q1 = "INSERT INTO TaiKhoan (Username, Password, Role) OUTPUT INSERTED.IDTaiKhoan VALUES (@User, @Pass, @Role)";
                        SqlCommand cmd1 = new SqlCommand(q1, conn, trans);
                        cmd1.Parameters.AddWithValue("@User", username);
                        cmd1.Parameters.AddWithValue("@Pass", password);
                        cmd1.Parameters.AddWithValue("@Role", role);
                        int newAccId = (int)cmd1.ExecuteScalar();

                        string q2 = "INSERT INTO ThanhVien (HoTen, MSSV, Class, Email, SDT, IDTaiKhoan) VALUES (@Name, @Mssv, @Class, @Email, @Sdt, @AccId)";
                        SqlCommand cmd2 = new SqlCommand(q2, conn, trans);
                        cmd2.Parameters.AddWithValue("@Name", hoTen);
                        cmd2.Parameters.AddWithValue("@Mssv", mssv);
                        cmd2.Parameters.AddWithValue("@Class", @class);
                        cmd2.Parameters.AddWithValue("@Email", email);
                        cmd2.Parameters.AddWithValue("@Sdt", sdt);
                        cmd2.Parameters.AddWithValue("@AccId", newAccId);
                        cmd2.ExecuteNonQuery();

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
        }
    }
}