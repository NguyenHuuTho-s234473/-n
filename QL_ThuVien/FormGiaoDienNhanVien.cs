using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_ThuVien
{
    public partial class FormGiaoDienNhanVien : Form
    {
        private int _maTK;
        private int _maVaiTro;

        public FormGiaoDienNhanVien(int maTK, int maVaiTro)
        {
            InitializeComponent();
            _maTK = maTK;
            _maVaiTro = maVaiTro;
        }
        string boLocDangChon = "";
        public FormGiaoDienNhanVien()
        {
            InitializeComponent();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLgin l = new FormLgin();
            l.Show();
        }

        private void btnBoLoc_Click(object sender, EventArgs e)
        {
            cmsMenuBoLoc.Show(btnBoLoc, 0, btnBoLoc.Height);
        }

        private void tsmSach_Click(object sender, EventArgs e)
        {
            boLocDangChon = "TenSach";
        }

        private void tsmLoaiSach_Click(object sender, EventArgs e)
        {
            boLocDangChon = "TheLoai";
        }

        private void tsmDocGia_Click(object sender, EventArgs e)
        {
            boLocDangChon = "Độc giả";
        }

        private void tsmKeSach_Click(object sender, EventArgs e)
        {
            boLocDangChon = "Kệ sách";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (boLocDangChon == "")
            {
                MessageBox.Show("Vui lòng chọn bộ lọc!");
                return;
            }

            string tuKhoa = txtTimKiem.Text.Trim();
            if (tuKhoa == "")
            {
                MessageBox.Show("Nhập từ khóa tìm kiếm!");
                return;
            }

            if (boLocDangChon == "Sach")
            {
                dgvTimKiem.DataSource = SachDAL.TimKiem(tuKhoa);
            }
            else if (boLocDangChon == "LoaiSach")
            {
                dgvTimKiem.DataSource = LoaiSachDAL.TimKiem(tuKhoa);
            }
            else if (boLocDangChon == "KeSach")
            {
                dgvTimKiem.DataSource = KeSachDAL.TimKiem(tuKhoa);
            }
            else if (boLocDangChon == "DocGia")
            {
                dgvTimKiem.DataSource = DocGiaDAL.TimKiem(tuKhoa);
            }

            MessageBox.Show("Bộ lọc: " + boLocDangChon);
        }

        private void btnLapPhieuPhat_Click(object sender, EventArgs e)
        {

        }
    }
}
