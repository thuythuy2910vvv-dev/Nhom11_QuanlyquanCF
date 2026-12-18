//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Nhom11_QuanlyquanCF._Form.Quanlyban
//{
//    public partial class FrmQLBan : Form
//    {


//        private void button7_Click(object sender, EventArgs e)
//        {

//        }

//        private void btnQuanlyban_Click(object sender, EventArgs e)
//        {

//        }

//        private void btnGoimon_Click(object sender, EventArgs e)
//        {

//        }
//        private Button banDangChon;

//        public FrmQLBan()
//        {
//            InitializeComponent();
//            if (Nhom11_QuanlyquanCF.Class.Database.KiemTraKetNoi())
//            {
//                MessageBox.Show("Kết nối SQL Server thành công!");
//            }
//            else
//            {
//                MessageBox.Show("Không thể kết nối SQL Server!");
//            }

//            Button[] dsBan = {
//        btnB1, btnB2, btnB3, btnB4, btnB5,
//        btnB6, btnB7, btnB8, btnB9, btnB10
//    };

//            foreach (Button btn in dsBan)
//            {
//                btn.Tag = "Trống";
//                btn.BackColor = Color.FromArgb(232, 241, 230);
//                btn.Click += BtnBan_Click;
//            }

//            btnDongban.Click += btnDongBan_Click;
//        }

//        private void BtnBan_Click(object sender, EventArgs e)
//        {
//            Button btn = (Button)sender;
//            banDangChon = btn;

//            string trangThai = btn.Tag.ToString();

//            if (trangThai == "Trống")
//            {
//                DialogResult kq = MessageBox.Show(
//                    "Bạn muốn mở " + btn.Text + " không?",
//                    "Xác nhận mở bàn",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Question);

//                if (kq == DialogResult.Yes)
//                {
//                    btn.Tag = "Đang phục vụ";
//                    btn.Text = btn.Name.Replace("btn", "") + "\nĐang phục vụ";
//                    btn.BackColor = Color.FromArgb(248, 229, 211);

//                    MessageBox.Show("Mở bàn thành công!");
//                }
//            }
//            else
//            {
//                MessageBox.Show("Bàn này đang được sử dụng!");
//            }
//        }

//        private void btnDongBan_Click(object sender, EventArgs e)
//        {
//            if (banDangChon == null)
//            {
//                MessageBox.Show("Vui lòng chọn bàn cần đóng!");
//                return;
//            }

//            if (banDangChon.Tag.ToString() == "Trống")
//            {
//                MessageBox.Show("Bàn này hiện đang trống!");
//                return;
//            }

//            DialogResult kq = MessageBox.Show(
//                "Bạn có muốn đóng bàn này không?",
//                "Xác nhận đóng bàn",
//                MessageBoxButtons.YesNo,
//                MessageBoxIcon.Question);

//            if (kq == DialogResult.Yes)
//            {
//                banDangChon.Tag = "Trống";
//                banDangChon.Text = banDangChon.Name.Replace("btn", "");
//                banDangChon.BackColor = Color.FromArgb(232, 241, 230);

//                MessageBox.Show("Đóng bàn thành công!");

//                banDangChon = null;
//            }
//        }


//    }
//}




using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Nhom11_QuanlyquanCF.Class;

namespace Nhom11_QuanlyquanCF._Form.Quanlyban
{
    public partial class FrmQLBan : Form
    {
        // Thong tin mot ban
        private class ThongTinBan
        {
            public int MaBan { get; set; }
            public string TenBan { get; set; }
            public string KhuVuc { get; set; }
            public int SoCho { get; set; }
            public string TrangThai { get; set; }
        }

        private List<ThongTinBan> danhSachBan = new List<ThongTinBan>();
        private List<Button> danhSachNutBan = new List<Button>();

        private Button banDangChon;

        // Mau sac giao dien
        private readonly Color mauBanTrong =
            Color.FromArgb(232, 241, 230);

        private readonly Color mauBanDangDung =
            Color.FromArgb(248, 229, 211);

        private readonly Color mauVienChon =
            Color.FromArgb(150, 118, 94);

