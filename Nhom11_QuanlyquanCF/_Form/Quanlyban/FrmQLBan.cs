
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

        public FrmQLBan()
        {
            InitializeComponent();

            // Gắn sự kiện cho nút Đóng bàn
            btnDongban.Click += btnDongBan_Click;

            // Tải danh sách bàn từ SQL Server
            TaiDanhSachBan();
        }


        // Danh sách lưu thông tin các bàn
        private List<ThongTinBan> danhSachBan = new List<ThongTinBan>();

        // Bàn đang được chọn
        private Button banDangChon = null;

        // Màu sắc bàn
        private Color mauBanTrong = Color.FromArgb(224, 240, 229);
        private Color mauBanDangDung = Color.FromArgb(249, 232, 218);

        private Color mauVienTrong = Color.FromArgb(150, 190, 160);
        private Color mauVienDangDung = Color.FromArgb(205, 160, 125);
        private Color mauVienChon = Color.FromArgb(150, 118, 94);

        // Lớp lưu thông tin bàn
        private class ThongTinBan
        {
            public int MaBan { get; set; }
            public string TenBan { get; set; }
            public string KhuVuc { get; set; }
            public int SoCho { get; set; }
            public string TrangThai { get; set; }
        }

        // TAI DANH SACH BAN TU SQL SERVER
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

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ThongTinBan ban = new ThongTinBan();

                            ban.MaBan = Convert.ToInt32(
                                reader["MaBan"]);

                            ban.TenBan =
                                reader["TenBan"].ToString();

                            ban.KhuVuc =
                                reader["KhuVuc"].ToString();

                            ban.SoCho = Convert.ToInt32(
                                reader["SoCho"]);

                            ban.TrangThai =
                                reader["TrangThai"].ToString();

                            danhSachBan.Add(ban);
                        }
                    }
                }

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


        // HIEN THI CAC BAN
        private void HienThiBan(string khuVuc)
        {
            List<ThongTinBan> dsHienThi =
                new List<ThongTinBan>();

            foreach (ThongTinBan ban in danhSachBan)
            {
                if (khuVuc == "Tất cả" ||
                    ban.KhuVuc == khuVuc)
                {
                    dsHienThi.Add(ban);
                }
            }

            banDangChon = null;

            flpDanhsachban.SuspendLayout();

            flpDanhsachban.Controls.Clear();

            foreach (ThongTinBan ban in dsHienThi)
            {
                Button btn = new Button();

                btn.Size = new Size(175, 115);
                btn.Margin = new Padding(10);
                btn.Tag = ban;

                btn.Text =
                    ban.TenBan + "\n\n" +
                    ban.SoCho + " chỗ\n" +
                    ban.TrangThai;

                btn.Font = new Font(
                    "Segoe UI", 10.5F, FontStyle.Bold);

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.Cursor = Cursors.Hand;
                btn.UseVisualStyleBackColor = false;

                if (ban.TrangThai == "Trống")
                {
                    btn.BackColor = mauBanTrong;
                    btn.ForeColor =
                        Color.FromArgb(75, 105, 68);

                    btn.FlatAppearance.BorderColor =
                        mauVienTrong;
                }
                else
                {
                    btn.BackColor = mauBanDangDung;
                    btn.ForeColor =
                        Color.FromArgb(145, 99, 63);

                    btn.FlatAppearance.BorderColor =
                        mauVienDangDung;
                }

                btn.Click += BtnBan_Click;

                flpDanhsachban.Controls.Add(btn);
            }

            flpDanhsachban.ResumeLayout();

            CapNhatThongKe();
        }


        // CAP NHAT THONG KE
        private void CapNhatThongKe()
        {
            int tong = danhSachBan.Count;
            int trong = 0;
            int dangSuDung = 0;

            foreach (ThongTinBan ban in danhSachBan)
            {
                if (ban.TrangThai == "Trống")
                    trong++;
                else
                    dangSuDung++;
            }

            lblTongban.Text = tong.ToString();
            lblBantrong.Text = trong.ToString();
            lblDPV.Text = dangSuDung.ToString();
        }


        // SU KIEN CHON BAN
        private void BtnBan_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (btn == null || btn.Tag == null)
                return;

            banDangChon = btn;

            ThongTinBan ban =
                btn.Tag as ThongTinBan;

            if (ban == null)
                return;

            // Bo vien chon o cac ban khac
            foreach (Control control in flpDanhsachban.Controls)
            {
                Button nut = control as Button;

                if (nut == null)
                    continue;

                ThongTinBan thongTin =
                    nut.Tag as ThongTinBan;

                if (thongTin == null)
                    continue;

                nut.FlatAppearance.BorderSize = 1;

                nut.FlatAppearance.BorderColor =
                    thongTin.TrangThai == "Trống"
                    ? mauVienTrong
                    : mauVienDangDung;
            }

            // Danh dau ban dang chon
            btn.FlatAppearance.BorderSize = 3;
            btn.FlatAppearance.BorderColor = mauVienChon;

            // Neu ban trong thi hoi mo ban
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
                    CapNhatTrangThai(
                        ban.MaBan,
                        "Đang sử dụng"
                    );
                }
            }
            else
            {
                MessageBox.Show(
                    ban.TenBan +
                    " đang được sử dụng.\n" +
                    "Bạn có thể chọn nút Đóng bàn nếu muốn đóng bàn này.",
                    "Thông tin bàn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }


        // CAP NHAT TRANG THAI BAN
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

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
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
                                    : "Mở bàn thành công!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            TaiDanhSachBan();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Không tìm thấy bàn cần cập nhật!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật trạng thái bàn!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // DONG BAN
        private void btnDongBan_Click(object sender, EventArgs e)
        {
            if (banDangChon == null ||
                banDangChon.Tag == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn bàn cần đóng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            ThongTinBan ban =
                banDangChon.Tag as ThongTinBan;

            if (ban == null)
                return;

            if (ban.TrangThai == "Trống")
            {
                MessageBox.Show(
                    "Bàn này hiện đang trống!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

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


        // CHUYEN BAN
        private void btnChuyenban_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Chức năng chuyển bàn chưa được triển khai.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }


        // LAM MOI DANH SACH
        private void btnLammoi_Click(object sender, EventArgs e)
        {
            banDangChon = null;

            TaiDanhSachBan();

            MessageBox.Show(
                "Đã cập nhật danh sách bàn!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
