using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Nhom11_QuanlyquanCF.Class;

namespace Nhom11_QuanlyquanCF.Quanlydouong
{
    public partial class FrmDouong : Form
    {
        private bool dangThemMoi = false;
        public FrmDouong()
        {
            InitializeComponent();
            this.Load += FrmDouong_Load;
        }
        private void FrmDouong_Load(object sender, EventArgs e)
        {
            LoadNhom();
            LoadTrangThai();
            LoadLocNhom();
            LoadLocTrangThai();
            Load_dgvdouong();

            txtMa.Enabled = false;

            btnSua.Enabled = false;
            btnL.Enabled = false;
            btnXoa.Enabled = false;
            btnBoqua.Enabled = false;

            btnThem.Enabled = true;
            CapNhatNutTrangThai("");
        }


        private void Load_dgvdouong()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"
                SELECT
                    d.MaDoUong,
                    d.TenDoUong,
                    d.MaNhom,
                    n.TenNhom,
                    d.DonGia,
                    d.DonViTinh,
                    d.TrangThai
                FROM dbo.DoUong AS d
                INNER JOIN dbo.NHOMMON AS n
                    ON d.MaNhom = n.MaNhom
                ORDER BY d.MaDoUong";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvDoUong.AutoGenerateColumns = false;

                    colMa1.DataPropertyName = "MaDoUong";
                    colTen.DataPropertyName = "TenDoUong";
                    colNhom.DataPropertyName = "TenNhom";
                    colDonGia.DataPropertyName = "DonGia";
                    colDVT.DataPropertyName = "DonViTinh";
                    colTrangThai.DataPropertyName = "TrangThai";

