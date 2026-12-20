using Nhom11_QuanlyquanCF.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF._Form.Trangchu
{
    public partial class FrmTrangchu : Form
    {
        public FrmTrangchu()
        {
            InitializeComponent();
            ApDungPhanQuyen();
        }

        private void ApDungPhanQuyen()
        {                   
            try
            {
                PhanQuyen.TaiPhanQuyen();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải phân quyền: " + ex.Message);
            }

            // Trang chủ và đăng xuất luôn hiện
            btnTrangchu.Visible = true;
            btnDangxuat.Visible = true;

            btnQuanlyban.Visible = PhanQuyen.CoQuyen(1);
            btnQuanlynhommon.Visible = PhanQuyen.CoQuyen(2);
            btnQuanlydouong.Visible = PhanQuyen.CoQuyen(3);
            btnQuanlyhoadon.Visible = PhanQuyen.CoQuyen(4);
            btnGoimon.Visible = PhanQuyen.CoQuyen(13);
            btnQuanlynguyenlieu.Visible = PhanQuyen.CoQuyen(7);
            btnQuanlykho.Visible = PhanQuyen.CoQuyen(9);
            btnThongke.Visible = PhanQuyen.CoQuyen(10);
            btnQuanlytaikhoan.Visible = PhanQuyen.CoQuyen(11);
            btnThanhtoan.Visible = PhanQuyen.CoQuyen(5);
        }
            
        

        private void btnDangxuat_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                phiendangnhap.DangXuat();
                this.Close();
            }

        }

        private void btnQuanlytaikhoan_Click(object sender, EventArgs e)
        {
           


            Moform(new Nhom11_QuanlyquanCF._Form.QuanlyTK.FrmQuanlyTK());

        }

        private void Moform(Form form)
        {
            pnlTrangchu.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlTrangchu.Controls.Add(form);
            form.Show();
        }

        private void FrmTrangchu_Load(object sender, EventArgs e)
        {

        }

        private void pnlTrangchu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnQuanlyban_Click(object sender, EventArgs e)
        {
            Moform(new _Form.Quanlyban.FrmQLBan());
        }

        private void btnGoimon_Click(object sender, EventArgs e)
        {
            Moform(new _Form.Goimon.FrmGoimon());
        }

        private void btnQuanlydouong_Click(object sender, EventArgs e)
        {
            Moform(new Quanlydouong.FrmDouong());

        }

        private void btnQuanlynhommon_Click(object sender, EventArgs e)
        {
            Moform(new Quanlydouong.FrmNhomdouong());

        }

        private void btnQuanlyhoadon_Click(object sender, EventArgs e)
        {
            Moform(new _Form.Quanlyhoadon.FrmHoaDon());

        }

        private void btnQuanlykho_Click(object sender, EventArgs e)
        {
            Moform(new _Form.Quanlykho.FrmNhapKho());

        }

        private void btnQuanlynguyenlieu_Click(object sender, EventArgs e)
        {
            Moform(new _Form.Quanlykho.FrmNguyenLieu());

        }

        private void btnThongke_Click(object sender, EventArgs e)
        {
            Moform(new _Form.Thongke.FrmThongke());

        }

        private void btnTrangchu_Click(object sender, EventArgs e)
        {
            pnlTrangchu.Controls.Clear();
            pnlText.Parent = pnlTrangchu;
            pnlTrangchu.Controls.Add(pnlText);
            pnlText.Visible = true;

        }

        private void btnThanhtoan_Click(object sender, EventArgs e)
        {
            Moform(new _Form.Quanlyhoadon.FrmThanhToan());
        }

        private void btnQuanlyCT_Click(object sender, EventArgs e)
        {
            Moform(new _Form.Quanlykho.FrmCongThuc());
        }
    }
}
