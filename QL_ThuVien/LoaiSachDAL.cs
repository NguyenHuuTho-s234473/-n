using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_ThuVien
{
        public class LoaiSachDAL
    {
        public static DataTable TimKiem(string tuKhoa)
        {
            SqlConnection conn = DbConnect.GetConnection();
            conn.Open();

            string sql = @"SELECT * FROM LoaiSach
                       WHERE TenLoai LIKE @kw";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@kw", "%" + tuKhoa + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            conn.Close();
            return dt;
        }
    }
}
