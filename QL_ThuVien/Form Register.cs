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
    public partial class Form_Register : Form
    {

        public Form_Register()
        {
            InitializeComponent();
        }
        private void SetModeNhanVienThuThu(bool isNhanVien)
        {
            // Cho nhập
            txtHoten.Enabled = true;
            txtSDT.Enabled = true;
            dtpNgaySinh.Enabled = true;

            // KHÓA các ô KHÔNG dùng
            txtEmail.Enabled = !isNhanVien;
            txtDiachi.Enabled = !isNhanVien;
            dtLap.Enabled = !isNhanVien;

            // Clear dữ liệu cho chắc
            if (isNhanVien)
            {
                txtEmail.Clear();
                txtDiachi.Clear();
            }
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            int maVaiTro;

            if (rbnThuThu.Checked)
                maVaiTro = 2;
            else if (rbnNhanVien.Checked)
                maVaiTro = 3;
            else if (rbnDocGia.Checked)
                maVaiTro = 4;
            else
            {
                MessageBox.Show("Vui lòng chọn vai trò!");
                return;
            }

            // 1️ TẠO TÀI KHOẢN
            int maTK = TaiKhoanDAL.DangKy(
                txtUsername.Text.Trim(),
                txtPass.Text,
                maVaiTro
            );

            if (maTK <= 0)
            {
                MessageBox.Show("Đăng ký thất bại!");
                return;
            }

            // 2️ TẠO HỒ SƠ THEO VAI TRÒ
            if (maVaiTro == 4) // Độc giả
            {
                DocGiaDAL.ThemDocGia(
                    maTK,
                    txtHoten.Text.Trim(),
                    txtSDT.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtDiachi.Text.Trim(),
                    dtpNgaySinh.Value.Date
);
            }
            else // Nhân viên / Thủ thư
            {
                NhanVienDAL.ThemNhanVien(
                    maTK,
                    txtHoten.Text.Trim(),
                    txtSDT.Text.Trim(),
                    dtpNgaySinh.Value.Date
                );
            }

            MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập.");

            // 3️⃣ QUAY VỀ FORM LOGIN
            FormLgin l = new FormLgin();
            l.Show();
            this.Close();


        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSDT_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbnNhanVien_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnNhanVien.Checked)
                SetModeNhanVienThuThu(true);
        }

        private void rbnThuThu_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnThuThu.Checked)
                SetModeNhanVienThuThu(true);
        }
        private void Form_Register_Load(object sender, EventArgs e)
        {
            SetModeNhanVienThuThu(false); // mặc định Độc giả
        }

        private void rbnDocGia_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnDocGia.Checked)
                SetModeNhanVienThuThu(false);
        }
    }
}
