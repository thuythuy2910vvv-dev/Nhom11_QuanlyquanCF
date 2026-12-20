
using Nhom11_QuanlyquanCF.Class;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF._Form.Quanlyhoadon
{
    public partial class FrmHoaDon : Form
    {
        public FrmHoaDon()
        {
            InitializeComponent();

            mskNgaylap.Mask = "00/00/0000";

            txtMahoadon.ReadOnly = false;
            txtSoban.ReadOnly = true;
            txttenthungân.ReadOnly = true;
            mskNgaylap.ReadOnly = true;
            txtTongtien.ReadOnly = true;

            cboTrangthai.Items.Clear();
            cboTrangthai.Items.Add("ChuaThanhToan");
            cboTrangthai.Items.Add("DaThanhToan");
            cboTrangthai.Items.Add("DaHuy");

            cboTrangthai.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboTrangthai.Enabled = false;

            dgvChitiethoadon.ReadOnly = true;
            dgvChitiethoadon.AllowUserToAddRows = false;

            dgvChitiethoadon.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvChitiethoadon.MultiSelect = false;

            LoadDanhSachHoaDon();
        }
        private string HienThiThongTinHoaDon(string maHoaDon)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT hd.MaHoaDon, b.TenBan, nv.Hoten AS ThuNgan, hd.NgayLap,
                   hd.TongThanhToan, hd.TrangThai
            FROM HoaDon hd
            INNER JOIN Ban b
                ON hd.MaBan = b.MaBan
            INNER JOIN NhanVien nv
                ON hd.MaNhanVien = nv.MaNhanVien
            WHERE hd.MaHoaDon = @MaHoaDon";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(
                        "@MaHoaDon", SqlDbType.NVarChar, 10
                    ).Value = maHoaDon;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtMahoadon.Text = reader["MaHoaDon"].ToString();
                            txtSoban.Text = reader["TenBan"].ToString();
                            txttenthungân.Text = reader["ThuNgan"].ToString();
                            mskNgaylap.Text = Convert.ToDateTime(reader["NgayLap"])
                            .ToString("dd'/'MM'/'yyyy");
                            txtTongtien.Text = Convert.ToDecimal(
                            reader["TongThanhToan"]
                            ).ToString("N0",
                            new System.Globalization.CultureInfo("vi-VN"));

                            string trangThai = reader["TrangThai"].ToString();

                            cboTrangthai.Text = trangThai;
                            return trangThai;
                        }
                    }
                }
            }

            txtSoban.Clear();
            txttenthungân.Clear();
            mskNgaylap.Clear();
            txtTongtien.Clear();
            cboTrangthai.SelectedIndex = -1;
            cboTrangthai.Text = "";

            return null;
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(4, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền xóa hóa đơn!");
                return;
            }
            string maHoaDon = txtMahoadon.Text.Trim();

            if (string.IsNullOrWhiteSpace(maHoaDon))
            {
                MessageBox.Show(
                    "Vui lòng chọn hóa đơn cần hủy!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string trangThai;
            try
            {
                trangThai = HienThiThongTinHoaDon(maHoaDon);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải hóa đơn: " + ex.Message);
                return;
            }

            if (trangThai == null)
            {
                MessageBox.Show("Không tìm thấy hóa đơn!");
                return;
            }

            if (trangThai == "DaThanhToan")
            {
                MessageBox.Show("Hóa đơn đã thanh toán, không thể hủy!");
                return;
            }
            if (trangThai == "DaHuy")
            {
                MessageBox.Show("Hóa đơn này đã được hủy trước đó!");
                return;
            }

            // Kiểm tra trạng thái hợp lệ
            if (trangThai != "ChuaThanhToan")
            {
                MessageBox.Show("Trạng thái hóa đơn không hợp lệ!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn hủy hóa đơn " + maHoaDon + " không?",
                "Xác nhận hủy hóa đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }
            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                SET XACT_ABORT ON;

                BEGIN TRY
                    BEGIN TRANSACTION;

                    DECLARE @TrangThai NVARCHAR(30);
                    DECLARE @MaBan INT;

                    -- Kiểm tra hóa đơn
                    SELECT @TrangThai = TrangThai,
                           @MaBan = MaBan
                    FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaHoaDon = @MaHoaDon;

                    -- Hóa đơn không tồn tại
                    IF @TrangThai IS NULL
                        THROW 50001, N'Hóa đơn không tồn tại!', 1;

                    -- Hóa đơn đã thanh toán
                    IF @TrangThai = N'DaThanhToan'
                        THROW 50002, N'Hóa đơn đã thanh toán, không thể hủy!', 1;

                    -- Hóa đơn đã hủy
                    IF @TrangThai = N'DaHuy'
                        THROW 50003, N'Hóa đơn này đã được hủy trước đó!', 1;

                    -- Kiểm tra trạng thái hợp lệ
                    IF @TrangThai <> N'ChuaThanhToan'
                        THROW 50004, N'Trạng thái hóa đơn không hợp lệ!', 1;

                    -- Kiểm tra giao dịch thanh toán
                    IF EXISTS (
                        SELECT 1
                        FROM dbo.ThanhToan WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaHoaDon = @MaHoaDon
                        AND TrangThai = N'ThanhCong'
                    )
                        THROW 50005, N'Hóa đơn đã có giao dịch thanh toán!', 1;

                    -- Cập nhật trạng thái hóa đơn
                    UPDATE dbo.HoaDon
                    SET TrangThai = N'DaHuy',
                        GhiChu = @LyDoHuy
                    WHERE MaHoaDon = @MaHoaDon
                    AND TrangThai = N'ChuaThanhToan';

                    -- Kiểm tra cập nhật thành công
                    IF @@ROWCOUNT = 0
                        THROW 50006, N'Hủy hóa đơn thất bại!', 1;

                    -- Cập nhật trạng thái bàn nếu không
                    -- còn hóa đơn chưa thanh toán
                    UPDATE dbo.Ban
                    SET TrangThai = N'Trống'
                    WHERE MaBan = @MaBan
                    AND TrangThai = N'Đang sử dụng'
                    AND NOT EXISTS (
                        SELECT 1
                        FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaBan = @MaBan
                        AND TrangThai = N'ChuaThanhToan'
                    );

                    COMMIT TRANSACTION;
                END TRY

                BEGIN CATCH
                    IF @@TRANCOUNT > 0
                        ROLLBACK TRANSACTION;

                    THROW;
                END CATCH;";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaHoaDon", SqlDbType.NVarChar, 10
                        ).Value = maHoaDon;

                        cmd.Parameters.Add("@LyDoHuy", SqlDbType.NVarChar, 255
                        ).Value = "Hủy theo yêu cầu của khách hàng";
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Không thể hủy hóa đơn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            try
            {
                LoadDanhSachHoaDon();
                cboTrangthai.Text = "DaHuy";
                HienThiThongTinHoaDon(maHoaDon);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Đã hủy hóa đơn nhưng chưa tải lại được dữ liệu: "
                    + ex.Message);
                return;
            }

            MessageBox.Show(
                "Hủy hóa đơn thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        private void LoadDanhSachHoaDon()
        {
            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                SELECT hd.MaHoaDon, b.TenBan, nv.Hoten AS ThuNgan, hd.NgayLap,
                       hd.TongThanhToan, hd.TrangThai
                FROM HoaDon hd
                INNER JOIN Ban b
                    ON hd.MaBan = b.MaBan
                INNER JOIN NhanVien nv
                    ON hd.MaNhanVien = nv.MaNhanVien
                ORDER BY hd.NgayLap DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvChitiethoadon.AutoGenerateColumns = true;
                    dgvChitiethoadon.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải hóa đơn: " + ex.Message);
            }
        }
        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvChitiethoadon.Rows[e.RowIndex];

            txtMahoadon.Text =
                row.Cells["MaHoaDon"].Value.ToString();
            txtSoban.Text =
                row.Cells["TenBan"].Value.ToString();
            txttenthungân.Text =
                row.Cells["ThuNgan"].Value.ToString();
            mskNgaylap.Text =
            Convert.ToDateTime(row.Cells["NgayLap"].Value)
                .ToString("dd/MM/yyyy");
            txtTongtien.Text =
                Convert.ToDecimal(
                    row.Cells["TongThanhToan"].Value
                ).ToString("N0");
            cboTrangthai.Text =
                row.Cells["TrangThai"].Value.ToString();
        }
        private void btnTimkiem_Click_1(object sender, EventArgs e)
        {

            string maHoaDon = txtTimkiem.Text.Trim();
            txtMahoadon.Clear();
            txtSoban.Clear();
            txttenthungân.Clear();
            mskNgaylap.Clear();
            txtTongtien.Clear();
            cboTrangthai.SelectedIndex = -1;
            cboTrangthai.Text = "";

            if (string.IsNullOrWhiteSpace(maHoaDon))
            {
                MessageBox.Show("Vui lòng nhập mã hóa đơn!");
                txtTimkiem.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                SELECT hd.MaHoaDon, b.TenBan, nv.Hoten AS ThuNgan, hd.NgayLap,
                       hd.TongThanhToan, hd.TrangThai
                FROM HoaDon hd
                JOIN Ban b ON hd.MaBan = b.MaBan
                JOIN NhanVien nv
                    ON hd.MaNhanVien = nv.MaNhanVien
                WHERE hd.MaHoaDon = @MaHoaDon";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@MaHoaDon", maHoaDon);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvChitiethoadon.DataSource = dt;
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy hóa đơn!");
                        return;
                    }
                    DataRow row = dt.Rows[0];

                    txtMahoadon.Text = row["MaHoaDon"].ToString();
                    txtSoban.Text = row["TenBan"].ToString();
                    txttenthungân.Text = row["ThuNgan"].ToString();
                    mskNgaylap.Text = Convert.ToDateTime(row["NgayLap"])
                    .ToString("dd'/'MM'/'yyyy");

                    txtTongtien.Text = Convert.ToDecimal(row["TongThanhToan"])
                    .ToString("N0", new System.Globalization.CultureInfo("vi-VN"));
                    cboTrangthai.Text = row["TrangThai"].ToString();

                    dgvChitiethoadon.ClearSelection();
                    dgvChitiethoadon.Rows[0].Selected = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }
        private void btnLammoi_Click(object sender, EventArgs e)
        {
            txtMahoadon.Clear();
            txtSoban.Clear();
            txttenthungân.Clear();
            mskNgaylap.Clear();
            txtTongtien.Clear();
            txtTimkiem.Clear();

            cboTrangthai.SelectedIndex = -1;
            LoadDanhSachHoaDon();
            dgvChitiethoadon.ClearSelection();
            txtMahoadon.Focus();
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            string maHoaDon = txtMahoadon.Text.Trim();

            CultureInfo vi = new CultureInfo("vi-VN");

            // Kiểm tra mã hóa đơn
            if (string.IsNullOrWhiteSpace(maHoaDon))
            {
                MessageBox.Show("Vui lòng nhập hoặc chọn hóa đơn cần in!");
                return;
            }

            if (maHoaDon.Length > 10)
            {
                MessageBox.Show("Mã hóa đơn không hợp lệ!");
                return;
            }
            try
            {
                DataTable dt = new DataTable();

                // Kết nối cơ sở dữ liệu dùng chung
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                SELECT hd.MaHoaDon,
                       b.TenBan,
                       nv.Hoten AS ThuNgan,
                       hd.NgayLap,
                       hd.TrangThai,
                       hd.TongTienHang,
                       hd.GiamGia,
                       hd.TongThanhToan,
                       ct.TenDoUong,
                       ct.SoLuong,
                       ct.DonGia,
                       ct.ThanhTien

                FROM dbo.HoaDon hd

                INNER JOIN dbo.Ban b
                    ON hd.MaBan = b.MaBan

                INNER JOIN dbo.NhanVien nv
                    ON hd.MaNhanVien = nv.MaNhanVien

                LEFT JOIN dbo.ChiTietHoaDon ct
                    ON hd.MaHoaDon = ct.MaHoaDon

                WHERE hd.MaHoaDon = @MaHoaDon

                ORDER BY ct.MaDoUong, ct.MaCTHD";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add(
                            "@MaHoaDon", SqlDbType.NVarChar, 10
                        ).Value = maHoaDon;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                // Kiểm tra hóa đơn tồn tại
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn!");
                    return;
                }

                DataRow hd = dt.Rows[0];

                string trangThai = hd["TrangThai"].ToString();

                // Kiểm tra trạng thái hóa đơn
                if (trangThai == "DaHuy")
                {
                    MessageBox.Show("Hóa đơn đã hủy, không thể in!");
                    return;
                }

                if (trangThai != "DaThanhToan" &&
                    trangThai != "ChuaThanhToan")
                {
                    MessageBox.Show("Trạng thái hóa đơn không hợp lệ!");
                    return;
                }

                // Kiểm tra chi tiết hóa đơn
                if (hd.IsNull("TenDoUong"))
                {
                    MessageBox.Show("Hóa đơn chưa có đồ uống!");
                    return;
                }

                // Tạo nội dung hóa đơn
                List<string> noiDung = new List<string>();

                noiDung.Add("QUÁN CÀ PHÊ - NHÓM 11");

                if (trangThai == "DaThanhToan")
                {
                    noiDung.Add("HÓA ĐƠN THANH TOÁN");
                }
                else
                {
                    noiDung.Add("HÓA ĐƠN TẠM TÍNH");
                }

                noiDung.Add("----------------------------------------");

                noiDung.Add("Mã hóa đơn: " + hd["MaHoaDon"]);

                noiDung.Add("Số bàn: " + hd["TenBan"]);

                noiDung.Add("Thu ngân: " + hd["ThuNgan"]);

                noiDung.Add("Ngày lập: " +
                    Convert.ToDateTime(hd["NgayLap"])
                        .ToString("dd/MM/yyyy HH:mm"));

                noiDung.Add("----------------------------------------");

                noiDung.Add("CHI TIẾT ĐỒ UỐNG");

                decimal tongTienHang = 0;

                // Duyệt từng đồ uống trong hóa đơn
                foreach (DataRow row in dt.Rows)
                {
                    string tenDoUong = row["TenDoUong"].ToString();

                    int soLuong = Convert.ToInt32(row["SoLuong"]);

                    decimal donGia = Convert.ToDecimal(row["DonGia"]);

                    if (soLuong <= 0 || donGia < 0)
                    {
                        MessageBox.Show("Chi tiết hóa đơn không hợp lệ!");
                        return;
                    }

                    decimal thanhTien;
                    if (trangThai == "DaThanhToan")
                    {
                        thanhTien = Convert.ToDecimal(row["ThanhTien"]);
                    }
                    else
                    {
                        thanhTien = soLuong * donGia;
                    }

                    tongTienHang += thanhTien;

                    noiDung.Add(tenDoUong);

                    noiDung.Add(
                        "    " + soLuong + " x " +
                        donGia.ToString("N0", vi) +
                        " = " +
                        thanhTien.ToString("N0", vi) + " VNĐ");
                }

                // 6. Tính tổng thanh toán
                decimal giamGia = Convert.ToDecimal(hd["GiamGia"]);

                decimal tongThanhToan;

                if (trangThai == "DaThanhToan")
                {
                    // Lấy số tiền đã lưu trong database
                    tongTienHang = Convert.ToDecimal(hd["TongTienHang"]);

                    tongThanhToan = Convert.ToDecimal(hd["TongThanhToan"]);
                }
                else
                {
                    // Tính lại tiền đối với hóa đơn chưa thanh toán
                    if (giamGia < 0 || giamGia > tongTienHang)
                    {
                        MessageBox.Show("Giảm giá không hợp lệ!");
                        return;
                    }

                    tongThanhToan = tongTienHang - giamGia;
                }

                noiDung.Add("----------------------------------------");

                noiDung.Add("Tổng tiền hàng: " +
                    tongTienHang.ToString("N0", vi) + " VNĐ");

                noiDung.Add("Giảm giá: " +
                    giamGia.ToString("N0", vi) + " VNĐ");

                noiDung.Add("TỔNG THANH TOÁN: " +
                    tongThanhToan.ToString("N0", vi) + " VNĐ");

                noiDung.Add("Trạng thái: " +
                    (trangThai == "DaThanhToan"
                        ? "Đã thanh toán"
                        : "Chưa thanh toán"));

                noiDung.Add("----------------------------------------");

                noiDung.Add("Cảm ơn quý khách!");
                noiDung.Add("Hẹn gặp lại!");

                // Khởi tạo tài liệu in
                int dongHienTai = 0;

                using (PrintDocument pd = new PrintDocument())

                using (Font fontChu = new Font("Arial", 12))

                using (Font fontDam =
                    new Font("Arial", 14, FontStyle.Bold))

                using (PrintPreviewDialog preview =
                    new PrintPreviewDialog())
                {
                    // Kiểm tra máy in
                    if (!pd.PrinterSettings.IsValid)
                    {
                        MessageBox.Show("Không tìm thấy máy in hợp lệ!");
                        return;
                    }

                    pd.DocumentName = "HoaDon_" + maHoaDon;

                    pd.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);

                    // Đặt lại vị trí khi bắt đầu in
                    pd.BeginPrint += (s, ev) =>
                    {
                        dongHienTai = 0;
                    };
                    // Vẽ nội dung lên trang in
                    pd.PrintPage += (s, ev) =>
                    {
                        float x = ev.MarginBounds.Left;
                        float y = ev.MarginBounds.Top;
                        float rong = ev.MarginBounds.Width;

                        while (dongHienTai < noiDung.Count)
                        {
                            string dong = noiDung[dongHienTai];
                            Font font = fontChu;

                            if (dongHienTai < 2 ||
                                dong.StartsWith("TỔNG THANH TOÁN"))
                            {
                                font = fontDam;
                            }

                            float cao = ev.Graphics.MeasureString(
                                dong, font, (int)rong).Height + 8;

                            // Chuyển trang nếu hết chỗ
                            if (y + cao > ev.MarginBounds.Bottom)
                            {
                                if (y == ev.MarginBounds.Top)
                                {
                                    throw new Exception(
                                        "Khổ giấy không đủ để in!");
                                }

                                ev.HasMorePages = true;
                                return;
                            }

                            ev.Graphics.DrawString(dong, font, Brushes.Black,
                               new RectangleF(x, y, rong, cao));

                            y += cao;
                            dongHienTai++;
                        }

                        ev.HasMorePages = false;
                    };

                    // Hiển thị bản xem trước hóa đơn
                    preview.Document = pd;

                    preview.Width = 1000;
                    preview.Height = 750;

                    preview.StartPosition =
                        FormStartPosition.CenterScreen;

                    preview.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi in hóa đơn: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void ApDungQuyen()
        {
            btnThem.Enabled = PhanQuyen.CoQuyen(4, PhanQuyen.THEM);
            btnLuu.Enabled = PhanQuyen.CoQuyen(4, PhanQuyen.SUA);
            btnHuy.Enabled = PhanQuyen.CoQuyen(4, PhanQuyen.XOA);
        }

        private void FrmQLBan_Load(object sender, EventArgs e)
        {
            ApDungQuyen();
        }
    

    }
    }



