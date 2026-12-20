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
    public partial class FrmNhomdouong : Form
    {
        private bool dangThemMoi = false;
        private bool dangSua = false;

        private string maNhomCu = "";

        public FrmNhomdouong()
        {
            InitializeComponent();

            this.Load += FrmNhomdouong_Load;

            dgridNhomDoUong.CellClick += dgridNhomDoUong_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnBoqua.Click += btnBoqua_Click;
            btnTt.Click += btnTt_Click;
            btnTimkiem.Click += btnTimkiem_Click;
            btnLammoi.Click += btnLammoi_Click;
        }

        private void FrmNhomdouong_Load(object sender, EventArgs e)
        {
            LoadTrangThai();
            LoadLocTrangThai();
            Load_dgvNhom();

            txtMaNhom.Enabled = false;
            txtTenNhom.Enabled = false;
            txtMt.Enabled = false;
            cboTt.Enabled = false;
            txtSodu.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            btnTt.Enabled = true;
            btnThem.Enabled = true;
        }

        private void Load_dgvNhom()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"
                    SELECT MaNhom, TenNhom, MoTa,
                           SoDoUong, TrangThai
                    FROM NHOMMON
                    ORDER BY MaNhom";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgridNhomDoUong.AutoGenerateColumns = false;

                    colMaNhom.DataPropertyName = "MaNhom";
                    colTenNhom.DataPropertyName = "TenNhom";
                    colMoTa.DataPropertyName = "MoTa";
                    colSoDoUong.DataPropertyName = "SoDoUong";
                    colTrangThai.DataPropertyName = "TrangThai";

                    dgridNhomDoUong.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải danh sách nhóm: " + ex.Message);
                }
            }
        }

        private void LoadTrangThai()
        {
            cboTt.Items.Clear();

            cboTt.DropDownStyle = ComboBoxStyle.DropDownList;

            cboTt.Items.Add("Đang kinh doanh");
            cboTt.Items.Add("Ngừng kinh doanh");

            cboTt.SelectedIndex = -1;
        }

        private void LoadLocTrangThai()
        {
            cboTrangThai.Items.Clear();

            cboTrangThai.Items.Add("Tất cả trạng thái");
            cboTrangThai.Items.Add("Đang kinh doanh");
            cboTrangThai.Items.Add("Ngừng kinh doanh");

            cboTrangThai.SelectedIndex = 0;
        }

        private void TimKiemVaLoc()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"
                SELECT MaNhom, TenNhom, MoTa,
                       SoDoUong, TrangThai
                FROM NHOMMON
                WHERE
                (
                    @TuKhoa = ''
                    OR MaNhom LIKE N'%' + @TuKhoa + N'%'
                    OR TenNhom LIKE N'%' + @TuKhoa + N'%'
                )
                AND
                (
                    @TrangThai = N'Tất cả trạng thái'
                    OR TrangThai = @TrangThai
                )
                ORDER BY MaNhom";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@TuKhoa",
                            SqlDbType.NVarChar, 100).Value =
                            txtTimKiem.Text.Trim();

                        string trangThai = string.IsNullOrWhiteSpace(cboTrangThai.Text)
                            ? "Tất cả trạng thái"
                            : cboTrangThai.Text;

                        cmd.Parameters.Add("@TrangThai",
                            SqlDbType.NVarChar, 30).Value = trangThai;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);

                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgridNhomDoUong.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy nhóm đồ uống phù hợp!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm và lọc: " + ex.Message);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(2, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền thêm nhóm đồ uống!");
                return;
            }
            dangThemMoi = true;
            dangSua = false;

            resetvalue();

            txtMaNhom.Enabled = true;
            txtTenNhom.Enabled = true;
            txtMt.Enabled = true;
            cboTt.Enabled = true;
            txtSodu.Enabled = true;

            txtMaNhom.ReadOnly = false;
            txtTenNhom.ReadOnly = false;
            txtMt.ReadOnly = false;
            txtSodu.ReadOnly = false;

            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnTt.Enabled = false;
            btnTimkiem.Enabled = false;
            btnLammoi.Enabled = false;

            btnLuu.Enabled = true;
            btnBoqua.Enabled = true;

            txtMaNhom.Focus();
        }

        private void resetvalue()
        {
            txtMaNhom.Clear();
            txtTenNhom.Clear();
            txtMt.Clear();
            txtSodu.Clear();

            cboTt.SelectedIndex = -1;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(2, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền này!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMaNhom.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhóm đồ uống cần sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (dangThemMoi)
            {
                MessageBox.Show("Bạn đang ở chế độ thêm mới!");
                return;
            }

            if (dangSua)
            {
                MessageBox.Show("Bạn đang ở chế độ sửa!");
                return;
            }

            maNhomCu = txtMaNhom.Text.Trim();

            dangSua = true;


            txtTenNhom.Enabled = true;
            txtTenNhom.ReadOnly = false;

            txtMt.Enabled = true;
            txtMt.ReadOnly = false;

            cboTt.Enabled = true;

            txtMaNhom.Enabled = false;

            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnTt.Enabled = false;

            btnLuu.Enabled = true;
            btnBoqua.Enabled = true;

            txtTenNhom.Focus();
        }

        private void dgridNhomDoUong_Click(object sender, EventArgs e)
        {
            if (dangThemMoi)
            {
                MessageBox.Show("Bạn đang ở chế độ thêm mới!");
                return;
            }

            if (dgridNhomDoUong.CurrentRow == null ||
                dgridNhomDoUong.CurrentRow.IsNewRow)
            {
                return;
            }

            DataRowView row =
                dgridNhomDoUong.CurrentRow.DataBoundItem as DataRowView;

            if (row == null)
                return;

            txtMaNhom.Text = row["MaNhom"].ToString();
            txtTenNhom.Text = row["TenNhom"].ToString();

            txtMt.Text = row["MoTa"] == DBNull.Value
                ? ""
                : row["MoTa"].ToString();

            txtSodu.Text = row["SoDoUong"].ToString();

            cboTt.Text = row["TrangThai"].ToString();

            txtMaNhom.Enabled = false;
            txtTenNhom.Enabled = false;
            txtMt.Enabled = false;
            cboTt.Enabled = false;

            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnTt.Enabled = true;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = true;
            btnThem.Enabled = true;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(2, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền này");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMaNhom.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhóm đồ uống cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhóm này không?",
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
                    DELETE FROM NHOMMON
                    WHERE MaNhom = @Ma
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM DOUONG
                        WHERE DOUONG.MaNhom = NHOMMON.MaNhom
                    )";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 10)
                            .Value = txtMaNhom.Text.Trim();

                        int ketQua = cmd.ExecuteNonQuery();

                        if (ketQua > 0)
                        {
                            MessageBox.Show("Xóa nhóm đồ uống thành công!");

                            resetvalue();
                            Load_dgvNhom();

                            btnSua.Enabled = false;
                            btnXoa.Enabled = false;
                            btnTt.Enabled = false;
                            btnBoqua.Enabled = false;
                            btnThem.Enabled = true;
                        }
                        else
                        {
                            MessageBox.Show(
                                "Không thể xóa nhóm này vì vẫn còn đồ uống thuộc nhóm!"
                            );
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(
                        "Không thể xóa nhóm đồ uống!\n" +
                        "Có thể nhóm đang được sử dụng trong dữ liệu liên quan.\n\n" +
                        ex.Message
                    );
                }
            }
        }

        private void btnTt_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(2, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền này!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMaNhom.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm đồ uống!");
                return;
            }

            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sqlLay = @"
                SELECT TrangThai
                FROM NHOMMON
                WHERE MaNhom = @MaNhom";

                    string trangThaiCu = "";

                    using (SqlCommand cmd = new SqlCommand(sqlLay, conn))
                    {
                        cmd.Parameters.Add("@MaNhom", SqlDbType.VarChar, 10)
                            .Value = txtMaNhom.Text.Trim();

                        object ketQua = cmd.ExecuteScalar();

                        if (ketQua == null || ketQua == DBNull.Value)
                        {
                            MessageBox.Show("Không tìm thấy nhóm đồ uống!");
                            return;
                        }

                        trangThaiCu = ketQua.ToString().Trim();
                    }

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
                        MessageBox.Show("Trạng thái nhóm không hợp lệ: " + trangThaiCu);
                        return;
                    }

                    DialogResult result = MessageBox.Show(
                        "Bạn có chắc chắn muốn chuyển nhóm này từ '"
                        + trangThaiCu + "' sang '" + trangThaiMoi + "' không?",
                        "Xác nhận thay đổi trạng thái",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result != DialogResult.Yes)
                        return;

                    string sqlUpdate = @"
                UPDATE NHOMMON
                SET TrangThai = @TrangThaiMoi
                WHERE MaNhom = @MaNhom";

                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, conn))
                    {
                        cmd.Parameters.Add("@TrangThaiMoi", SqlDbType.NVarChar, 30)
                            .Value = trangThaiMoi;

                        cmd.Parameters.Add("@MaNhom", SqlDbType.VarChar, 10)
                            .Value = txtMaNhom.Text.Trim();

                        int soDong = cmd.ExecuteNonQuery();

                        if (soDong > 0)
                        {
                            MessageBox.Show(
                                "Thay đổi trạng thái thành công!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                        else
                        {
                            MessageBox.Show("Cập nhật trạng thái thất bại!");
                            return;
                        }
                    }

                    dangThemMoi = false;

                    resetvalue();
                    Load_dgvNhom();

                    txtMaNhom.Enabled = false;
                    txtTenNhom.Enabled = false;
                    txtMt.Enabled = false;
                    cboTt.Enabled = false;

                    btnThem.Enabled = true;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    btnLuu.Enabled = false;
                    btnBoqua.Enabled = false;
                    btnTt.Enabled = false;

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

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();

            cboTrangThai.SelectedIndex = 0;

            Load_dgvNhom();

            dangThemMoi = false;
            resetvalue();

            txtMaNhom.Enabled = false;
            txtTenNhom.Enabled = false;
            txtMt.Enabled = false;
            cboTt.Enabled = false;
            txtSodu.Enabled = false;

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            btnTt.Enabled = false;
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            dangThemMoi = false;
            dangSua = false;
            maNhomCu = "";

            resetvalue();

            Load_dgvNhom();

            txtMaNhom.Enabled = false;
            txtTenNhom.Enabled = false;
            txtMt.Enabled = false;
            cboTt.Enabled = false;
            txtSodu.Enabled = false;

            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnTt.Enabled = true;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
        }

        private void dgridNhomDoUong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgridNhomDoUong.Rows[e.RowIndex];

            if (row.IsNewRow)
                return;

            txtMaNhom.Text = row.Cells["colMaNhom"].Value?.ToString();
            txtTenNhom.Text = row.Cells["colTenNhom"].Value?.ToString();

            txtMt.Text = row.Cells["colMoTa"].Value == DBNull.Value
                ? ""
                : row.Cells["colMoTa"].Value?.ToString();

            txtSodu.Text = row.Cells["colSoDoUong"].Value?.ToString();
            cboTt.Text = row.Cells["colTrangThai"].Value?.ToString();

            txtMaNhom.Enabled = false;
            txtTenNhom.Enabled = false;
            txtMt.Enabled = false;
            txtSodu.Enabled = false;
            cboTt.Enabled = false;

            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnBoqua.Enabled = true;
            btnTt.Enabled = true;

            btnLuu.Enabled = false;

            if (cboTt.Text == "Đang kinh doanh")
            {
                btnTt.Text = "Ngừng kinh doanh";
            }
            else
            {
                btnTt.Text = "Mở kinh doanh";
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhom.Text) ||
                string.IsNullOrWhiteSpace(txtTenNhom.Text) ||
                string.IsNullOrWhiteSpace(cboTt.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    if (dangThemMoi)
                    {
                        string sql = @"
                    INSERT INTO NHOMMON
                    (MaNhom, TenNhom, MoTa, TrangThai)
                    VALUES
                    (@Ma, @Ten, @MoTa, @TrangThai)";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 10)
                                .Value = txtMaNhom.Text.Trim();

                            cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 100)
                                .Value = txtTenNhom.Text.Trim();

                            cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 255)
                                .Value = string.IsNullOrWhiteSpace(txtMt.Text)
                                ? (object)DBNull.Value
                                : txtMt.Text.Trim();

                            cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30)
                                .Value = cboTt.Text;

                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Thêm nhóm đồ uống thành công!");
                    }

                    else if (dangSua)
                    {
                        string sql = @"
                    UPDATE NHOMMON
                    SET
                        MaNhom = @MaMoi,
                        TenNhom = @Ten,
                        MoTa = @MoTa,
                        TrangThai = @TrangThai
                    WHERE MaNhom = @MaCu";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.Add("@MaMoi", SqlDbType.VarChar, 10)
                                .Value = txtMaNhom.Text.Trim();

                            cmd.Parameters.Add("@MaCu", SqlDbType.VarChar, 10)
                                .Value = maNhomCu;

                            cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 100)
                                .Value = txtTenNhom.Text.Trim();

                            cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 255)
                                .Value = string.IsNullOrWhiteSpace(txtMt.Text)
                                ? (object)DBNull.Value
                                : txtMt.Text.Trim();

                            cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30)
                                .Value = cboTt.Text;

                            int ketQua = cmd.ExecuteNonQuery();

                            if (ketQua > 0)
                            {
                                MessageBox.Show("Cập nhật nhóm đồ uống thành công!");
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy nhóm cần sửa!");
                                return;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng chọn Thêm hoặc Sửa trước khi lưu!");
                        return;
                    }

                    dangThemMoi = false;
                    dangSua = false;
                    maNhomCu = "";

                    resetvalue();
                    Load_dgvNhom();

                    txtMaNhom.Enabled = false;
                    txtTenNhom.Enabled = false;
                    txtMt.Enabled = false;
                    cboTt.Enabled = false;
                    txtSodu.Enabled = false;

                    btnThem.Enabled = true;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    btnTt.Enabled = false;
                    btnLuu.Enabled = false;
                    btnBoqua.Enabled = false;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(
                        "Lỗi lưu dữ liệu: " + ex.Message,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void ApDungQuyen()
        {
            btnThem.Enabled = PhanQuyen.CoQuyen(2, PhanQuyen.THEM);
            btnSua.Enabled = PhanQuyen.CoQuyen(2, PhanQuyen.SUA);
            btnXoa.Enabled = PhanQuyen.CoQuyen(2, PhanQuyen.XOA);
            btnTt.Enabled = PhanQuyen.CoQuyen(2, PhanQuyen.XOA);
        }
        private void FrmQLBan_Load(object sender, EventArgs e)
        {
            ApDungQuyen();
        }
    }
}



