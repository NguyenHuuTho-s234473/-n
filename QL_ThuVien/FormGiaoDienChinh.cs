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
    public partial class FormGiaoDienChinh : Form
    {
        public FormGiaoDienChinh()
        {
            InitializeComponent();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            Form_Register l = new Form_Register();
            l.Show();
            this.Hide();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            FormLgin r = new FormLgin();
            r.Show();
            this.Hide();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn thoát không? 😢",
                    "Xác nhận thoát",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Question
    );

            if (kq == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
