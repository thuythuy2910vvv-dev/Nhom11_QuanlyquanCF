using Nhom11_QuanlyquanCF.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF._Form.Quanlyhoadon
{
    public partial class FrmThanhToan : Form
    {
        public FrmThanhToan()
        {
            InitializeComponent();
        }
        private string maHoaDonDaTinh = "";
        private bool tuDong = false;
        private void btnTinhtongtien_Click(object sender, EventArgs e)
        {
            maHoaDonDaTinh = "";
            string maHoaDon = txtMahoadon.Text.Trim();

            txtSoban.Clear();
            txttenthungân.Clear();
            mskNgaylap.Clear();
            txtTongthanhtoan.Clear();
            cboTrangthai.SelectedIndex = -1;
            dgvChitietthanhtoan.DataSource = null;

            // Kiểm tra mã hóa đơn
            if (maHoaDon == "")
            {
                MessageBox.Show("Vui lòng nhập mã hóa đơn!");
                txtMahoadon.Focus();
                return;
            }
            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sqlHD = @"
                SELECT hd.MaHoaDon,b.TenBan, nv.Hoten AS ThuNgan, hd.NgayLap, hd.GiamGia, hd.TongThanhToan, hd.TrangThai
                FROM HoaDon hd JOIN Ban b ON hd.MaBan = b.MaBan
                JOIN NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                WHERE hd.MaHoaDon = @MaHoaDon";

                    DataTable dtHD = new DataTable();

                    using (SqlCommand cmd = new SqlCommand(sqlHD, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@MaHoaDon", maHoaDon);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dtHD);
                    }

                    if (dtHD.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy hóa đơn!");
                        return;
                    }

                    DataRow hd = dtHD.Rows[0];

                    string trangThai = hd["TrangThai"].ToString();

                    if (trangThai == "DaHuy")
                    {
                        MessageBox.Show("Hóa đơn đã bị hủy!");
                        return;
                    }

                    if (trangThai != "ChuaThanhToan" &&
                        trangThai != "DaThanhToan")
                    {
                        MessageBox.Show("Trạng thái không hợp lệ!");
                        return;
                    }

            // 3. Lấy chi tiết hóa đơn
            string sqlCT = @"
            SELECT MaDoUong, TenDoUong, SoLuong, DonGia
            FROM ChiTietHoaDon WHERE MaHoaDon = @MaHoaDon";

            DataTable dtCT = new DataTable();

            using (SqlCommand cmd = new SqlCommand(sqlCT, conn))
                {
                    cmd.Parameters.AddWithValue(
                    "@MaHoaDon", maHoaDon);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dtCT);
                }

                if (dtCT.Rows.Count == 0)
                {
                    MessageBox.Show("Hóa đơn chưa có đồ uống!");
                    return;
                }

                dtCT.Columns.Add("ThanhTien", typeof(decimal));

                decimal tongTien = 0;

                //Tính tổng tiền các đồ uống
                foreach (DataRow row in dtCT.Rows)
                {
                    int soLuong =
                    Convert.ToInt32(row["SoLuong"]);

                    decimal donGia =
                    Convert.ToDecimal(row["DonGia"]);

                if (soLuong <= 0 || donGia < 0)
                {
                    MessageBox.Show("Chi tiết hóa đơn không hợp lệ!");
                    return;
                }

                    decimal thanhTien = soLuong * donGia;

                    row["ThanhTien"] = thanhTien;

                    tongTien += thanhTien;
                }

                decimal giamGia =Convert.ToDecimal(hd["GiamGia"]);

                if (giamGia < 0 || giamGia > tongTien)
                {
                 MessageBox.Show("Giảm giá không hợp lệ!");
                 return;
                }

                decimal tongThanhToan;

                    if (trangThai == "DaThanhToan")
                    {
                        tongThanhToan = Convert.ToDecimal(hd["TongThanhToan"]);
                    }
                    else
                    {
                        tongThanhToan = tongTien - giamGia;
                    }

                    txtSoban.Text = hd["TenBan"].ToString();

                    txttenthungân.Text = hd["ThuNgan"].ToString();

                    mskNgaylap.Text =Convert.ToDateTime(hd["NgayLap"])
                    .ToString("dd'/'MM'/'yyyy");

                    if (trangThai == "DaThanhToan")
                    {
                        cboTrangthai.Text = "Đã thanh toán";
                    }
                    else
                    {
                        cboTrangthai.Text = "Chưa thanh toán";
                    }

                    txtTongthanhtoan.Text =
                        tongThanhToan.ToString("N0", new CultureInfo("vi-VN"));

                    dgvChitietthanhtoan.AutoGenerateColumns = true;
                    dgvChitietthanhtoan.DataSource = dtCT;

                    dgvChitietthanhtoan.ReadOnly = true;
                    dgvChitietthanhtoan.AllowUserToAddRows = false;

                    dgvChitietthanhtoan.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;

                    if (trangThai == "DaThanhToan")
                    {
                        maHoaDonDaTinh = "";

                        MessageBox.Show("Hóa đơn đã thanh toán!\n" + "Bạn có thể xem lại chi tiết hóa đơn.");
                    }
                    else
                    {
                        maHoaDonDaTinh = maHoaDon;
                        if(!tuDong)
                            MessageBox.Show("Tính tổng tiền thành công!\n" +"Tổng thanh toán: " +
                            txtTongthanhtoan.Text + " VNĐ");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tính tổng tiền: " + ex.Message);
            }
        }
        private void btnXacnhan_Click(object sender, EventArgs e)
        {
            string maHoaDon = txtMahoadon.Text.Trim();
            string phuongThuc = cboPhuongthuc.Text.Trim();

            CultureInfo vi = new CultureInfo("vi-VN");
            decimal tongTien;

            if (cboTrangthai.Text == "Đã thanh toán")
            {
                MessageBox.Show("Hóa đơn này đã thanh toán, không thể thanh toán lại!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(maHoaDon))
            {
                MessageBox.Show("Vui lòng nhập mã hóa đơn!");
                return;
            }

            if (!string.Equals(maHoaDon, maHoaDonDaTinh,
                StringComparison.OrdinalIgnoreCase)
                || !decimal.TryParse(txtTongthanhtoan.Text,
                    NumberStyles.Number, vi, out tongTien))
            {
                MessageBox.Show("Vui lòng tính tổng tiền trước!");
                return;
            }

            if (phuongThuc != "Tiền mặt" &&
                phuongThuc != "Chuyển khoản")
            {
                MessageBox.Show(
                    "Vui lòng chọn phương thức thanh toán!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Mã hóa đơn: " + maHoaDon +
                "\nTổng tiền: " + tongTien.ToString("N0", vi) +
                " VNĐ" +
                "\nPhương thức: " + phuongThuc +
                "\nBạn xác nhận đã nhận đủ tiền chưa?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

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
                    DECLARE @GiamGia DECIMAL(18,2);
                    DECLARE @TongTienHang DECIMAL(18,2);
                    DECLARE @TongThanhToan DECIMAL(18,2);

                    -- Kiểm tra hóa đơn
                    SELECT @TrangThai = TrangThai,
                           @MaBan = MaBan,
                           @GiamGia = GiamGia
                    FROM HoaDon WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaHoaDon = @MaHoaDon;

                    IF @TrangThai IS NULL
                        THROW 50001,
                        N'Hóa đơn không tồn tại!', 1;

                    IF @TrangThai = N'DaThanhToan'
                        THROW 50002,
                        N'Hóa đơn đã thanh toán!', 1;

                    IF @TrangThai = N'DaHuy'
                        THROW 50003,
                        N'Hóa đơn đã bị hủy!', 1;

                    IF @TrangThai <> N'ChuaThanhToan'
                        THROW 50004,
                        N'Trạng thái không hợp lệ!', 1;

                    -- Kiểm tra thanh toán trùng
                    IF EXISTS (
                        SELECT 1
                        FROM ThanhToan WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaHoaDon = @MaHoaDon
                    )
                        THROW 50005,
                        N'Hóa đơn đã có giao dịch thanh toán!', 1;

                    -- Kiểm tra chi tiết hóa đơn
                    IF EXISTS (
                        SELECT 1
                        FROM ChiTietHoaDon WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaHoaDon = @MaHoaDon
                        AND (SoLuong <= 0 OR DonGia < 0)
                    )
                        THROW 50006,
                        N'Chi tiết hóa đơn không hợp lệ!', 1;

                    -- Tính lại tổng tiền
                    SELECT @TongTienHang = SUM(SoLuong * DonGia)
                    FROM ChiTietHoaDon WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaHoaDon = @MaHoaDon;

                    IF @TongTienHang IS NULL
                        THROW 50007,
                        N'Hóa đơn chưa có đồ uống!', 1;

                    IF @GiamGia < 0
                       OR @GiamGia > @TongTienHang
                        THROW 50008,
                        N'Giảm giá không hợp lệ!', 1;

                    SET @TongThanhToan =
                        @TongTienHang - @GiamGia;

                    IF @TongThanhToan <> @TongTien
                        THROW 50009,
                        N'Tổng tiền đã thay đổi. Hãy tính lại!', 1;

                    -- Cập nhật thành tiền từng món
                    UPDATE ChiTietHoaDon
                    SET ThanhTien = SoLuong * DonGia
                    WHERE MaHoaDon = @MaHoaDon;

                    -- Thêm dữ liệu thanh toán
                    INSERT INTO ThanhToan
                    (
                        MaThanhToan, MaHoaDon, PhuongThuc, SoTien, TienKhachDua,
                        TienThua, NgayThanhToan,TrangThai, MaGiaoDich
                    )
                    VALUES
                    (
                        @MaThanhToan, @MaHoaDon, @PhuongThuc, @TongThanhToan,
                        NULL, NULL, GETDATE(), N'ThanhCong', NULL
                    );

                    -- Cập nhật trạng thái hóa đơn
                    UPDATE HoaDon
                    SET TrangThai = N'DaThanhToan',
                        TongTienHang = @TongTienHang,
                        TongThanhToan = @TongThanhToan
                    WHERE MaHoaDon = @MaHoaDon
                    AND TrangThai = N'ChuaThanhToan';

                    IF @@ROWCOUNT <> 1
                        THROW 50010,
                        N'Cập nhật hóa đơn thất bại!', 1;

                    -- Cập nhật trạng thái bàn
                    UPDATE Ban
                    SET TrangThai = N'Trống'
                    WHERE MaBan = @MaBan
                    AND TrangThai = N'Đang sử dụng'
                    AND NOT EXISTS (
                        SELECT 1
                        FROM HoaDon WITH (UPDLOCK, HOLDLOCK)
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
                        cmd.Parameters.AddWithValue("@MaThanhToan", "TT" + Guid.NewGuid().ToString("N"));
                        cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                        cmd.Parameters.AddWithValue("@PhuongThuc", phuongThuc);
                        SqlParameter p = cmd.Parameters.Add("@TongTien", SqlDbType.Decimal);
                        p.Precision = 18;
                        p.Scale = 2;
                        p.Value = tongTien;

                        cmd.ExecuteNonQuery();
                    }
                }

                cboTrangthai.Text = "Đã thanh toán";

                maHoaDonDaTinh = "";

                MessageBox.Show("Thanh toán thành công!" + "\nMã hóa đơn: " + maHoaDon +
                    "\nTổng tiền: " + tongTien.ToString("N0", vi) + " VNĐ", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnIn_Click(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (!string.IsNullOrEmpty(maHoaDonTuGoiMon))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
        private void btnLammoi_Click(object sender, EventArgs e)
        {
            
            txtMahoadon.Clear();
            txtSoban.Clear();
            txttenthungân.Clear();
            mskNgaylap.Clear();
            txtTongthanhtoan.Clear();

            cboTrangthai.SelectedIndex = -1;
            cboPhuongthuc.SelectedIndex = -1;
            dgvChitietthanhtoan.DataSource = null;
            maHoaDonDaTinh = "";
            txtMahoadon.Focus();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            string maHoaDon = txtMahoadon.Text.Trim();

            CultureInfo vi = new CultureInfo("vi-VN");

            //Kiểm tra mã hóa đơn
            if (string.IsNullOrWhiteSpace(maHoaDon))
            {
                MessageBox.Show("Vui lòng nhập mã hóa đơn cần in!");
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
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                SELECT hd.MaHoaDon,
                       b.TenBan,
                       nv.Hoten AS ThuNgan,
                       hd.NgayLap,
                       hd.TongTienHang,
                       hd.GiamGia,
                       hd.TongThanhToan,
                       tt.PhuongThuc,
                       tt.NgayThanhToan,
                       tt.SoTien,
                       ct.TenDoUong,
                       ct.SoLuong,
                       ct.DonGia,
                       ct.ThanhTien

                FROM dbo.HoaDon hd

                INNER JOIN dbo.Ban b
                    ON hd.MaBan = b.MaBan

                INNER JOIN dbo.NhanVien nv
                    ON hd.MaNhanVien = nv.MaNhanVien

                INNER JOIN dbo.ChiTietHoaDon ct
                    ON hd.MaHoaDon = ct.MaHoaDon
                   AND ct.TrangThaiCheBien <> N'DaHuy'
                CROSS APPLY
                (
                    SELECT TOP 1
                           PhuongThuc,
                           NgayThanhToan,
                           SoTien

                    FROM dbo.ThanhToan

                    WHERE MaHoaDon = hd.MaHoaDon
                    AND TrangThai = N'ThanhCong'

                    ORDER BY NgayThanhToan DESC,
                             MaThanhToan DESC
                ) tt

                WHERE hd.MaHoaDon = @MaHoaDon
                AND hd.TrangThai = N'DaThanhToan'

                ORDER BY ct.MaDoUong, ct.MaCTHD";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaHoaDon", SqlDbType.NVarChar, 10
                        ).Value = maHoaDon;
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                // Kiểm tra hóa đơn đã thanh toán
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Hóa đơn không tồn tại hoặc chưa thanh toán hợp lệ!");
                    return;
                }

                DataRow hd = dt.Rows[0];

                decimal tongTienHang = Convert.ToDecimal(hd["TongTienHang"]);
                decimal giamGia = Convert.ToDecimal(hd["GiamGia"]);
                decimal tongThanhToan = Convert.ToDecimal(hd["TongThanhToan"]);
                decimal soTien = Convert.ToDecimal(hd["SoTien"]);

                // Kiểm tra số tiền thanh toán
                if (soTien != tongThanhToan)
                {
                    MessageBox.Show("Số tiền giao dịch không khớp với hóa đơn!");
                    return;
                }

                // Tạo nội dung hóa đơn
                List<string> noiDung = new List<string>();

                noiDung.Add("QUÁN CÀ PHÊ - NHÓM 11");

                noiDung.Add("HÓA ĐƠN THANH TOÁN");

                noiDung.Add("----------------------------------------");

                noiDung.Add("Mã hóa đơn: " + hd["MaHoaDon"]);

                noiDung.Add("Số bàn: " + hd["TenBan"]);

                noiDung.Add("Thu ngân: " + hd["ThuNgan"]);

                noiDung.Add("Ngày lập: " +
                    Convert.ToDateTime(hd["NgayLap"])
                        .ToString("dd/MM/yyyy HH:mm"));

                noiDung.Add("Ngày thanh toán: " +
                    Convert.ToDateTime(hd["NgayThanhToan"])
                        .ToString("dd/MM/yyyy HH:mm"));

                noiDung.Add("Phương thức: " + hd["PhuongThuc"]);

                noiDung.Add("----------------------------------------");

                noiDung.Add("CHI TIẾT ĐỒ UỐNG");

                // 5. Duyệt danh sách đồ uống
                foreach (DataRow row in dt.Rows)
                {
                    string tenDoUong = row["TenDoUong"].ToString();

                    int soLuong = Convert.ToInt32(row["SoLuong"]);

                    decimal donGia =
                        Convert.ToDecimal(row["DonGia"]);

                    decimal thanhTien =
                        Convert.ToDecimal(row["ThanhTien"]);

                    noiDung.Add(tenDoUong);

                    noiDung.Add(
                        "    " + soLuong + " x " +
                        donGia.ToString("N0", vi) +
                        " = " +
                        thanhTien.ToString("N0", vi) + " VNĐ");
                }

                noiDung.Add("----------------------------------------");

                // Hiển thị tổng tiền
                noiDung.Add("Tổng tiền hàng: " + tongTienHang.ToString("N0", vi) + " VNĐ");
                noiDung.Add("Giảm giá: " + giamGia.ToString("N0", vi) + " VNĐ");
                noiDung.Add("TỔNG THANH TOÁN: " + tongThanhToan.ToString("N0", vi) + " VNĐ");
                noiDung.Add("Số tiền đã thanh toán: " + soTien.ToString("N0", vi) + " VNĐ");
                noiDung.Add("Trạng thái: Đã thanh toán");
                noiDung.Add("----------------------------------------");
                noiDung.Add("Cảm ơn quý khách!");
                noiDung.Add("Hẹn gặp lại!");

                // Khởi tạo tài liệu in
                int dongHienTai = 0;

                using (PrintDocument pd = new PrintDocument())
                using (Font fontChu = new Font("Arial", 12))
                using (Font fontDam = new Font("Arial", 14, FontStyle.Bold))
                using (PrintPreviewDialog preview = new PrintPreviewDialog())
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
                    // Vẽ nội dung lên trang giấy
                    pd.PrintPage += (s, ev) =>
                    {
                        float x = ev.MarginBounds.Left;
                        float y = ev.MarginBounds.Top;
                        float rong = ev.MarginBounds.Width;

                        while (dongHienTai < noiDung.Count)
                        {
                            string dong = noiDung[dongHienTai];
                            Font font = fontChu;

                            // In đậm tiêu đề và tổng thanh toán
                            if (dongHienTai < 2 || dong.StartsWith("TỔNG THANH TOÁN"))
                            {
                                font = fontDam;
                            }
                            float cao = ev.Graphics.MeasureString(dong, font, (int)rong).Height + 8;

                            // Chuyển trang nếu không đủ chỗ
                            if (y + cao > ev.MarginBounds.Bottom)
                            {
                                if (y == ev.MarginBounds.Top)
                                {
                                    throw new Exception("Khổ giấy không đủ để in!");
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

                    // Hiển thị bản xem trước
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
            btnXacnhan.Enabled = PhanQuyen.CoQuyen(5, PhanQuyen.SUA);
        }

        private void FrmQLBan_Load(object sender, EventArgs e)
        {
            ApDungQuyen();
        }

        private string maHoaDonTuGoiMon;

        // Mở từ form gọi món: tự điền mã hóa đơn rồi tính tổng tiền luôn
        public FrmThanhToan(string maHoaDon) : this()
        {
            maHoaDonTuGoiMon = maHoaDon;
            this.Load += (s, e) => TuDongTinhTien();
        }

        private void TuDongTinhTien()
        {
            if (string.IsNullOrEmpty(maHoaDonTuGoiMon))
                return;

            if (cboPhuongthuc.Items.Count == 0)
            {
                cboPhuongthuc.Items.Add("Tiền mặt");
                cboPhuongthuc.Items.Add("Chuyển khoản");
            }
            cboPhuongthuc.Text = "Tiền mặt";

            txtMahoadon.Text = maHoaDonTuGoiMon;

            tuDong = true;
            try
            {
                btnTinhtongtien_Click(null, EventArgs.Empty);
            }
            finally
            {
                tuDong = false;
            }
        }
    }
}
 