                    dgvDoUong.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
                }
            }
        }


        private void LoadNhom()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"
                SELECT MaNhom, TenNhom
                FROM NHOMMON
                WHERE TrangThai = N'Đang kinh doanh'
                ORDER BY TenNhom";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboNhom.DataSource = dt;
                    cboNhom.DisplayMember = "TenNhom";
                    cboNhom.ValueMember = "MaNhom";
                    cboNhom.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải nhóm món: " + ex.Message);
                }
            }
        }
        private void LoadLocNhom()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"
                SELECT DISTINCT TenNhom
                FROM NHOMMON
                ORDER BY TenNhom";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboLocnhom.Items.Clear();

                    cboLocnhom.Items.Add("Tất cả nhóm");

                    foreach (DataRow row in dt.Rows)
                    {
                        cboLocnhom.Items.Add(row["TenNhom"].ToString());
                    }

                    cboLocnhom.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải nhóm đồ uống: " + ex.Message);
                }
            }
        }
        private void LoadLocTrangThai()
        {
            cboLoctt.Items.Clear();

            cboLoctt.Items.Add("Tất cả trạng thái");
            cboLoctt.Items.Add("Đang kinh doanh");
            cboLoctt.Items.Add("Ngừng kinh doanh");

            cboLoctt.SelectedIndex = 0;
        }


        private void TimKiemVaLoc()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"
                SELECT
                    d.MaDoUong,
                    d.TenDoUong,
                    d.MaNhom,
                    n.TenNhom,
                    d.DonGia,
                    d.DonViTinh,
                    d.TrangThai
                FROM dbo.DoUong AS d
                INNER JOIN dbo.NHOMMON AS n
                    ON d.MaNhom = n.MaNhom
                WHERE
                (
                    CONVERT(NVARCHAR(20), d.MaDoUong)
                        LIKE N'%' + @TuKhoa + N'%'
                    OR d.TenDoUong LIKE N'%' + @TuKhoa + N'%'
                )
                AND
                (
                    @Nhom = N'Tất cả nhóm'
                    OR n.TenNhom = @Nhom
                )
                AND
                (
                    @TrangThai = N'Tất cả trạng thái'
                    OR d.TrangThai = @TrangThai
                )
                ORDER BY d.MaDoUong";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 100)
                            .Value = txtTimKiem.Text.Trim();

                        cmd.Parameters.Add("@Nhom", SqlDbType.NVarChar, 200)
                            .Value = cboLocnhom.Text;

                        cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 60)
                            .Value = cboLoctt.Text;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvDoUong.AutoGenerateColumns = false;
                        dgvDoUong.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy đồ uống phù hợp!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(3, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền thêm món!");
                return;
            }

            dangThemMoi = true;

            resetvalue();

            txtMa.Enabled = true;

            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnL.Enabled = true;
            btnBoqua.Enabled = true;

            txtMa.Focus();

        }
        private void resetvalue()
        {
            txtMa.Clear();
            txtTen.Clear();
            cboNhom.SelectedIndex = -1;
            txtGia.Clear();
            txtDvt.Clear();
            cboTrangthai.SelectedIndex = -1;
            CapNhatNutTrangThai("");
        }


        private void btnL_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(3, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền thêm món!");
                return;
            }
            // 1. Kiểm tra các thông tin bắt buộc
            if (txtMa.Text.Trim() == "" ||
                txtTen.Text.Trim() == "" ||
                cboNhom.SelectedIndex == -1 ||
                txtGia.Text.Trim() == "" ||
                txtDvt.Text.Trim() == "" ||
                cboTrangthai.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // 2. Kiểm tra mã đồ uống phải là số nguyên
            int maDoUong;

            if (!int.TryParse(txtMa.Text.Trim(), out maDoUong))
            {
                MessageBox.Show("Mã đồ uống phải là số nguyên!");
                txtMa.Focus();
                return;
            }

            // 3. Kiểm tra đơn giá
            decimal donGia;

            if (!decimal.TryParse(txtGia.Text.Trim(), out donGia)
                || donGia <= 0)
            {
                MessageBox.Show("Đơn giá phải là số lớn hơn 0!");
                txtGia.Focus();
                return;
            }

            // 4. Kiểm tra chế độ thêm mới
            if (!dangThemMoi)
            {
                MessageBox.Show("Vui lòng nhấn Thêm trước khi lưu!");
                return;
            }

            // 5. Kết nối database và thêm đồ uống
            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"
    INSERT INTO dbo.DoUong
    (
        MaDoUong,
        TenDoUong,
        MaNhom,
        DonGia,
        DonViTinh,
        Mota,
        TrangThai
    )
    VALUES
    (
        @Ma,
        @Ten,
        @MaNhom,
        @Gia,
        @DVT,
        N'',
        @TrangThai
    )";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        // Mã đồ uống có kiểu INT
                        cmd.Parameters.Add("@Ma", SqlDbType.Int)
                            .Value = maDoUong;

                        // Tên đồ uống
                        cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 200)
                            .Value = txtTen.Text.Trim();

                        // Mã nhóm
                        cmd.Parameters.Add("@MaNhom", SqlDbType.VarChar, 10)
                            .Value = cboNhom.SelectedValue.ToString();

                        // Đơn giá
                        SqlParameter pGia = cmd.Parameters.Add(
                            "@Gia", SqlDbType.Decimal);

                        pGia.Precision = 18;
                        pGia.Scale = 2;
                        pGia.Value = donGia;

                        // Đơn vị tính
                        cmd.Parameters.Add("@DVT", SqlDbType.NVarChar, 40)
                            .Value = txtDvt.Text.Trim();

                        // Trạng thái
                        cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 100)
                            .Value = cboTrangthai.Text.Trim();

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Thêm đồ uống thành công!");

                    // 6. Đưa form về trạng thái ban đầu
                    dangThemMoi = false;

                    resetvalue();
                    Load_dgvdouong();

                    btnThem.Enabled = true;
                    btnL.Enabled = false;
                    btnBoqua.Enabled = false;

                    txtMa.Enabled = false;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Lỗi thêm đồ uống: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(3, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền sửa!");
                return;
            }
            if (txtMa.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn đồ uống cần sửa!");
                return;
            }

            if (txtTen.Text.Trim() == "" ||
                cboNhom.SelectedIndex == -1 ||
                txtGia.Text.Trim() == "" ||
                txtDvt.Text.Trim() == "" ||
                cboTrangthai.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            decimal donGia;

            if (!decimal.TryParse(txtGia.Text.Trim(), out donGia)
                || donGia <= 0)
            {
                MessageBox.Show("Đơn giá phải lớn hơn 0!");
                txtGia.Focus();
                return;
            }

            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"
                UPDATE DOUONG
                SET
                    TenDoUong = @Ten,
                    MaNhom = @MaNhom,
                    DonGia = @Gia,
                    DonViTinh = @DVT,
                    TrangThai = @TrangThai
                WHERE MaDoUong = @Ma";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        int maDoUong;

                        if (!int.TryParse(txtMa.Text.Trim(), out maDoUong))
                        {
                            MessageBox.Show("Mã đồ uống không hợp lệ!");
                            return;
                        }

                        cmd.Parameters.Add("@Ma", SqlDbType.Int)
                            .Value = maDoUong;

                        cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 200)
                            .Value = txtTen.Text.Trim();

                        cmd.Parameters.Add("@MaNhom", SqlDbType.VarChar, 10)
                            .Value = cboNhom.SelectedValue.ToString();

                        SqlParameter pGia = cmd.Parameters.Add("@Gia", SqlDbType.Decimal);
                        pGia.Precision = 18;
                        pGia.Scale = 2;
                        pGia.Value = donGia;

                        cmd.Parameters.Add("@DVT", SqlDbType.NVarChar, 40)
                            .Value = txtDvt.Text.Trim();

                        cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 60)
                            .Value = cboTrangthai.Text;

                        int ketQua = cmd.ExecuteNonQuery();

                        if (ketQua > 0)
                        {
                            MessageBox.Show("Cập nhật đồ uống thành công!");

                            resetvalue();
                            Load_dgvdouong();

                            btnSua.Enabled = false;
                            btnXoa.Enabled = false;
                            btnBoqua.Enabled = false;
                            btnThem.Enabled = true;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy đồ uống cần sửa!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi sửa đồ uống: " + ex.Message);
                }
            }
        }

        private void dgvDoUong_Click(object sender, EventArgs e)

        {
            if (dangThemMoi)
            {
                MessageBox.Show("Bạn đang ở chế độ thêm mới!");
                return;
            }

            if (dgvDoUong.CurrentRow == null ||
                dgvDoUong.CurrentRow.IsNewRow)
            {
                return;
            }

            DataRowView row =
                dgvDoUong.CurrentRow.DataBoundItem as DataRowView;

            if (row == null)
                return;

            txtMa.Text = row["MaDoUong"].ToString();
            txtTen.Text = row["TenDoUong"].ToString();
            cboNhom.SelectedValue = row["MaNhom"].ToString();
            txtGia.Text = row["DonGia"].ToString();
            txtDvt.Text = row["DonViTinh"].ToString();
            cboTrangthai.Text = row["TrangThai"].ToString();
            CapNhatNutTrangThai(row["TrangThai"].ToString());
            txtMa.Enabled = false;

            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnL.Enabled = false;
            btnBoqua.Enabled = true;

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(3, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền xóa món!");
                return;
            }
            if (txtMa.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn đồ uống cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa đồ uống này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"
                DELETE FROM DOUONG
                WHERE MaDoUong = @Ma";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        int maDoUong;

                        if (!int.TryParse(txtMa.Text.Trim(), out maDoUong))
                        {
                            MessageBox.Show("Mã đồ uống không hợp lệ!");
                            return;
                        }

                        cmd.Parameters.Add("@Ma", SqlDbType.Int)
                            .Value = maDoUong;

                        int ketQua = cmd.ExecuteNonQuery();

                        if (ketQua > 0)
                        {
                            MessageBox.Show("Xóa đồ uống thành công!");

                            resetvalue();
                            Load_dgvdouong();

                            btnSua.Enabled = false;
                            btnXoa.Enabled = false;
                            btnBoqua.Enabled = false;
                            btnThem.Enabled = true;
                            txtMa.Enabled = false;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy đồ uống cần xóa!");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(
                        "Không thể xóa đồ uống!\n" +
                        "Có thể đồ uống đang được sử dụng trong hóa đơn hoặc dữ liệu liên quan.\n\n" +
                        ex.Message
                    );
                }
            }
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            dangThemMoi = false;

            resetvalue();

            txtMa.Enabled = false;

            btnThem.Enabled = true;
            btnL.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoqua.Enabled = false;

            Load_dgvdouong();
        }

        private void btnTrangthai_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(3, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền sửa hoạt động!");
                return;
            }
            // Kiểm tra đã chọn đồ uống chưa
            if (dgvDoUong.CurrentRow == null ||
                dgvDoUong.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn đồ uống!");
                return;
            }

            DataRowView row = dgvDoUong.CurrentRow.DataBoundItem as DataRowView;

            if (row == null)
            {
                MessageBox.Show("Không lấy được thông tin đồ uống!");
                return;
            }

            int maDoUong = Convert.ToInt32(row["MaDoUong"]); string tenDoUong = row["TenDoUong"].ToString();
            string trangThaiCu = row["TrangThai"].ToString().Trim();

            // Xác định trạng thái mới
            string trangThaiMoi;

            if (trangThaiCu == "Đang kinh doanh")
            {
                trangThaiMoi = "Ngừng kinh doanh";
            }
            else if (trangThaiCu == "Ngừng kinh doanh")
            {
                trangThaiMoi = "Đang kinh doanh";
            }
            else
            {
                MessageBox.Show("Trạng thái đồ uống không hợp lệ!");
                return;
            }

            // Xác nhận thay đổi
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn chuyển món "
                + tenDoUong + " từ '" + trangThaiCu
                + "' sang '" + trangThaiMoi + "' không?",
                "Xác nhận thay đổi trạng thái",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"
                UPDATE DOUONG
                SET TrangThai = @TrangThaiMoi
                WHERE MaDoUong = @MaDoUong";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@TrangThaiMoi", SqlDbType.NVarChar, 60)
                            .Value = trangThaiMoi;

                        cmd.Parameters.Add("@MaDoUong", SqlDbType.Int)
                            .Value = maDoUong;

                        int ketQua = cmd.ExecuteNonQuery();

                        if (ketQua > 0)
                        {
                            MessageBox.Show(
                                "Cập nhật trạng thái thành công!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            TimKiemVaLoc();
                            resetvalue();

                            btnSua.Enabled = false;
                            btnXoa.Enabled = false;
                            btnBoqua.Enabled = false;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy đồ uống cần cập nhật!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật trạng thái: " + ex.Message);
                }
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            TimKiemVaLoc();
        }

        private void btnLammoitimkiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();

            cboLocnhom.SelectedIndex = 0;

            cboLoctt.SelectedIndex = 0;

            Load_dgvdouong();
        }
        private void LoadTrangThai()
        {
            cboTrangthai.Items.Clear();

            cboTrangthai.Items.Add("Đang kinh doanh");
            cboTrangthai.Items.Add("Ngừng kinh doanh");

            cboTrangthai.SelectedIndex = -1;
        }
        private void CapNhatNutTrangThai(string trangThai)
        {
            trangThai = (trangThai ?? "").Trim();

            if (trangThai == "Ngừng kinh doanh")
            {
                btnNgungkd.Text = "Mở kinh doanh";
                btnNgungkd.Enabled = true;
            }
            else if (trangThai == "Đang kinh doanh")
            {
                btnNgungkd.Text = "Ngừng kinh doanh";
                btnNgungkd.Enabled = true;
            }
            else
            {
                // Chưa chọn dòng nào
                btnNgungkd.Text = "Ngừng kinh doanh";
                btnNgungkd.Enabled = false;
            }

        }
        private void ApDungQuyen()
        {
            btnThem.Enabled = PhanQuyen.CoQuyen(3, PhanQuyen.THEM);
            btnSua.Enabled = PhanQuyen.CoQuyen(3, PhanQuyen.SUA);
            btnXoa.Enabled = PhanQuyen.CoQuyen(3, PhanQuyen.XOA);
            btnNgungkd.Enabled = PhanQuyen.CoQuyen(3, PhanQuyen.XOA);
        }
        private void FrmQLBan_Load(object sender, EventArgs e)
        {
            ApDungQuyen();
        }
    }
}



