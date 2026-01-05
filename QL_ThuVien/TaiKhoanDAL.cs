using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_ThuVien
{
    internal class TaiKhoanDAL
    {
        public static int DangNhap(string username, string password)
        {
            SqlConnection conn = DbConnect.GetConnection();
            conn.Open();

            string sql = @"SELECT MaTK 
                       FROM TaiKhoan 
                       WHERE TenDangNhap = @u 
                         AND MatKhau = @p 
                         AND TrangThai = 1";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            object result = cmd.ExecuteScalar();
            conn.Close();

            return result == null ? -1 : (int)result;
        }

        public static int DangKy(string username, string password, int mavaitro)
        {
            SqlConnection conn = DbConnect.GetConnection();
            conn.Open();

            string sql = @"INSERT INTO TaiKhoan(TenDangNhap, MatKhau, MaVaiTro, TrangThai)
                   OUTPUT INSERTED.MaTK
                   VALUES (@u, @p, @v, 1)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@v", mavaitro);

            int maTK = (int)cmd.ExecuteScalar();
            conn.Close();

            return maTK;
        }
        public static int GetMaTK(string username)
        {
            SqlConnection conn = DbConnect.GetConnection();
            conn.Open();

            string sql = "SELECT MaTK FROM TaiKhoan WHERE TenDangNhap = @u";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);

            int maTK = (int)cmd.ExecuteScalar();
            conn.Close();

            return maTK;
        }
        public static LoginResult DangNhapLayVaiTro(string user, string pass)
        {
            SqlConnection conn = DbConnect.GetConnection();
            conn.Open();

            string sql = @"SELECT MaTK, MaVaiTro 
                   FROM TaiKhoan 
                   WHERE TenDangNhap = @u AND MatKhau = @p";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", user);
            cmd.Parameters.AddWithValue("@p", pass);

            SqlDataReader rd = cmd.ExecuteReader();

            if (rd.Read())
            {
                LoginResult kq = new LoginResult();
                kq.MaTK = rd.GetInt32(0);
                kq.MaVaiTro = rd.GetInt32(1);

                conn.Close();
                return kq;
            }

            conn.Close();
            return null;
        }

    }
}

