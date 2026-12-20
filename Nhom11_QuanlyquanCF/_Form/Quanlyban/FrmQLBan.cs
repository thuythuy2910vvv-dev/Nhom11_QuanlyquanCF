
using Nhom11_QuanlyquanCF._Form.Goimon;
using Nhom11_QuanlyquanCF.Class;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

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

            public override string ToString()
            {
                return TenBan + " - " + SoCho + " chỗ - " + KhuVuc;
            }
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
       
            MoformGoimon(ban);
         }        
        
            private void MoformGoimon(ThongTinBan ban)
            {
                FrmGoimon frm = new FrmGoimon(ban.MaBan, ban.TenBan);
                frm.ShowDialog(this);

                TaiDanhSachBan();        // tải lại trạng thái bàn sau khi đóng form gọi món
                ChonLaiBan(ban.MaBan);   // giữ bàn vừa bấm ở trạng thái đang chọn
            }

            private void ChonLaiBan(int maBan)
            {
                foreach (Control c in flpDanhsachban.Controls)
                {
                    Button nut = c as Button;
                    ThongTinBan tt = nut == null ? null : nut.Tag as ThongTinBan;

                    if (tt != null && tt.MaBan == maBan)
                    {
                        banDangChon = nut;
                        nut.FlatAppearance.BorderSize = 3;
                        nut.FlatAppearance.BorderColor = mauVienChon;
                        break;
                    }
                }
            }

// CAP NHAT TRANG THAI BAN
private bool CapNhatTrangThai(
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
                            return true;
                        }
                        else
                        {
                            MessageBox.Show(
                                "Không tìm thấy bàn cần cập nhật!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                            return false;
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
                return false;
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
        private void btnChuyenban_Click_1(object sender, EventArgs e)
        {
            if (banDangChon == null || banDangChon.Tag == null)
            {
                MessageBox.Show("Vui lòng chọn bàn cần chuyển!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ThongTinBan banNguon = banDangChon.Tag as ThongTinBan;
            if (banNguon == null)
                return;

            if (banNguon.TrangThai == "Trống")
            {
                MessageBox.Show(banNguon.TenBan + " đang trống, không có gì để chuyển!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<ThongTinBan> dsBanTrong = new List<ThongTinBan>();
            foreach (ThongTinBan ban in danhSachBan)
            {
                if (ban.TrangThai == "Trống")
                    dsBanTrong.Add(ban);
            }

            if (dsBanTrong.Count == 0)
            {
                MessageBox.Show("Hiện không còn bàn trống để chuyển tới!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ThongTinBan banDich = ChonBanDich(banNguon, dsBanTrong);
            if (banDich == null)
                return;

            DialogResult kq = MessageBox.Show(
                "Chuyển từ " + banNguon.TenBan + " sang " + banDich.TenBan + "?",
                "Xác nhận chuyển bàn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
                ThucHienChuyenBan(banNguon, banDich);
        }

        private ThongTinBan ChonBanDich(ThongTinBan banNguon, List<ThongTinBan> dsBanTrong)
        {
            using (Form frm = new Form())
            {
                frm.Text = "Chuyển bàn";
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.FormBorderStyle = FormBorderStyle.FixedDialog;
                frm.MaximizeBox = false;
                frm.MinimizeBox = false;
                frm.ClientSize = new Size(380, 150);
                frm.BackColor = Color.FromArgb(248, 243, 234);
                frm.Font = new Font("Segoe UI", 10F);

                Label lbl = new Label();
                lbl.Text = "Chuyển " + banNguon.TenBan + " sang bàn:";
                lbl.AutoSize = true;
                lbl.Location = new Point(20, 20);

                ComboBox cbo = new ComboBox();
                cbo.DropDownStyle = ComboBoxStyle.DropDownList;
                cbo.Location = new Point(20, 52);
                cbo.Width = 340;
                foreach (ThongTinBan ban in dsBanTrong)
                    cbo.Items.Add(ban);
                cbo.SelectedIndex = 0;

                Button btnOk = new Button();
                btnOk.Text = "Chuyển";
                btnOk.Size = new Size(100, 34);
                btnOk.Location = new Point(150, 100);
                btnOk.DialogResult = DialogResult.OK;
                btnOk.FlatStyle = FlatStyle.Flat;
                btnOk.FlatAppearance.BorderSize = 0;
                btnOk.BackColor = Color.FromArgb(150, 118, 94);
                btnOk.ForeColor = Color.White;

                Button btnHuy = new Button();
                btnHuy.Text = "Hủy";
                btnHuy.Size = new Size(100, 34);
                btnHuy.Location = new Point(260, 100);
                btnHuy.DialogResult = DialogResult.Cancel;
                btnHuy.FlatStyle = FlatStyle.Flat;
                btnHuy.FlatAppearance.BorderSize = 0;
                btnHuy.BackColor = Color.FromArgb(190, 155, 125);
                btnHuy.ForeColor = Color.White;

                frm.Controls.Add(lbl);
                frm.Controls.Add(cbo);
                frm.Controls.Add(btnOk);
                frm.Controls.Add(btnHuy);
                frm.AcceptButton = btnOk;
                frm.CancelButton = btnHuy;

                if (frm.ShowDialog(this) == DialogResult.OK)
                    return cbo.SelectedItem as ThongTinBan;

                return null;
            }
        }

        private void ThucHienChuyenBan(ThongTinBan banNguon, ThongTinBan banDich)
        {
            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            // Bàn đích: chỉ đổi nếu vẫn còn trống
                            using (SqlCommand cmd = new SqlCommand(
                                @"UPDATE Ban SET TrangThai = N'Đang sử dụng'
                          WHERE MaBan = @MaBan AND TrangThai = N'Trống'", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaBan", banDich.MaBan);

                                if (cmd.ExecuteNonQuery() == 0)
                                {
                                    tran.Rollback();
                                    MessageBox.Show(
                                        banDich.TenBan + " vừa có người sử dụng, vui lòng chọn bàn khác!",
                                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    TaiDanhSachBan();
                                    return;
                                }
                            }

                            // Bàn nguồn: trả về trống
                            using (SqlCommand cmd = new SqlCommand(
                                "UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = @MaBan", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaBan", banNguon.MaBan);
                                cmd.ExecuteNonQuery();
                            }

                            // Chuyển hóa đơn chưa thanh toán sang bàn mới
                            using (SqlCommand cmd = new SqlCommand(
                                @"UPDATE HoaDon SET MaBan = @MaBanMoi
                          WHERE MaBan = @MaBanCu AND TrangThai = N'ChuaThanhToan'", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaBanMoi", banDich.MaBan);
                                cmd.Parameters.AddWithValue("@MaBanCu", banNguon.MaBan);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    "Đã chuyển từ " + banNguon.TenBan + " sang " + banDich.TenBan + "!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSachBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chuyển bàn!\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
  
        private void ApDungQuyen()
        {
            btnChuyenban.Enabled = PhanQuyen.CoQuyen(1, PhanQuyen.SUA);
            btnDongban.Enabled = PhanQuyen.CoQuyen(1, PhanQuyen.SUA);
        }

        private void FrmQLBan_Load(object sender, EventArgs e)
        {
            ApDungQuyen();
        }
    }
    }

