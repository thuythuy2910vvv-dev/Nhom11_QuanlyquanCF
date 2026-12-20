using Nhom11_QuanlyquanCF.Class;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static Nhom11_QuanlyquanCF.Class.Matkhauhelper;


namespace Nhom11_QuanlyquanCF._Form.QuanlyTK
{
    public partial class FrmQuanlyTK : Form
    {
        bool dangThem = false;
        public FrmQuanlyTK()
        {
            InitializeComponent();
            Load += FrmQuanlyTK_Load;

            btnThemTK.Click += btnThemTK_Click;
            btnSuaTK.Click += btnSuaTK_Click;
            btnXoaTK.Click += btnXoaTK_Click;
            btnKhoaTK.Click += btnKhoaTK_Click;
            btnDatlaiMK.Click += btnDatlaiMK_Click;
            btnTimkiem.Click += btnTimkiem_Click;
            btnLammoi.Click += btnLammoi_Click;
            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;

            dgvTaikhoan.CellClick += dgvTaikhoan_CellClick;
        }

        private void FrmQuanlyTK_Load(object sender, EventArgs e)
        {
            
            LoadVaiTro();
            LoadTrangThai();
            LoadTaiKhoan();
            KhoaNhapLieu();
        }
        // 2. LOAD VAI TRÒ
        private void LoadVaiTro()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaVaiTro", typeof(string));
            dt.Columns.Add("TenVaiTro", typeof(string));

            dt.Rows.Add("ADM", "Quản trị viên");
            dt.Rows.Add("QLY", "Quản lý");
            dt.Rows.Add("TN", "Thu ngân");
            dt.Rows.Add("NV", "Nhân viên");
            dt.Rows.Add("PC", "Pha chế");

            cboVaitro2.DataSource = dt.Copy();
            cboVaitro2.DisplayMember = "TenVaiTro";
            cboVaitro2.ValueMember = "MaVaiTro";

            DataTable dtLoc = dt.Copy();
            DataRow tatCa = dtLoc.NewRow();
            tatCa["MaVaiTro"] = "";
            tatCa["TenVaiTro"] = "Tất cả";
            dtLoc.Rows.InsertAt(tatCa, 0);

            cboVaitro1.DataSource = dtLoc;
            cboVaitro1.DisplayMember = "TenVaiTro";
            cboVaitro1.ValueMember = "MaVaiTro";

            cboVaitro1.SelectedIndex = 0;
            cboVaitro2.SelectedIndex = 0;
        }

        // 3. LOAD TRẠNG THÁI
        private void LoadTrangThai()
        {
            cboTrangthai1.Items.Clear();
            cboTrangthai1.Items.Add("Tất cả");
            cboTrangthai1.Items.Add("Hoạt động");
            cboTrangthai1.Items.Add("Đã khóa");
            cboTrangthai1.SelectedIndex = 0;

            cboTrangthai2.Items.Clear();
            cboTrangthai2.Items.Add("Hoạt động");
            cboTrangthai2.Items.Add("Đã khóa");
            cboTrangthai2.SelectedIndex = 0;
        }

