using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCLB_Web // Đưa về namespace gốc của dự án để tất cả các trang Web dễ dàng gọi đến
{
    public static class DbHelper
    {
        // Chuỗi kết nối Database mẫu chuẩn cho SQL Server cục bộ trên máy
        private static readonly string ConnectionString = @"Server=localhost\SQLEXPRESS;Database=QLCLB;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// Khởi tạo và trả về đối tượng kết nối SQL Server
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// Thực thi các câu lệnh Thêm, Sửa, Xóa (INSERT, UPDATE, DELETE)
        /// </summary>
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Thực thi câu lệnh truy vấn dữ liệu trả về dạng bảng lưới (SELECT)
        /// </summary>
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        /// <summary>
        /// Thực thi câu lệnh trả về duy nhất một giá trị (Ví dụ: COUNT, SUM, MAX)
        /// </summary>
        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}