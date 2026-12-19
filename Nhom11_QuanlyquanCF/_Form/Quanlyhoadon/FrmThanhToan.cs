using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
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
        private string strCon = @"Data Source=DESKTOP-IV2Q32M\SQLEXPRESS;Initial Catalog=Quancaphe_V2;Integrated Security=True;Encrypt=False";
        private string maHoaDonDaTinh = "";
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
                using (SqlConnection conn = new SqlConnection(strCon))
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

                    decimal giamGia =
                        Convert.ToDecimal(hd["GiamGia"]);

                    if (giamGia < 0 || giamGia > tongTien)
                    {
                        MessageBox.Show("Giảm giá không hợp lệ!");
                        return;
                    }

                    decimal tongThanhToan;

                    if (trangThai == "DaThanhToan")
                    {
                        tongThanhToan =
                            Convert.ToDecimal(hd["TongThanhToan"]);
                    }
                    else
                    {
                        tongThanhToan = tongTien - giamGia;
                    }

                    txtSoban.Text = hd["TenBan"].ToString();

                    txttenthungân.Text = hd["ThuNgan"].ToString();

                    mskNgaylap.Text =
                        Convert.ToDateTime(hd["NgayLap"])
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
                        tongThanhToan.ToString(
                            "N0", new CultureInfo("vi-VN"));

                    dgvChitietthanhtoan.AutoGenerateColumns = true;
                    dgvChitietthanhtoan.DataSource = dtCT;

                    dgvChitietthanhtoan.ReadOnly = true;
                    dgvChitietthanhtoan.AllowUserToAddRows = false;

                    dgvChitietthanhtoan.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;

                    if (trangThai == "DaThanhToan")
                    {
                        maHoaDonDaTinh = "";

                        MessageBox.Show(
                            "Hóa đơn đã thanh toán!\n" +
                            "Bạn có thể xem lại chi tiết hóa đơn.");
                    }
                    else
                    {
                        maHoaDonDaTinh = maHoaDon;

                        MessageBox.Show(
                            "Tính tổng tiền thành công!\n" +
                            "Tổng thanh toán: " +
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
                MessageBox.Show(
                    "Hóa đơn này đã thanh toán, không thể thanh toán lại!",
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
                using (SqlConnection conn = new SqlConnection(strCon))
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
                        cmd.Parameters.AddWithValue(
                            "@MaThanhToan",
                            "TT" + Guid.NewGuid().ToString("N"));

                        cmd.Parameters.AddWithValue(
                            "@MaHoaDon", maHoaDon);

                        cmd.Parameters.AddWithValue(
                            "@PhuongThuc", phuongThuc);

                        SqlParameter p = cmd.Parameters.Add(
                            "@TongTien", SqlDbType.Decimal);

                        p.Precision = 18;
                        p.Scale = 2;
                        p.Value = tongTien;

                        cmd.ExecuteNonQuery();
                    }
                }

                cboTrangthai.Text = "Đã thanh toán";

                maHoaDonDaTinh = "";

                MessageBox.Show(
                    "Thanh toán thành công!" +
                    "\nMã hóa đơn: " + maHoaDon +
                    "\nTổng tiền: " +
                    tongTien.ToString("N0", vi) + " VNĐ",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thanh toán: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
    }
}
 