        // 4. HIỂN THỊ DANH SÁCH TÀI KHOẢN
        private void LoadTaiKhoan()
        {
            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    string sql = @"
                        SELECT
                            tk.MaTaiKhoan,
                            tk.TenDangNhap,
                            tk.MatKhau,
                            tk.HoTen,
                            tk.SoDienThoai,
                            tk.Email,
                            tk.MaVaiTro,
                            vt.TenVaiTro,
                            tk.TrangThai,
                            CASE WHEN tk.TrangThai = 1
                                THEN N'Hoạt động'
                                ELSE N'Đã khóa'
                            END AS TenTrangThai,
                            tk.NgayTao
                        FROM dbo.tblTaiKhoan AS tk
                        INNER JOIN dbo.tblVaiTro AS vt
                            ON tk.MaVaiTro = vt.MaVaiTro";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTaikhoan.DataSource = dt;

                    dgvTaikhoan.Columns["MatKhau"].Visible = false;
                    dgvTaikhoan.Columns["Email"].Visible = false;
                    dgvTaikhoan.Columns["MaVaiTro"].Visible = false;
                    dgvTaikhoan.Columns["TrangThai"].Visible = false;
                    dgvTaikhoan.Columns["NgayTao"].Visible = false;

                    dgvTaikhoan.Columns["MaTaiKhoan"].HeaderText = "Mã tài khoản";
                    dgvTaikhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
                    dgvTaikhoan.Columns["HoTen"].HeaderText = "Họ tên";
                    dgvTaikhoan.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                    dgvTaikhoan.Columns["TenVaiTro"].HeaderText = "Vai trò";
                    dgvTaikhoan.Columns["TenTrangThai"].HeaderText = "Trạng thái";

                    dgvTaikhoan.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;

                    dgvTaikhoan.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect;

                    dgvTaikhoan.ReadOnly = true;
                    dgvTaikhoan.AllowUserToAddRows = false;
                    dgvTaikhoan.MultiSelect = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải tài khoản: " + ex.Message);
            }
        }

        private void dgvTaikhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTaikhoan.Rows[e.RowIndex];

            txtMaTK.Text = row.Cells["MaTaiKhoan"].Value.ToString();
            txtTenDN.Text = row.Cells["TenDangNhap"].Value.ToString();
            txtMatkhau.Text = row.Cells["MatKhau"].Value.ToString();
            txtHoten.Text = row.Cells["HoTen"].Value.ToString();
            txtSoDT.Text = row.Cells["SoDienThoai"].Value.ToString();

            cboVaitro2.SelectedValue =
                row.Cells["MaVaiTro"].Value.ToString();

            cboTrangthai2.SelectedIndex =
                Convert.ToBoolean(row.Cells["TrangThai"].Value) ? 0 : 1;
        }
        // 6. KHÓA Ô NHẬP
        private void KhoaNhapLieu()
        {
            txtMaTK.Enabled = false;
            txtTenDN.Enabled = false;
            txtMatkhau.Enabled = false;
            txtHoten.Enabled = false;
            txtSoDT.Enabled = false;

            cboVaitro2.Enabled = false;
            cboTrangthai2.Enabled = false;

            btnLuu.Enabled = false;
            btnHuy.Enabled = false;
        }

        // 7. MỞ Ô NHẬP
        private void MoNhapLieu()
        {
            txtTenDN.Enabled = true;
            txtMatkhau.Enabled = true;
            txtHoten.Enabled = true;
            txtSoDT.Enabled = true;

            cboVaitro2.Enabled = true;
            cboTrangthai2.Enabled = true;

            btnLuu.Enabled = true;
            btnHuy.Enabled = true;
        }

        // 8. XÓA TRẮNG
        private void XoaTrang()
        {
            txtMaTK.Clear();
            txtTenDN.Clear();
            txtMatkhau.Clear();
            txtHoten.Clear();
            txtSoDT.Clear();

            cboVaitro2.SelectedIndex = 0;
            cboTrangthai2.SelectedIndex = 0;
        }

        private void btnThemTK_Click(object sender, EventArgs e)
        {
            dangThem = true;

            XoaTrang();
            MoNhapLieu();

            txtTenDN.Focus();
        }

        private void btnSuaTK_Click(object sender, EventArgs e)
        {
            
            if (txtMaTK.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!");
                return;
            }

            dangThem = false;
            MoNhapLieu();

            txtTenDN.Enabled = false;
            txtMatkhau.Enabled = false;
        }
        // 11. KIỂM TRA DỮ LIỆU
        private bool KiemTraDuLieu()
        {
            if (txtTenDN.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!");
                txtTenDN.Focus();
                return false;
            }

            if (dangThem && !KiemTraMatKhau(txtMatkhau.Text, txtMatkhau))
                return false;

            if (txtHoten.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                txtHoten.Focus();
                return false;
            }

            if (txtSoDT.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!");
                txtSoDT.Focus();
                return false;
            }

            if (txtSoDT.Text.Trim().Length != 10)
            {
                MessageBox.Show("Số điện thoại phải đủ 10 chữ số!");
                txtSoDT.Focus();
                return false;
            }

            long so;
            if (!long.TryParse(txtSoDT.Text.Trim(), out so))
            {
                MessageBox.Show("Số điện thoại không hợp lệ!");
                txtSoDT.Focus();
                return false;
            }

            return true;
        }
        // Kiểm tra độ mạnh mật khẩu - dùng chung cho Thêm và Đặt lại
        private bool KiemTraMatKhau(string matKhau, TextBox txt)
        {
            string loi = null;

            if (string.IsNullOrWhiteSpace(matKhau))
                loi = "Vui lòng nhập mật khẩu!";
            else if (matKhau.Length < 8)
                loi = "Mật khẩu phải có ít nhất 8 ký tự!";
            else if (!Regex.IsMatch(matKhau, "[A-Z]"))
                loi = "Mật khẩu phải có ít nhất 1 chữ cái in hoa!";
            else if (!Regex.IsMatch(matKhau, "[a-z]"))
                loi = "Mật khẩu phải có ít nhất 1 chữ cái in thường!";
            else if (!Regex.IsMatch(matKhau, "[0-9]"))
                loi = "Mật khẩu phải có ít nhất 1 chữ số!";
            else if (!Regex.IsMatch(matKhau, @"[^a-zA-Z0-9]"))
                loi = "Mật khẩu phải có ít nhất 1 ký tự đặc biệt!";

            if (loi != null)
            {
                MessageBox.Show(loi);
                txt.Focus();
                return false;
            }
            return true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            
            if (!KiemTraDuLieu()) return;
            if (!dangThem && LaChinhMinh())
            {
                if (cboTrangthai2.SelectedIndex != 0)
                {
                    MessageBox.Show("Bạn không thể khóa chính tài khoản đang đăng nhập!");
                    return;
                }
                if (cboVaitro2.SelectedValue.ToString() != "ADM")
                {
                    MessageBox.Show("Bạn không thể tự hạ quyền của chính mình!");
                    return;
                }
            }
            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql;

                    if (dangThem)
                    {
                        sql = @"
                            INSERT INTO tblTaiKhoan
                            (TenDangNhap, MatKhau, HoTen,
                             SoDienThoai, Email, MaVaiTro,
                             TrangThai, NgayTao)
                            VALUES
                            (@TenDN, @MatKhau, @HoTen,
                             @SoDT, '', @MaVaiTro,
                             @TrangThai, GETDATE())";
                    }
                    else
                    {
                        sql = @"
                            UPDATE tblTaiKhoan
                            SET HoTen = @HoTen,
                                SoDienThoai = @SoDT,
                                MaVaiTro = @MaVaiTro,
                                TrangThai = @TrangThai
                            WHERE MaTaiKhoan = @MaTK";
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenDN", txtTenDN.Text.Trim());
                        cmd.Parameters.AddWithValue("@MatKhau", txtMatkhau.Text);
                        cmd.Parameters.AddWithValue("@HoTen", txtHoten.Text.Trim());
                        cmd.Parameters.AddWithValue("@SoDT", txtSoDT.Text.Trim());

                        cmd.Parameters.Add("@MaVaiTro", SqlDbType.VarChar, 3).Value =
                            cboVaitro2.SelectedValue.ToString();

                        cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value =
                            cboTrangthai2.SelectedIndex == 0;

                        if (!dangThem)
                        {
                            cmd.Parameters.AddWithValue("@MaTK",
                                Convert.ToInt32(txtMaTK.Text));
                        }

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(dangThem
                    ? "Thêm tài khoản thành công!"
                    : "Sửa tài khoản thành công!");

                LoadTaiKhoan();
                XoaTrang();
                KhoaNhapLieu();
                dangThem = false;
                return;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    MessageBox.Show("Tên đăng nhập đã tồn tại!");
                else
                    MessageBox.Show("Lỗi SQL: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private bool LaChinhMinh()
        {
            return int.TryParse(txtMaTK.Text, out int ma)
                && ma == PhanQuyen.MaTaiKhoanDangNhap;
        }
        private void btnKhoaTK_Click(object sender, EventArgs e)
        {
            
            if (txtMaTK.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tài khoản!");
                return;
            }
            if (LaChinhMinh())
            {
                MessageBox.Show("Bạn không thể khóa chính tài khoản đang đăng nhập!");
                return;
            }

            bool trangThaiHienTai =
                cboTrangthai2.SelectedIndex == 0;

            bool trangThaiMoi = !trangThaiHienTai;

            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        UPDATE tblTaiKhoan
                        SET TrangThai = @TrangThai
                        WHERE MaTaiKhoan = @MaTK";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TrangThai", trangThaiMoi);
                        cmd.Parameters.AddWithValue("@MaTK", Convert.ToInt32(txtMaTK.Text));

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(trangThaiMoi
                    ? "Mở khóa tài khoản thành công!"
                    : "Khóa tài khoản thành công!");

                LoadTaiKhoan();
                XoaTrang();
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        // 14. XÓA TÀI KHOẢN (KHÓA THAY VÌ XÓA VĨNH VIỄN)
        private void btnXoaTK_Click(object sender, EventArgs e)
        {
            
            
            if (txtMaTK.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!");
                return;
            }
            if (LaChinhMinh())
            {
                MessageBox.Show("Bạn không thể xóa chính tài khoản đang đăng nhập!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn ngừng sử dụng tài khoản này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = Database.GetConnection())
                    {
                        conn.Open();

                        string sql = @"
                            UPDATE tblTaiKhoan
                            SET TrangThai = 0
                            WHERE MaTaiKhoan = @MaTK";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@MaTK",
                                Convert.ToInt32(txtMaTK.Text));

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Đã ngừng sử dụng tài khoản!");
                    LoadTaiKhoan();
                    XoaTrang();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnDatlaiMK_Click(object sender, EventArgs e)
        {

            // Kiểm tra tài khoản được chọn
            if (!int.TryParse(txtMaTK.Text, out int maTK))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần đổi mật khẩu!");
                return;
            }

            string matKhauMoi = txtMKmoi.Text;
            string xacNhanMK = txtNhaplaiMKM.Text;

            // Kiểm tra nhập mật khẩu
            if (string.IsNullOrWhiteSpace(matKhauMoi))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!");
                txtMKmoi.Focus();
                return;
            }
            if (matKhauMoi != xacNhanMK)
            {

                MessageBox.Show("Vui lòng nhập mật khẩu mới!");
                txtMKmoi.Focus();
                return;
            }

                // Kiểm tra độ dài mật khẩu
                if (matKhauMoi.Length < 8)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 8 ký tự!");
                txtMKmoi.Focus();
                return;
            }

            // Kiểm tra chữ hoa
            if (!Regex.IsMatch(matKhauMoi, "[A-Z]"))
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 1 chữ cái in hoa!");
                txtMKmoi.Focus();
                return;
            }

            // Kiểm tra chữ thường
            if (!Regex.IsMatch(matKhauMoi, "[a-z]"))
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 1 chữ cái in thường!");
                txtMKmoi.Focus();
                return;
            }

            // Kiểm tra chữ số
            if (!Regex.IsMatch(matKhauMoi, "[0-9]"))
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 1 chữ số!");
                txtMKmoi.Focus();
                return;
            }

            // Kiểm tra ký tự đặc biệt
            if (!Regex.IsMatch(matKhauMoi, @"[^a-zA-Z0-9]"))
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 1 ký tự đặc biệt!");
                txtMKmoi.Focus();
                return;
            }

            // Kiểm tra xác nhận mật khẩu
            if (string.IsNullOrWhiteSpace(xacNhanMK))
            {
                MessageBox.Show("Vui lòng xác nhận mật khẩu!");
                txtNhaplaiMKM.Focus();
                return;
            }

            if (matKhauMoi != xacNhanMK)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                txtNhaplaiMKM.Clear();
                txtNhaplaiMKM.Focus();
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn đổi mật khẩu cho tài khoản này không?",
                "Xác nhận đổi mật khẩu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                UPDATE tblTaiKhoan
                SET MatKhau = @MatKhau
                WHERE MaTaiKhoan = @MaTK";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MatKhau", MatKhauHelper.Bam(matKhauMoi));
                        cmd.Parameters.AddWithValue("@MaTK", maTK);

                        int soDong = cmd.ExecuteNonQuery();

                        if (soDong > 0)
                        {
                            MessageBox.Show("Đặt lại mật khẩu thành công!");

                            txtMKmoi.Clear();
                            txtNhaplaiMKM.Clear();

                            LoadTaiKhoan();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản cần đổi mật khẩu!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            try
            {
                string maVT = cboVaitro1.SelectedValue?.ToString() ?? "";

                using (SqlConnection conn = Database.GetConnection())
                {
                    string sql = @"
                        SELECT
                            tk.MaTaiKhoan,
                            tk.TenDangNhap,
                            tk.MatKhau,
                            tk.HoTen,
                            tk.SoDienThoai,
                            tk.Email,
                            tk.MaVaiTro,
                            vt.TenVaiTro,
                            tk.TrangThai,
                            CASE WHEN tk.TrangThai = 1
                                THEN N'Hoạt động'
                                ELSE N'Đã khóa'
                            END AS TenTrangThai,
                            tk.NgayTao
                        FROM dbo.tblTaiKhoan AS tk
                        INNER JOIN dbo.tblVaiTro AS vt
                            ON tk.MaVaiTro = vt.MaVaiTro
                        WHERE (tk.TenDangNhap LIKE @TuKhoa
                            OR tk.HoTen LIKE @TuKhoa
                            OR CAST(tk.MaTaiKhoan AS NVARCHAR(20)) LIKE @TuKhoa)";

                    if (maVT != "")
                        sql += " AND tk.MaVaiTro = @MaVaiTro";

                    if (cboTrangthai1.SelectedIndex == 1)
                        sql += " AND tk.TrangThai = 1";
                    else if (cboTrangthai1.SelectedIndex == 2)
                        sql += " AND tk.TrangThai = 0";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TuKhoa",
                            "%" + txtTimkiem.Text.Trim() + "%");

                        if (maVT != "")
                            cmd.Parameters.Add("@MaVaiTro", SqlDbType.VarChar, 3).Value = maVT;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvTaikhoan.DataSource = dt;

                        dgvTaikhoan.Columns["MatKhau"].Visible = false;
                        dgvTaikhoan.Columns["Email"].Visible = false;
                        dgvTaikhoan.Columns["MaVaiTro"].Visible = false;
                        dgvTaikhoan.Columns["TrangThai"].Visible = false;
                        dgvTaikhoan.Columns["NgayTao"].Visible = false;

                        dgvTaikhoan.Columns["MaTaiKhoan"].HeaderText = "Mã tài khoản";
                        dgvTaikhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
                        dgvTaikhoan.Columns["HoTen"].HeaderText = "Họ tên";
                        dgvTaikhoan.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                        dgvTaikhoan.Columns["TenVaiTro"].HeaderText = "Vai trò";
                        dgvTaikhoan.Columns["TenTrangThai"].HeaderText = "Trạng thái";

                        dgvTaikhoan.AutoSizeColumnsMode =
                            DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            txtTimkiem.Clear();

            cboVaitro1.SelectedIndex = 0;
            cboTrangthai1.SelectedIndex = 0;

            LoadTaiKhoan();
            XoaTrang();
            KhoaNhapLieu();

            dangThem = false;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            XoaTrang();
            KhoaNhapLieu();

            dangThem = false;
        }
    }
}
