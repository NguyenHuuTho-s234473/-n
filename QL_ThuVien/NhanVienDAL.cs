using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_ThuVien
{
    internal class NhanVienDAL
    {
        public static void ThemNhanVien(int maTK, string hoTen, string sdt, DateTime ngaySinh)
        {
            using (SqlConnection conn = DbConnect.GetConnection())
            {
                string sql = @"INSERT INTO NhanVien
                       (MaTK, HoTen, SDT, NgaySinh)
                       VALUES (@maTK, @hoTen, @sdt, @ngaySinh)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maTK", maTK);
                cmd.Parameters.AddWithValue("@hoTen", hoTen);
                cmd.Parameters.AddWithValue("@sdt", sdt);
                cmd.Parameters.AddWithValue("@ngaySinh", ngaySinh);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
