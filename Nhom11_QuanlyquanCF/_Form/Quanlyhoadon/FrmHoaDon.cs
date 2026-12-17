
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
        private string strCon = @"Data Source=DESKTOP-IV2Q32M\SQLEXPRESS;Initial Catalog=Quancaphe_V2;Integrated Security=True;Encrypt=False";
        private string HienThiThongTinHoaDon(string maHoaDon)
        {
            using (SqlConnection conn = new SqlConnection(strCon))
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
                            txtMahoadon.Text =
                                reader["MaHoaDon"].ToString();

                            txtSoban.Text =
                                reader["TenBan"].ToString();

                            txttenthungân.Text =
                                reader["ThuNgan"].ToString();

                            mskNgaylap.Text =
                                Convert.ToDateTime(reader["NgayLap"])
                                .ToString("dd'/'MM'/'yyyy");

                            txtTongtien.Text =
                                Convert.ToDecimal(
                                    reader["TongThanhToan"]
                                ).ToString("N0",
                                    new System.Globalization.CultureInfo("vi-VN"));

                            string trangThai =
                                reader["TrangThai"].ToString();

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
                MessageBox.Show(
                    "Hóa đơn đã thanh toán, không thể hủy!");
                return;
            }
            if (trangThai == "DaHuy")
            {
                MessageBox.Show(
                    "Hóa đơn này đã được hủy trước đó!");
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
                using (SqlConnection conn = new SqlConnection(strCon))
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
                using (SqlConnection conn = new SqlConnection(strCon))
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

                    txtMahoadon.Text =
                        row["MaHoaDon"].ToString();

                    txtSoban.Text =
                        row["TenBan"].ToString();

                    txttenthungân.Text =
                        row["ThuNgan"].ToString();

                    mskNgaylap.Text =
                        Convert.ToDateTime(row["NgayLap"])
                        .ToString("dd'/'MM'/'yyyy");

                    txtTongtien.Text =
                        Convert.ToDecimal(row["TongThanhToan"])
                        .ToString("N0",
                            new System.Globalization.CultureInfo("vi-VN"));

                    cboTrangthai.Text =
                        row["TrangThai"].ToString();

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
    }
}


