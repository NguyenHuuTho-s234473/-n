using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_ThuVien
{
    internal class PhieuMuonDAL
    {
        public static void ThemPhieuMuon(
            int maDocGia,
            int maNV,
            DateTime ngaymuon,
            DateTime hantra)
        {
            SqlConnection conn = DbConnect.GetConnection();
            conn.Open();

            string sql = @"INSERT INTO PhieuMuon
                           (MaDocGia, MaNV, NgayMuon, HanTra)
                           VALUES (@dg, @nv, @nm, @ht)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@dg", maDocGia);
            cmd.Parameters.AddWithValue("@nv", maNV);
            cmd.Parameters.AddWithValue("@nm", ngaymuon);
            cmd.Parameters.AddWithValue("@ht", hantra);

            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
