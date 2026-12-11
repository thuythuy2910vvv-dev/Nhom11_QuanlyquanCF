
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF._Form.Quanlyhoadon
{
    public partial class FrmHoaDon : Form
    {
        public FrmHoaDon()
        {
            InitializeComponent();
            LoadDanhSachHoaDon();
        }

       

        private string strCon = @"Data Source=DESKTOP-IV2Q32M\SQLEXPRESS;Initial Catalog=QLQuanCafe;Integrated Security=True;Encrypt=False";





        private void btnHuy_Click(object sender, EventArgs e)
        {
            string maHoaDon = txtMahoadon.Text.Trim();

            // 1. Kiểm tra đã chọn hóa đơn chưa
            if (string.IsNullOrWhiteSpace(maHoaDon))
            {
                MessageBox.Show(
                    "Vui lòng chọn hóa đơn cần hủy!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // 2. Xác nhận hủy hóa đơn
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
                using (SqlConnection conn = new SqlConnection(strCon))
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
                        cmd.Parameters.Add(
                            "@MaHoaDon", SqlDbType.NVarChar, 10
                        ).Value = maHoaDon;

                        cmd.Parameters.Add(
                            "@LyDoHuy", SqlDbType.NVarChar, 255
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

            MessageBox.Show(
                "Hủy hóa đơn thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Tải lại danh sách hóa đơn
            try
            {
                LoadDanhSachHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Đã hủy hóa đơn nhưng chưa tải lại được danh sách: "
                    + ex.Message);
            }
        }


        private void LoadDanhSachHoaDon()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strCon))
                {
                    conn.Open();

                    string sql = @"
                SELECT hd.MaHoaDon,
                       b.TenBan,
                       nv.Hoten AS ThuNgan,
                       hd.NgayLap,
                       hd.TongThanhToan,
                       hd.TrangThai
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
            try
            {
                using (SqlConnection conn = new SqlConnection(strCon))
                {
                    conn.Open();

                    string sql = @"
                SELECT hd.MaHoaDon,
                       b.TenBan,
                       nv.Hoten AS ThuNgan,
                       hd.NgayLap,
                       hd.TongThanhToan,
                       hd.TrangThai
                FROM HoaDon hd
                JOIN Ban b ON hd.MaBan = b.MaBan
                JOIN NhanVien nv
                    ON hd.MaNhanVien = nv.MaNhanVien
                WHERE hd.MaHoaDon LIKE @TimKiem";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@TimKiem", "%" + txtTimkiem.Text.Trim() + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvChitiethoadon.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy hóa đơn!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}


