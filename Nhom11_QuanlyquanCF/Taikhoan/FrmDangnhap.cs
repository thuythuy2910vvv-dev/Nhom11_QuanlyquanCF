using Nhom11_QuanlyquanCF._Form.Trangchu;
using Nhom11_QuanlyquanCF.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Nhom11_QuanlyquanCF.Class.Matkhauhelper;
namespace Nhom11_QuanlyquanCF.Taikhoan
{
    public partial class FrmDangnhap : Form
    {
        public FrmDangnhap()
        {
            InitializeComponent();
        }

        private void chkHienthimk_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienthimk.Checked)
            {
                txtMatkhau.UseSystemPasswordChar = false;
            }
            else
            {
                txtMatkhau.UseSystemPasswordChar = true;
            }
        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            // Lay thong tin nguoi dung nhap
            string tenDangNhap = txtTendn.Text.Trim();
            string matKhau = txtMatkhau.Text;

            // Kiem tra du lieu nhap
            if (tenDangNhap == "" || matKhau == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!");
                return;
            }

            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                SELECT MaTaiKhoan, TenDangNhap, HoTen, MaVaiTro
                FROM tblTaiKhoan
                WHERE TenDangNhap = @TenDangNhap
                AND MatKhau = @MatKhau
                AND TrangThai = 1";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                        cmd.Parameters.AddWithValue("@MatKhau", MatKhauHelper.Bam(matKhau));

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Luu thong tin tai khoan
                                phiendangnhap.MaTaiKhoan =
                                    Convert.ToInt32(reader["MaTaiKhoan"]);

                                phiendangnhap.TenDangNhap =
                                    reader["TenDangNhap"].ToString();

                                phiendangnhap.HoTen =
                                    reader["HoTen"].ToString();

                                phiendangnhap.MaVaiTro =
                                    reader["MaVaiTro"].ToString();

                                //MessageBox.Show("Đăng nhập thành công!");

                                // Mo giao dien chinh
                                this.Hide();

                                FrmTrangchu frm = new FrmTrangchu();

                                frm.FormClosed += (s, args) =>
                                {
                                    txtMatkhau.Clear();
                                    this.Show();
                                };

                                frm.Show();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản đã bị khóa!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
           
            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không?",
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
