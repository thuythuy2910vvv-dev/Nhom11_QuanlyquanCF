
using Nhom11_QuanlyquanCF._Form.Quanlyhoadon;
using Nhom11_QuanlyquanCF.Class;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF._Form.Goimon
{
    public partial class FrmGoimon : Form
    {
        private class BanItem
        {
            public int MaBan { get; set; }
            public string TenBan { get; set; }
            public string TrangThai { get; set; }

            public override string ToString()
            {
                return TenBan + " - " + TrangThai;
            }
        }

        private class NhomItem
        {
            public string MaNhom { get; set; }
            public string TenNhom { get; set; }

            public override string ToString()
            {
                return TenNhom;
            }
        }

        // =========================
        // DỮ LIỆU MÓN
        // =========================

        private class MonItem
        {
            public int MaDoUong { get; set; }
            public string TenDoUong { get; set; }
            public decimal DonGia { get; set; }
            public string DonViTinh { get; set; }
            public string MoTa { get; set; }
            public string MaNhom { get; set; }
        }

        // =========================
        // GIỎ HÀNG
        // =========================

        private class GioHangItem
        {
            public int MaDoUong { get; set; }
            public string TenDoUong { get; set; }
            public decimal DonGia { get; set; }
            public int SoLuong { get; set; }

            public decimal ThanhTien
            {
                get { return DonGia * SoLuong; }
            }
        }

        private List<MonItem> danhSachMon = new List<MonItem>();

        private Dictionary<int, GioHangItem> gioHang =
            new Dictionary<int, GioHangItem>();

        private string nhomDangChon = "";

        private Color mauNau = Color.FromArgb(104, 75, 53);
        private Color mauNenThe = Color.White;
        private Color mauKem = Color.FromArgb(251, 248, 243);

        // =========================
        // CONSTRUCTOR
        // =========================

        public FrmGoimon()
        {
            InitializeComponent();

            TaoCotGioHang();

            btnGuibep.Click += btnGuibep_Click;
            dgvGioHang.CellContentClick += dgvGioHang_CellContentClick;

            this.Load += FrmGoimon_Load;
        }

        // =========================
        // KHI MỞ FORM
        // =========================

        private void FrmGoimon_Load(object sender, EventArgs e)
        {
            try
            {
                TaiDanhSachBan();
                TaiDanhMuc();
                TaiDanhSachMon();
                CapNhatGioHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu gọi món!\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================
        // KẾT NỐI DATABASE
        // =========================

        private SqlConnection TaoKetNoi()
        {
            SqlConnection conn = Database.GetConnection();

            if (conn.State != ConnectionState.Open)
                conn.Open();

            return conn;
        }

        // =========================
        // TẢI DANH SÁCH BÀN
        // =========================

        private void TaiDanhSachBan()
        {
            BanItem banCu = cboBan.SelectedItem as BanItem;
            int maCanChon = banCu != null ? banCu.MaBan : maBan;
            cboBan.Items.Clear();

            using (SqlConnection conn = TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT MaBan, TenBan, TrangThai
                  FROM Ban
                  ORDER BY MaBan", conn))
            using (SqlDataReader rd = cmd.ExecuteReader())
            {
                while (rd.Read())
                {
                    BanItem ban = new BanItem();

                    ban.MaBan = Convert.ToInt32(rd["MaBan"]);
                    ban.TenBan = rd["TenBan"].ToString();
                    ban.TrangThai = rd["TrangThai"].ToString();

                    cboBan.Items.Add(ban);
                }
            }

            if (cboBan.Items.Count > 0)
            {
                cboBan.SelectedIndex = 0;

                foreach (object item in cboBan.Items)
                {
                    BanItem b = item as BanItem;
                    if (b != null && b.MaBan == maCanChon)
                    {
                        cboBan.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        // =========================
        // TẢI DANH MỤC MÓN
        // =========================

        private void TaiDanhMuc()
        {
            flpNhomMon.Controls.Clear();

            Button btnTatCa = TaoNutDanhMuc("Tất cả");
            btnTatCa.Click += (s, e) =>
            {
                nhomDangChon = "";
                TaiDanhSachMon();
            };

            flpNhomMon.Controls.Add(btnTatCa);

            using (SqlConnection conn = TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT MaNhom, TenNhom
                  FROM NHOMMON
                  WHERE TrangThai = N'Đang kinh doanh'
                  ORDER BY MaNhom", conn))
            using (SqlDataReader rd = cmd.ExecuteReader())
            {
                while (rd.Read())
                {
                    string maNhom = rd["MaNhom"].ToString();
                    string tenNhom = rd["TenNhom"].ToString();

                    Button btn = TaoNutDanhMuc(tenNhom);

                    btn.Click += (s, e) =>
                    {
                        nhomDangChon = maNhom;
                        TaiDanhSachMon();
                    };

                    flpNhomMon.Controls.Add(btn);
                }
            }
        }

        private Button TaoNutDanhMuc(string tenNhom)
        {
            Button btn = new Button();

            btn.Text = tenNhom;
            btn.Width = 160;
            btn.Height = 48;
            btn.Margin = new Padding(5);
            btn.BackColor = mauNau;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Times New Roman", 11, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            return btn;
        }

        // =========================
        // TẢI DANH SÁCH MÓN
        // =========================

        private void TaiDanhSachMon()
        {
            danhSachMon.Clear();
            flpDanhSachMon.Controls.Clear();

            string sql = @"
                SELECT MaDoUong, TenDoUong, DonGia,
                       DonViTinh, MoTa, MaNhom
                FROM DoUong
                WHERE TrangThai = N'Đang bán'";

            if (nhomDangChon != "")
                sql += " AND MaNhom = @MaNhom";

            sql += " ORDER BY MaDoUong";

            using (SqlConnection conn = TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (nhomDangChon != "")
                    cmd.Parameters.AddWithValue("@MaNhom", nhomDangChon);

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        MonItem mon = new MonItem();

                        mon.MaDoUong = Convert.ToInt32(rd["MaDoUong"]);
                        mon.TenDoUong = rd["TenDoUong"].ToString();
                        mon.DonGia = Convert.ToDecimal(rd["DonGia"]);
                        mon.DonViTinh = rd["DonViTinh"].ToString();
                        mon.MoTa = rd["MoTa"].ToString();
                        mon.MaNhom = rd["MaNhom"].ToString();

                        danhSachMon.Add(mon);
                    }
                }
            }

            foreach (MonItem mon in danhSachMon)
            {
                TaoTheMon(mon);
            }

            if (danhSachMon.Count == 0)
            {
                Label lbl = new Label();
                lbl.Text = "Không có món nào trong danh mục này.";
                lbl.AutoSize = true;
                lbl.Font = new Font("Times New Roman", 12);
                flpDanhSachMon.Controls.Add(lbl);
            }
        }

        // =========================
        // TẠO THẺ MÓN
        // =========================

        private void TaoTheMon(MonItem mon)
        {
            Panel pnl = new Panel();

            pnl.Width = 185;
            pnl.Height = 165;
            pnl.Margin = new Padding(8);
            pnl.BackColor = mauNenThe;
            pnl.BorderStyle = BorderStyle.FixedSingle;

            Label lblTen = new Label();
            lblTen.Text = mon.TenDoUong;
            lblTen.Font = new Font("Times New Roman", 13, FontStyle.Bold);
            lblTen.ForeColor = mauNau;
            lblTen.Location = new Point(10, 12);
            lblTen.Size = new Size(160, 35);

            Label lblMoTa = new Label();
            lblMoTa.Text = mon.MoTa;
            lblMoTa.Font = new Font("Times New Roman", 9, FontStyle.Italic);
            lblMoTa.ForeColor = Color.Gray;
            lblMoTa.Location = new Point(10, 50);
            lblMoTa.Size = new Size(160, 30);

            Label lblGia = new Label();
            lblGia.Text = mon.DonGia.ToString("N0") + " đ / " + mon.DonViTinh;
            lblGia.Font = new Font("Times New Roman", 11, FontStyle.Bold);
            lblGia.ForeColor = Color.FromArgb(170, 105, 65);
            lblGia.Location = new Point(10, 85);
            lblGia.Size = new Size(165, 25);

            Button btnThem = new Button();
            btnThem.Text = "+ Thêm món";
            btnThem.Location = new Point(10, 118);
            btnThem.Size = new Size(160, 35);
            btnThem.BackColor = mauNau;
            btnThem.ForeColor = Color.White;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Times New Roman", 10, FontStyle.Bold);
            btnThem.Cursor = Cursors.Hand;

            btnThem.Click += (s, e) =>
            {
                ThemMonVaoGio(mon);
            };

            pnl.Controls.Add(lblTen);
            pnl.Controls.Add(lblMoTa);
            pnl.Controls.Add(lblGia);
            pnl.Controls.Add(btnThem);

            flpDanhSachMon.Controls.Add(pnl);
        }

        // =========================
        // THÊM MÓN VÀO GIỎ
        // =========================

        private void ThemMonVaoGio(MonItem mon)
        {
            if (gioHang.ContainsKey(mon.MaDoUong))
            {
                gioHang[mon.MaDoUong].SoLuong++;
            }
            else
            {
                GioHangItem item = new GioHangItem();

                item.MaDoUong = mon.MaDoUong;
                item.TenDoUong = mon.TenDoUong;
                item.DonGia = mon.DonGia;
                item.SoLuong = 1;

                gioHang.Add(mon.MaDoUong, item);
            }

            CapNhatGioHang();
        }

        // =========================
        // TẠO CÁC CỘT GIỎ HÀNG
        // =========================

        private void TaoCotGioHang()
        {
            dgvGioHang.Columns.Clear();

            dgvGioHang.Columns.Add("TenMon", "Tên món");
            dgvGioHang.Columns.Add("DonGia", "Đơn giá");
            dgvGioHang.Columns.Add("SoLuong", "SL");

            DataGridViewButtonColumn btnGiam =
                new DataGridViewButtonColumn();

            btnGiam.Name = "Giam";
            btnGiam.HeaderText = "";
            btnGiam.Text = "-";
            btnGiam.UseColumnTextForButtonValue = true;
            dgvGioHang.Columns.Add(btnGiam);

            DataGridViewButtonColumn btnTang =
                new DataGridViewButtonColumn();

            btnTang.Name = "Tang";
            btnTang.HeaderText = "";
            btnTang.Text = "+";
            btnTang.UseColumnTextForButtonValue = true;
            dgvGioHang.Columns.Add(btnTang);

            DataGridViewButtonColumn btnXoa =
                new DataGridViewButtonColumn();

            btnXoa.Name = "Xoa";
            btnXoa.HeaderText = "";
            btnXoa.Text = "Xóa";
            btnXoa.UseColumnTextForButtonValue = true;
            dgvGioHang.Columns.Add(btnXoa);

            dgvGioHang.Columns["TenMon"].FillWeight = 150;
            dgvGioHang.Columns["DonGia"].FillWeight = 90;
            dgvGioHang.Columns["SoLuong"].FillWeight = 45;
            dgvGioHang.Columns["Giam"].FillWeight = 35;
            dgvGioHang.Columns["Tang"].FillWeight = 35;
            dgvGioHang.Columns["Xoa"].FillWeight = 50;

            dgvGioHang.ReadOnly = true;
            dgvGioHang.RowTemplate.Height = 35;
            dgvGioHang.ColumnHeadersHeight = 35;
        }

        // =========================
        // HIỂN THỊ GIỎ HÀNG
        // =========================

        private void CapNhatGioHang()
        {
            dgvGioHang.Rows.Clear();

            decimal tongTien = 0;

            foreach (GioHangItem item in gioHang.Values)
            {
                int index = dgvGioHang.Rows.Add(
                    item.TenDoUong,
                    item.DonGia.ToString("N0"),
                    item.SoLuong,
                    "-",
                    "+",
                    "Xóa");

                dgvGioHang.Rows[index].Tag = item;

                tongTien += item.ThanhTien;
            }

            lblTongTien.Text = "Tổng tiền: " + tongTien.ToString("N0") + " đ";
        }

        // =========================
        // TĂNG, GIẢM, XÓA MÓN
        // =========================

        private void dgvGioHang_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            GioHangItem item =
                dgvGioHang.Rows[e.RowIndex].Tag as GioHangItem;

            if (item == null)
                return;

            string tenCot = dgvGioHang.Columns[e.ColumnIndex].Name;

            if (tenCot == "Tang")
            {
                item.SoLuong++;
            }
            else if (tenCot == "Giam")
            {
                item.SoLuong--;

                if (item.SoLuong <= 0)
                    gioHang.Remove(item.MaDoUong);
            }
            else if (tenCot == "Xoa")
            {
                gioHang.Remove(item.MaDoUong);
            }

            CapNhatGioHang();
        }

        // =========================
        // TÍNH TỔNG TIỀN
        // =========================

        private decimal TinhTongTien()
        {
            decimal tong = 0;

            foreach (GioHangItem item in gioHang.Values)
            {
                tong += item.ThanhTien;
            }

            return tong;
        }


        private void flpDanhSachMon_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvGioHang_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGuibep_Click(object sender, EventArgs e)
        {
      
            if (!PhanQuyen.CoQuyen(13, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền gửi bếp!");
                return;
            }

            BanItem ban = cboBan.SelectedItem as BanItem;

            if (ban == null)
            {
                MessageBox.Show("Vui lòng chọn bàn!");
                return;
            }

            if (gioHang.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một món!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Gửi bếp " + gioHang.Count + " món cho " + ban.TenBan +
                "?\nTổng tiền món mới: " + TinhTongTien().ToString("N0") + " đ",
                "Xác nhận gửi bếp",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq != DialogResult.Yes)
                return;

            try
            {
                int maPhieu = LuuGioHangVaoPhieu(ban);

                MessageBox.Show(
                    "Gửi bếp thành công!\nMã phiếu: " + maPhieu,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                gioHang.Clear();
                CapNhatGioHang();
                TaiDanhSachBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể gửi bếp!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Lưu giỏ hàng vào phiếu + chuyển bàn sang "Đang sử dụng" (1 transaction)
        private int LuuGioHangVaoPhieu(BanItem ban)
        {
            using (SqlConnection conn = TaoKetNoi())
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    int maPhieu;

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP 1 MaPhieu
                        FROM PhieuGoiMon
                        WHERE MaBan = @MaBan AND TrangThai = N'Chưa thanh toán'
                        ORDER BY MaPhieu DESC", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaBan", ban.MaBan);
                        object kq = cmd.ExecuteScalar();

                        if (kq == null || kq == DBNull.Value)
                        {
                            using (SqlCommand cmdTao = new SqlCommand(@"
                                INSERT INTO PhieuGoiMon (MaBan, NgayGoi, TongTien, TrangThai)
                                OUTPUT INSERTED.MaPhieu
                                VALUES (@MaBan, GETDATE(), 0, N'Chưa thanh toán')", conn, tran))
                            {
                                cmdTao.Parameters.AddWithValue("@MaBan", ban.MaBan);
                                maPhieu = Convert.ToInt32(cmdTao.ExecuteScalar());
                            }
                        }
                        else
                        {
                            maPhieu = Convert.ToInt32(kq);
                        }
                    }

                    foreach (GioHangItem item in gioHang.Values)
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO ChiTietMon (MaPhieu, MaDoUong, SoLuong, DonGia, ThanhTien)
                            VALUES (@MaPhieu, @MaDoUong, @SoLuong, @DonGia, @ThanhTien)", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);
                            cmd.Parameters.AddWithValue("@MaDoUong", item.MaDoUong);
                            cmd.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                            cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
                            cmd.Parameters.AddWithValue("@ThanhTien", item.ThanhTien);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
                        UPDATE PhieuGoiMon SET TongTien = TongTien + @TongTien
                        WHERE MaPhieu = @MaPhieu", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@TongTien", TinhTongTien());
                        cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Ban SET TrangThai = N'Đang sử dụng' WHERE MaBan = @MaBan", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaBan", ban.MaBan);
                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    return maPhieu;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
        

        
        private void ApDungQuyen()
        {
            btnGuibep.Enabled = PhanQuyen.CoQuyen(13, PhanQuyen.XACNHAN);
            btnTamtinh.Enabled = PhanQuyen.CoQuyen(13, PhanQuyen.XEM);
            btnThanhtoan.Enabled = PhanQuyen.CoQuyen(13, PhanQuyen.XACNHAN);
        }

        private void FrmQLBan_Load(object sender, EventArgs e)
        {
            ApDungQuyen();
        }
        private int maBan;
        private string tenBan;

        public FrmGoimon(int maBan, string tenBan) : this()
        {
            this.maBan = maBan;
            this.tenBan = tenBan;
            this.Text = "Gọi món - " + tenBan;

        }

        private void btnThanhtoan_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(13, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền thanh toán!");
                return;
            }

            BanItem ban = cboBan.SelectedItem as BanItem;

            if (ban == null)
            {
                MessageBox.Show("Vui lòng chọn bàn!");
                return;
            }

            // Món còn trong giỏ thì lưu vào hóa đơn của bàn trước
            if (gioHang.Count > 0)
            {
                List<MonGoi> ds = new List<MonGoi>();
                foreach (GioHangItem item in gioHang.Values)
                {
                    MonGoi m = new MonGoi();
                    m.MaDoUong = item.MaDoUong;
                    m.SoLuong = item.SoLuong;
                    ds.Add(m);
                }

                int maNV = 1;   // TẠM: thay bằng mã nhân viên đang đăng nhập
                string loi = NghiepVu.GuiBep(ban.MaBan, maNV, ds);

                if (loi != null)
                {
                    MessageBox.Show(loi, "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                gioHang.Clear();
                CapNhatGioHang();
            }

            string maHoaDon = NghiepVu.LayHoaDonMo(ban.MaBan);

            if (maHoaDon == null)
            {
                MessageBox.Show("Bàn này chưa có món nào để thanh toán!");
                return;
            }

            FrmThanhToan frm = new FrmThanhToan(maHoaDon);
            DialogResult kq = frm.ShowDialog(this);

            TaiDanhSachBan();

            if (kq == DialogResult.OK)
                this.Close();   // thanh toán xong thì đóng form gọi món
        }
    }
}