        public FrmQLBan()
        {
            InitializeComponent();

            // Dieu chinh khu vuc so do
            pnlMain.Height = 510;

            // Khoi tao 10 nut ban co san
            KhoiTaoNutBan();

            // Gan su kien cho cac nut loc
            //button1.Click -= button1_Click;
            //button1.Click += button1_Click;

            //button2.Click -= button2_Click;
            //button2.Click += button2_Click;

            //button3.Click -= button3_Click;
            //button3.Click += button3_Click;

            // Nut dong ban
            btnDongban.Click += btnDongBan_Click;

            // Tai du lieu tu SQL Server
            TaiDanhSachBan();
        }

        // Tao danh sach nut ban
        private void KhoiTaoNutBan()
        {
            Button[] nutCoSan =
            {
                btnB1, btnB2, btnB3, btnB4, btnB5,
                btnB6, btnB7, btnB8, btnB9, btnB10
            };

            foreach (Button btn in nutCoSan)
            {
                btn.Size = new Size(140, 90);
                btn.Font = new Font(
                    "Times New Roman",
                    12.5F,
                    FontStyle.Bold
                );

                btn.FlatStyle = FlatStyle.Flat;
                btn.UseVisualStyleBackColor = false;
                btn.ForeColor = Color.Black;

                btn.Click -= BtnBan_Click;
                btn.Click += BtnBan_Click;

                danhSachNutBan.Add(btn);
            }

            // Chinh nut dong ban
            btnDongban.Size = new Size(150, 42);
            btnDongban.Location = new Point(810, 465);
        }

        // Doc du lieu ban tu database
        private void TaiDanhSachBan()
        {
            try
            {
                danhSachBan.Clear();

                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT MaBan, TenBan, KhuVuc, SoCho, TrangThai
                        FROM Ban
                        ORDER BY MaBan";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ThongTinBan ban = new ThongTinBan();

                            ban.MaBan = Convert.ToInt32(reader["MaBan"]);
                            ban.TenBan = reader["TenBan"].ToString();
                            ban.KhuVuc = reader["KhuVuc"].ToString();
                            ban.SoCho = Convert.ToInt32(reader["SoCho"]);
                            ban.TrangThai = reader["TrangThai"].ToString();

                            danhSachBan.Add(ban);
                        }
                    }
                }

                // Neu so ban nhieu hon so nut co san
                while (danhSachNutBan.Count < danhSachBan.Count)
                {
                    Button btn = new Button();

                    btn.Size = new Size(140, 90);
                    btn.Font = new Font(
                        "Times New Roman",
                        12.5F,
                        FontStyle.Bold
                    );

                    btn.FlatStyle = FlatStyle.Flat;
                    btn.UseVisualStyleBackColor = false;
                    btn.ForeColor = Color.Black;

                    btn.Click += BtnBan_Click;

                    pnlMain.Controls.Add(btn);
                    danhSachNutBan.Add(btn);
                }

                // Hien thi tat ca ban
                HienThiBan("Tất cả");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách bàn!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Hien thi va sap xep ban
        private void HienThiBan(string khuVuc)
        {
            List<ThongTinBan> dsHienThi =
                new List<ThongTinBan>();

            foreach (ThongTinBan ban in danhSachBan)
            {
                if (khuVuc == "Tất cả" || ban.KhuVuc == khuVuc)
                {
                    dsHienThi.Add(ban);
                }
            }

            banDangChon = null;

            int soCot = 5;
            int rong = 140;
            int cao = 90;
            int khoangCachNgang = 25;
            int khoangCachDoc = 8;
            int viTriBatDauY = 75;

            for (int i = 0; i < danhSachNutBan.Count; i++)
            {
                Button btn = danhSachNutBan[i];

                if (i >= dsHienThi.Count)
                {
                    btn.Visible = false;
                    btn.Tag = null;
                    continue;
                }

                ThongTinBan ban = dsHienThi[i];

                btn.Visible = true;
                btn.Tag = ban;

                btn.Text =
                    ban.TenBan + "\n" +
                    ban.SoCho + " chỗ\n" +
                    ban.TrangThai;

                btn.BackColor = ban.TrangThai == "Trống"
                    ? mauBanTrong
                    : mauBanDangDung;

                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor =
                    Color.FromArgb(70, 65, 55);

                btn.Size = new Size(rong, cao);

                // Tinh vi tri theo tung hang
                int hang = i / soCot;
                int cot = i % soCot;

                int soBanTrongHang =
                    Math.Min(soCot, dsHienThi.Count - hang * soCot);

                // Can giua tung hang
                int tongChieuRong =
                    soBanTrongHang * rong +
                    (soBanTrongHang - 1) * khoangCachNgang;

                int xBatDau =
                    (pnlMain.ClientSize.Width - tongChieuRong) / 2;

                int x = xBatDau +
                    cot * (rong + khoangCachNgang);

                int y = viTriBatDauY +
                    hang * (cao + khoangCachDoc);

                btn.Location = new Point(x, y);
                btn.BringToFront();
            }

            // Dua nut dong ban xuong duoi so do
            int soHang = (int)Math.Ceiling(
                dsHienThi.Count / (double)soCot
            );

            btnDongban.Location = new Point(
                pnlMain.ClientSize.Width - btnDongban.Width - 40,
                viTriBatDauY +
                soHang * (cao + khoangCachDoc) + 5
            );

            btnDongban.BringToFront();
        }

