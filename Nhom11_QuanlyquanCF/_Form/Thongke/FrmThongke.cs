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

namespace Nhom11_QuanlyquanCF._Form.Thongke
{
    public partial class FrmThongke : Form
    {

        private string strCon = @"Data Source=DESKTOP-IV2Q32M\SQLEXPRESS;Initial Catalog=Quancaphe_V2;Integrated Security=True;Encrypt=False";
        public FrmThongke()
        {
            InitializeComponent();

            mskTungay.Text = new DateTime(
                DateTime.Now.Year,
                DateTime.Now.Month, 1
            ).ToString("dd'/'MM'/'yyyy");

            mskDenngay.Text =
                DateTime.Now.ToString("dd'/'MM'/'yyyy");

            cboCalamviec.SelectedIndex = 0;
            cboKieuthongke.SelectedIndex = 0;

            dgvThongke.ReadOnly = true;
            dgvThongke.AllowUserToAddRows = false;
            dgvThongke.AutoGenerateColumns = true;

            dgvThongke.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnTke_Click(object sender, EventArgs e)
        {

            DateTime tuNgay;
            DateTime denNgay;

            CultureInfo vi = new CultureInfo("vi-VN");

            if (!DateTime.TryParseExact(
                mskTungay.Text,
                "dd'/'MM'/'yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out tuNgay))
            {
                MessageBox.Show("Từ ngày không hợp lệ!");
                mskTungay.Focus();
                return;
            }

            if (!DateTime.TryParseExact(
                mskDenngay.Text,
                "dd'/'MM'/'yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out denNgay))
            {
                MessageBox.Show("Đến ngày không hợp lệ!");
                mskDenngay.Focus();
                return;
            }

            if (tuNgay > denNgay)
            {
                MessageBox.Show(
                    "Từ ngày không được lớn hơn đến ngày!");
                return;
            }

            if (cboCalamviec.SelectedIndex < 0 ||
                cboKieuthongke.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn ca và kiểu thống kê!");
                return;
            }

            int ca = cboCalamviec.SelectedIndex;

            bool theoCa =
                cboKieuthongke.SelectedIndex == 1;

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(strCon))
                {
                    conn.Open();

                    // 4. Truy vấn thống kê doanh thu
                    string sql = @"
                ;WITH DuLieu AS
                (
                    SELECT
                        CAST(tt.NgayThanhToan AS DATE) AS Ngay,
                        tt.MaHoaDon,
                        tt.SoTien,

                        CASE
                            WHEN DATEPART(HOUR,
                                tt.NgayThanhToan) < 12 THEN 1

                            WHEN DATEPART(HOUR,
                                tt.NgayThanhToan) < 18 THEN 2

                            ELSE 3
                        END AS MaCa

                    FROM ThanhToan tt
                    INNER JOIN HoaDon hd
                        ON tt.MaHoaDon = hd.MaHoaDon

                    WHERE tt.TrangThai = N'ThanhCong'
                      AND hd.TrangThai = N'DaThanhToan'
                      AND tt.NgayThanhToan >= @TuNgay
                      AND tt.NgayThanhToan <
                          DATEADD(DAY, 1, @DenNgay)
                ),
                PhanNhom AS
                (
                    SELECT Ngay, MaHoaDon, SoTien,

                        CASE
                            WHEN @TheoCa = 1 THEN MaCa
                            ELSE 0
                        END AS NhomCa

                    FROM DuLieu
                    WHERE @Ca = 0 OR MaCa = @Ca
                )

                SELECT Ngay,

                    CASE NhomCa
                        WHEN 1 THEN N'Ca sáng'
                        WHEN 2 THEN N'Ca chiều'
                        WHEN 3 THEN N'Ca tối'
                        ELSE N'Theo ngày'
                    END AS Ca,

                    COUNT(DISTINCT MaHoaDon) AS SoHoaDon,

                    SUM(SoTien) AS DoanhThu

                FROM PhanNhom

                GROUP BY Ngay, NhomCa

                ORDER BY Ngay, NhomCa;


                -- Đếm tổng hóa đơn được lập
                SELECT COUNT(*) AS TongHoaDon
                FROM HoaDon

                WHERE NgayLap >= @TuNgay
                  AND NgayLap <
                      DATEADD(DAY, 1, @DenNgay)

                  AND
                  (
                    @Ca = 0

                    OR @Ca = CASE
                        WHEN DATEPART(HOUR, NgayLap) < 12
                            THEN 1

                        WHEN DATEPART(HOUR, NgayLap) < 18
                            THEN 2

                        ELSE 3
                    END
                  );";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add(
                            "@TuNgay", SqlDbType.Date
                        ).Value = tuNgay.Date;

                        cmd.Parameters.Add(
                            "@DenNgay", SqlDbType.Date
                        ).Value = denNgay.Date;

                        cmd.Parameters.Add(
                            "@Ca", SqlDbType.Int
                        ).Value = ca;

                        cmd.Parameters.Add(
                            "@TheoCa", SqlDbType.Bit
                        ).Value = theoCa;

                        SqlDataAdapter da =
                            new SqlDataAdapter(cmd);

                        DataSet ds = new DataSet();

                        da.Fill(ds);

                        DataTable dt = ds.Tables[0];

                        dgvThongke.DataSource = dt;

                        // Tính tổng doanh thu
                        decimal tongDoanhThu = 0;
                        int soHoaDonDaThanhToan = 0;

                        foreach (DataRow row in dt.Rows)
                        {
                            tongDoanhThu +=
                                Convert.ToDecimal(row["DoanhThu"]);

                            soHoaDonDaThanhToan +=
                                Convert.ToInt32(row["SoHoaDon"]);
                        }

                        int tongHoaDon = Convert.ToInt32(
                            ds.Tables[1].Rows[0]["TongHoaDon"]
                        );

                        //Tính trung bình hóa đơn
                        decimal trungBinh = 0;

                        if (soHoaDonDaThanhToan > 0)
                        {
                            trungBinh = tongDoanhThu /
                                soHoaDonDaThanhToan;
                        }

                        txtTongdoanhthu.Text =
                            tongDoanhThu.ToString("N0", vi);

                        txtTonghoadon.Text =
                            tongHoaDon.ToString();
                        txtHoadondathanhtoan.Text =
                            soHoaDonDaThanhToan.ToString();
                        txtTrungbinhhoadon.Text =
                            trungBinh.ToString("N0", vi);
                        
                        if (cboKieuthongke.SelectedIndex == 2)
                        {
                            ThongKeMonBanChay(conn, tuNgay, denNgay, ca);
                            return;
                        }

                        // Thống kê hóa đơn theo trạng thái
                        if (cboKieuthongke.SelectedIndex == 3)
                        {
                            ThongKeHoaDonTheoTrangThai(
                                conn, tuNgay, denNgay, ca);
                            return;
                        }

                        // 10. Định dạng các cột DataGridView
                        dgvThongke.Columns["Ngay"].HeaderText =
                            "Ngày";

                        dgvThongke.Columns["Ca"].HeaderText =
                            "Ca làm việc";

                        dgvThongke.Columns["SoHoaDon"].HeaderText =
                            "Số HĐ đã thanh toán";

                        dgvThongke.Columns["DoanhThu"].HeaderText =
                            "Doanh thu (VNĐ)";

                        dgvThongke.Columns["Ngay"]
                            .DefaultCellStyle.Format = "dd/MM/yyyy";

                        dgvThongke.Columns["DoanhThu"]
                            .DefaultCellStyle.Format = "N0";

                        dgvThongke.Columns["DoanhThu"]
                            .DefaultCellStyle.FormatProvider = vi;

                        // Ẩn cột ca khi thống kê theo ngày
                        dgvThongke.Columns["Ca"].Visible = theoCa;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show(
                                "Không có doanh thu trong khoảng thời gian này!");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Thống kê doanh thu thành công!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thống kê: " + ex.Message);
            }
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {

            mskTungay.Text =
                DateTime.Now.ToString("dd'/'MM'/'yyyy");

            mskDenngay.Text =
                DateTime.Now.ToString("dd'/'MM'/'yyyy");

            cboCalamviec.SelectedIndex = 0;
            cboKieuthongke.SelectedIndex = 0;

            txtTongdoanhthu.Clear();
            txtTonghoadon.Clear();
            txtHoadondathanhtoan.Clear();
            txtTrungbinhhoadon.Clear();

            dgvThongke.DataSource = null;
        }

        private void btnThangnay_Click(object sender, EventArgs e)
        {
            mskTungay.Text = new DateTime(
                DateTime.Now.Year,
                DateTime.Now.Month,
                1
            ).ToString("dd'/'MM'/'yyyy");

            mskDenngay.Text =
                DateTime.Now.ToString("dd'/'MM'/'yyyy");

            cboCalamviec.SelectedIndex = 0;
            cboKieuthongke.SelectedIndex = 0;

            btnTke_Click(sender, e);
        }

        private void ThongKeMonBanChay(
        SqlConnection conn, DateTime tuNgay,
        DateTime denNgay, int ca)
        {
            string sql = @"
        SELECT
            d.MaDoUong,
            d.TenDoUong,
            SUM(ct.SoLuong) AS SoLuongBan,
            SUM(ct.SoLuong * ct.DonGia) AS TongTienHang

        FROM ChiTietHoaDon ct

        INNER JOIN DoUong d
            ON ct.MaDoUong = d.MaDoUong

        INNER JOIN HoaDon hd
            ON ct.MaHoaDon = hd.MaHoaDon

        WHERE hd.TrangThai = N'DaThanhToan'

        AND EXISTS
        (
            SELECT 1
            FROM ThanhToan tt
            WHERE tt.MaHoaDon = hd.MaHoaDon
              AND tt.TrangThai = N'ThanhCong'
              AND tt.NgayThanhToan >= @TuNgay
              AND tt.NgayThanhToan <
                  DATEADD(DAY, 1, @DenNgay)

              AND
              (
                  @Ca = 0
                  OR @Ca = CASE
                      WHEN DATEPART(HOUR,
                          tt.NgayThanhToan) < 12 THEN 1
                      WHEN DATEPART(HOUR,
                          tt.NgayThanhToan) < 18 THEN 2
                      ELSE 3
                  END
              )
        )

        GROUP BY d.MaDoUong, d.TenDoUong

        ORDER BY SoLuongBan DESC, d.MaDoUong";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@TuNgay", SqlDbType.Date
                ).Value = tuNgay.Date;

                cmd.Parameters.Add(
                    "@DenNgay", SqlDbType.Date
                ).Value = denNgay.Date;

                cmd.Parameters.Add(
                    "@Ca", SqlDbType.Int
                ).Value = ca;

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvThongke.AutoGenerateColumns = true;
                dgvThongke.DataSource = dt;

                // Đổi tên các cột
                dgvThongke.Columns["MaDoUong"].HeaderText =
                    "Mã đồ uống";

                dgvThongke.Columns["TenDoUong"].HeaderText =
                    "Tên đồ uống";

                dgvThongke.Columns["SoLuongBan"].HeaderText =
                    "Số lượng bán";

                dgvThongke.Columns["TongTienHang"].HeaderText =
                    "Tiền hàng (VNĐ)";

                // Định dạng tiền
                dgvThongke.Columns["TongTienHang"]
                    .DefaultCellStyle.Format = "N0";

                dgvThongke.Columns["TongTienHang"]
                    .DefaultCellStyle.FormatProvider =
                        new CultureInfo("vi-VN");

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu món bán chạy!");
                }
                else
                {
                    MessageBox.Show(
                        "Thống kê món bán chạy thành công!");
                }
            }
        }
        private void ThongKeHoaDonTheoTrangThai(
        SqlConnection conn, DateTime tuNgay,
        DateTime denNgay, int ca)
        {
            string sql = @"
        ;WITH KetQua AS
        (
            SELECT
                s.TrangThai,
                s.ThuTu,
                COUNT(hd.MaHoaDon) AS SoHoaDon

            FROM
            (
                VALUES
                    (N'DaThanhToan', 1),
                    (N'ChuaThanhToan', 2),
                    (N'DaHuy', 3)

            ) s(TrangThai, ThuTu)

            LEFT JOIN HoaDon hd
                ON hd.TrangThai = s.TrangThai

                AND hd.NgayLap >= @TuNgay

                AND hd.NgayLap <
                    DATEADD(DAY, 1, @DenNgay)

                AND
                (
                    @Ca = 0
                    OR @Ca = CASE
                        WHEN DATEPART(HOUR,
                            hd.NgayLap) < 12 THEN 1
                        WHEN DATEPART(HOUR,
                            hd.NgayLap) < 18 THEN 2
                        ELSE 3
                    END
                )

            GROUP BY s.TrangThai, s.ThuTu
        )

        SELECT
            CASE TrangThai

                WHEN N'DaThanhToan'
                    THEN N'Đã thanh toán'

                WHEN N'ChuaThanhToan'
                    THEN N'Chưa thanh toán'

                WHEN N'DaHuy'
                    THEN N'Đã hủy'

            END AS TrangThai,

            SoHoaDon,

            COALESCE(
                CAST(
                    SoHoaDon * 100.0 /
                    NULLIF(SUM(SoHoaDon) OVER(), 0)
                    AS DECIMAL(5,2)
                ), 0
            ) AS TyLe

        FROM KetQua

        ORDER BY ThuTu";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@TuNgay", SqlDbType.Date
                ).Value = tuNgay.Date;

                cmd.Parameters.Add(
                    "@DenNgay", SqlDbType.Date
                ).Value = denNgay.Date;

                cmd.Parameters.Add(
                    "@Ca", SqlDbType.Int
                ).Value = ca;

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvThongke.AutoGenerateColumns = true;
                dgvThongke.DataSource = dt;

                // Đổi tên các cột
                dgvThongke.Columns["TrangThai"].HeaderText =
                    "Trạng thái hóa đơn";

                dgvThongke.Columns["SoHoaDon"].HeaderText =
                    "Số lượng hóa đơn";

                dgvThongke.Columns["TyLe"].HeaderText =
                    "Tỷ lệ (%)";

                dgvThongke.Columns["TyLe"]
                    .DefaultCellStyle.Format = "N2";

                dgvThongke.Columns["TyLe"]
                    .DefaultCellStyle.FormatProvider =
                        new CultureInfo("vi-VN");

                MessageBox.Show(
                    "Thống kê hóa đơn theo trạng thái thành công!");
            }
        }
    }
}
   
