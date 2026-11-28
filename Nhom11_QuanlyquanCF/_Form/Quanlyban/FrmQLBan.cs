using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF._Form.Quanlyban
{
    public partial class FrmQLBan : Form
    {
      

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void btnQuanlyban_Click(object sender, EventArgs e)
        {

        }

        private void btnGoimon_Click(object sender, EventArgs e)
        {

        }
        private Button banDangChon;

        public FrmQLBan()
        {
            InitializeComponent();

            Button[] dsBan = {
        btnB1, btnB2, btnB3, btnB4, btnB5,
        btnB6, btnB7, btnB8, btnB9, btnB10
    };

            foreach (Button btn in dsBan)
            {
                btn.Tag = "Trống";
                btn.BackColor = Color.FromArgb(232, 241, 230);
                btn.Click += BtnBan_Click;
            }

            btnDongban.Click += btnDongBan_Click;
        }

        private void BtnBan_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            banDangChon = btn;

            string trangThai = btn.Tag.ToString();

            if (trangThai == "Trống")
            {
                DialogResult kq = MessageBox.Show(
                    "Bạn muốn mở " + btn.Text + " không?",
                    "Xác nhận mở bàn",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (kq == DialogResult.Yes)
                {
                    btn.Tag = "Đang phục vụ";
                    btn.Text = btn.Name.Replace("btn", "") + "\nĐang phục vụ";
                    btn.BackColor = Color.FromArgb(248, 229, 211);

                    MessageBox.Show("Mở bàn thành công!");
                }
            }
            else
            {
                MessageBox.Show("Bàn này đang được sử dụng!");
            }
        }

        private void btnDongBan_Click(object sender, EventArgs e)
        {
            if (banDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn bàn cần đóng!");
                return;
            }

            if (banDangChon.Tag.ToString() == "Trống")
            {
                MessageBox.Show("Bàn này hiện đang trống!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có muốn đóng bàn này không?",
                "Xác nhận đóng bàn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                banDangChon.Tag = "Trống";
                banDangChon.Text = banDangChon.Name.Replace("btn", "");
                banDangChon.BackColor = Color.FromArgb(232, 241, 230);

                MessageBox.Show("Đóng bàn thành công!");

                banDangChon = null;
            }
        }


    }
}
