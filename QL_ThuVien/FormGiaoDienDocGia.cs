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
    public partial class FormGiaoDienDocGia : Form
    {
        int _maTK;
        public FormGiaoDienDocGia(int maTK)
        {
            InitializeComponent();
            _maTK = maTK;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormSach s = new FormSach();
            s.ShowDialog();
        }

        private void btnPhieuMuon_Click(object sender, EventArgs e)
        {
            FormPhieuMuon m = new FormPhieuMuon();
            m.ShowDialog();
        }

        private void btnPhieuTra_Click(object sender, EventArgs e)
        {
            FormPhieuTra t = new FormPhieuTra();
            t.ShowDialog();
        }
        private void btnPhieuPhat_Click(object sender, EventArgs e)
        {
            FormPhieuPhat p = new FormPhieuPhat();
            p.ShowDialog();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLgin l = new FormLgin();
            l.Show();
        }
    }
}