        // Su kien khi bam vao ban
        private void BtnBan_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (btn == null || btn.Tag == null)
                return;

            banDangChon = btn;

            ThongTinBan ban = btn.Tag as ThongTinBan;

            if (ban == null)
                return;

            // Danh dau ban dang chon
            foreach (Button nut in danhSachNutBan)
            {
                nut.FlatAppearance.BorderSize = 1;
                nut.FlatAppearance.BorderColor =
                    Color.FromArgb(70, 65, 55);
            }

            btn.FlatAppearance.BorderSize = 3;
            btn.FlatAppearance.BorderColor = mauVienChon;

            // Neu ban dang trong thi hoi mo ban
            if (ban.TrangThai == "Trống")
            {
                DialogResult kq = MessageBox.Show(
                    "Bạn muốn mở " + ban.TenBan + " không?",
                    "Xác nhận mở bàn",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (kq == DialogResult.Yes)
                {
                    CapNhatTrangThai(ban.MaBan, "Đang sử dụng");
                }
            }
            else
            {
                MessageBox.Show(
                    ban.TenBan +
                    " đang được sử dụng.\n" +
                    "Bạn có thể chọn nút Đóng bàn nếu muốn đóng bàn này."
                );
            }
        }

        // Cap nhat trang thai trong SQL Server
        private void CapNhatTrangThai(
            int maBan,
            string trangThaiMoi)
        {
            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        UPDATE Ban
                        SET TrangThai = @TrangThai
                        WHERE MaBan = @MaBan";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@TrangThai",
                            trangThaiMoi
                        );

                        cmd.Parameters.AddWithValue(
                            "@MaBan",
                            maBan
                        );

                        int ketQua = cmd.ExecuteNonQuery();

                        if (ketQua > 0)
                        {
                            MessageBox.Show(
                                trangThaiMoi == "Trống"
                                    ? "Đóng bàn thành công!"
                                    : "Mở bàn thành công!"
                            );

                            TaiDanhSachBan();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Không tìm thấy bàn cần cập nhật!"
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật trạng thái bàn!\n" + ex.Message
                );
            }
        }

        // Dong ban dang duoc chon
        private void btnDongBan_Click(object sender, EventArgs e)
        {
            if (banDangChon == null || banDangChon.Tag == null)
            {
                MessageBox.Show("Vui lòng chọn bàn cần đóng!");
                return;
            }

            ThongTinBan ban = banDangChon.Tag as ThongTinBan;

            if (ban == null)
                return;

            if (ban.TrangThai == "Trống")
            {
                MessageBox.Show("Bàn này hiện đang trống!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có muốn đóng " + ban.TenBan + " không?",
                "Xác nhận đóng bàn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kq == DialogResult.Yes)
            {
                CapNhatTrangThai(ban.MaBan, "Trống");
            }
        }

        // Loc tang 1
        private void button1_Click(object sender, EventArgs e)
        {
            HienThiBan("Tầng 1");
        }

        // Loc tang 2
        private void button2_Click(object sender, EventArgs e)
        {
            HienThiBan("Tầng 2");
        }

        // Hien thi tat ca
        private void button3_Click(object sender, EventArgs e)
        {
            HienThiBan("Tất cả");
        }

        private void button7_Click(object sender, EventArgs e)
        {
        }

        private void btnQuanlyban_Click(object sender, EventArgs e)
        {
        }

        private void btnGoimon_Click(object sender, EventArgs e)
        {
        }
    }
}
