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
    public partial class FormPhieuMuon : Form
    {
        int _maTK;
        public FormPhieuMuon()
        {
            InitializeComponent();
            _maTK = _maTK;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            int maNV = 2; 
            if (!DocGiaDAL.TheConHan(_maTK))
            {
                MessageBox.Show("Thẻ độc giả đã hết hạn!");
                return;
            }

            PhieuMuonDAL.ThemPhieuMuon(
                _maTK,
                maNV,
                dtpNgayMuon.Value,
                dtpHanTra.Value
            );

            MessageBox.Show("Lập phiếu mượn thành công!");
            this.Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
