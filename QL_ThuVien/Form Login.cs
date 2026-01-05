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
    public partial class FormLgin : Form
    {
        public FormLgin()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            LoginResult kq = TaiKhoanDAL.DangNhapLayVaiTro(
        txtName.Text.Trim(),
        txtPassword.Text.Trim()
    );

            if (kq == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                return;
            }

            if (kq.MaVaiTro == 4)
            {
                FormGiaoDienDocGia d = new FormGiaoDienDocGia(kq.MaTK);
                d.Show();
            }
            else
            {
                FormGiaoDienNhanVien n = new FormGiaoDienNhanVien(kq.MaTK, kq.MaVaiTro);
                n.Show();
            }

            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            FormGiaoDienChinh c = new FormGiaoDienChinh();
            c.Show();
            this.Close(); // đóng form login
        }
    }
}
