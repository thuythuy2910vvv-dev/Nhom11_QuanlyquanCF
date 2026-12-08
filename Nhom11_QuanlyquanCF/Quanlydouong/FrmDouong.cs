using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF.Quanlydouong
{
    public partial class FrmDouong : Form
    {
        public FrmDouong()
        {
            InitializeComponent();
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
            btnSua.Enabled = false;
            btnL.Enabled = false;
            btnXoa.Enabled = false;
            btnBoqua.Enabled = false;
            txtMa.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMa.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            btnBoqua.Enabled = true;
            resetvalue();

        }
        private void resetvalue()
        {
            txtMa.Text = "";
            txtTen.Text = "";
            cboNhom.Text = "";
            txtGia.Text = "";
            txtDvt.Text = "";
            cboTrangthai.Text = "";
        }

        private void btnL_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "")
            {
                MessageBox.Show("Ban chua nhap ma do uong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMa.Focus();
                return;
            }
            if (txtTen.Text == "")
            {
                MessageBox.Show("Ban chua nhap ten do uong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTen.Focus();
                return;
            }
            if (cboNhom.Text == "")
            {
                MessageBox.Show("Ban chua chon ma do uong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboNhom.Focus();
                return;
            }
            if (txtGia.Text == "")
            {
                MessageBox.Show("Ban chua nhap gia do uong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtGia.Focus();
                return;
            }
            if (txtDvt.Text == "")
            {
                MessageBox.Show("Ban chua nhap don vi tinh", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDvt.Focus();
                return;
            }
            if (cboTrangthai.Text == "")
            {
                MessageBox.Show("Ban chua chon ma do uong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboTrangthai.Focus();
                return;
            }
            resetvalue();
            txtMa.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "")
            {
                MessageBox.Show("Ban chua chon do uong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTen.Text == "")
            {
                MessageBox.Show("Ban chua nhap ten do uong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTen.Focus();
                return;
            }
            if (cboNhom.Text == "")
            {
                MessageBox.Show("Ban chua chon ma do uong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboNhom.Focus();
                return;
            }
            if (txtGia.Text == "")
            {
                MessageBox.Show("Ban chua nhap gia do uong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtGia.Focus();
                return;
            }
            if (txtDvt.Text == "")
            {
                MessageBox.Show("Ban chua nhap don vi tinh", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDvt.Focus();
                return;
            }
            if (cboTrangthai.Text == "")
            {
                MessageBox.Show("Ban chua chon ma do uong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboTrangthai.Focus();
                return;
            }
            resetvalue();
            btnBoqua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void dgvDoUong_Click(object sender, EventArgs e)

        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMa.Focus();
                return;
            }
            
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiemDoUong();

        }
        private void TimKiemDoUong()
        {
            // Code tìm kiếm bạn đã viết
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMa.Text =="")
            {
                MessageBox.Show("Ban chua chon du lieu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMa.Focus();
                return;
            }
            resetvalue();
            txtMa.Enabled = false;
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            resetvalue();
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnL.Enabled = true;
        }

    }
}
