using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_ThuVien
{
    public class DocGiaDAL
    {
        public static void ThemDocGia(int maTK,string hoTen,string sdt,string email,string diaChi,DateTime ngaySinh)
        {
            DateTime ngaylap = DateTime.Now;
            DateTime ngayhethan = ngaylap.AddYears(2);

            string sql = @"
    INSERT INTO DocGia
    (HoTen, SDT, Email, DiaChi, NgaySinh, MaTK, NgayLapThe, NgayHetHan)
    VALUES
    (@ht, @sdt, @em, @dc, @ns, @mtk, @nl, @nhh)
    ";

            using (SqlConnection conn = DbConnect.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@mtk", maTK);
                cmd.Parameters.AddWithValue("@ht", hoTen);
                cmd.Parameters.AddWithValue("@sdt", sdt);
                cmd.Parameters.AddWithValue("@em", email);
                cmd.Parameters.AddWithValue("@dc", diaChi);
                cmd.Parameters.AddWithValue("@ns", ngaySinh);
                cmd.Parameters.AddWithValue("@nl", ngaylap);
                cmd.Parameters.AddWithValue("@nhh", ngayhethan);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public static bool TheConHan(int maTK)
        {
            SqlConnection conn = DbConnect.GetConnection();
            conn.Open();

            string sql = "SELECT NgayHetHan FROM DocGia WHERE MaTK = @tk";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@tk", maTK);

            object kq = cmd.ExecuteScalar();
            conn.Close();

            if (kq == null) return false;

            DateTime han = (DateTime)kq;
            return DateTime.Now <= han;
        }
        public static DataTable TimKiem(string tuKhoa)
        {
            SqlConnection conn = DbConnect.GetConnection();
            conn.Open();

            string sql = @"SELECT * 
                       FROM DocGia
                       WHERE TenDocGia LIKE @kw 
                          OR SoDienThoai LIKE @kw";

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
