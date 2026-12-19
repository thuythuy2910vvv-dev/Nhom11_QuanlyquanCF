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
            // Mac dinh an cac chuc nang
            btnQuanlyban.Visible = false;
            btnGoimon.Visible = false;
            btnQuanlydouong.Visible = false;
            btnQuanlynhommon.Visible = false;
            btnQuanlyhoadon.Visible = false;
            btnQuanlykho.Visible = false;
            btnQuanlynguyenlieu.Visible = false;
            btnThongke.Visible = false;
            btnQuanlytaikhoan.Visible = false;

            // Trang chu va dang xuat luon hien
            btnTrangchu.Visible = true;
            btnDangxuat.Visible = true;

            // ADMIN
            if (PhanQuyen.LaAdmin())
            {
                btnQuanlyban.Visible = true;
                btnGoimon.Visible = true;
                btnQuanlydouong.Visible = true;
                btnQuanlynhommon.Visible = true;
                btnQuanlyhoadon.Visible = true;
                btnQuanlykho.Visible = true;
                btnQuanlynguyenlieu.Visible = true;
                btnThongke.Visible = true;
                btnQuanlytaikhoan.Visible = true;
            }

            // THU NGAN
            else if (PhanQuyen.LaThuNgan())
            {
                btnQuanlyhoadon.Visible = true;
            }

            // NHAN VIEN PHUC VU
            else if (PhanQuyen.LaNhanVienPhucVu())
            {
                btnQuanlyban.Visible = true;
                btnGoimon.Visible = true;
            }

            // QUAN LY KHO
            else if (PhanQuyen.LaQuanLyKho())
            {
                btnQuanlykho.Visible = true;
                btnQuanlynguyenlieu.Visible = true;
            }
        }

        private void btnDangxuat_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                // Xoa thong tin tai khoan dang dang nhap
                phiendangnhap.DangXuat();

                // Dong trang chu
                this.Close();
            }

        }

        private void btnQuanlytaikhoan_Click(object sender, EventArgs e)
        {
            // Kiểm tra quyền Admin
            if (!PhanQuyen.LaAdmin())
            {
                MessageBox.Show(
                    "Bạn không có quyền quản lý tài khoản!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            //// Mở form quản lý tài khoản
            //Nhom11_QuanlyquanCF._Form.QuanlyTK.FrmQuanlyTK frm =
            //    new Nhom11_QuanlyquanCF._Form.QuanlyTK.FrmQuanlyTK();

            Moform(new Nhom11_QuanlyquanCF._Form.QuanlyTK.FrmQuanlyTK());

            //frm.ShowDialog();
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
            Moform(new _Form.Trangchu.FrmTrangchu());
        }
    }
}
