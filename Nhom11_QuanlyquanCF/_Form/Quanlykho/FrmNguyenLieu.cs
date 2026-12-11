using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF._Form.Quanlykho
{
    public partial class FrmNguyenLieu : Form
    {
        // Biến static dùng chung để FrmNhapKho có thể đọc và cộng tồn kho trực tiếp
        public static DataTable dtNguyenLieu;
        private string trangThaiThaoTac = ""; // "THEM" hoặc "SUA"
        public FrmNguyenLieu()
        {
            InitializeComponent();
        }
        public static void KhoiTaoDuLieuMau()
        {
            if (dtNguyenLieu != null) return;

            dtNguyenLieu = new DataTable();
            dtNguyenLieu.Columns.Add("MaNL", typeof(string));
            dtNguyenLieu.Columns.Add("TenNL", typeof(string));
            dtNguyenLieu.Columns.Add("DonViTinh", typeof(string));
            dtNguyenLieu.Columns.Add("SoLuongTon", typeof(double));
            dtNguyenLieu.Columns.Add("TonToiThieu", typeof(double));
            dtNguyenLieu.Columns.Add("TrangThai", typeof(string));

            dtNguyenLieu.Rows.Add("NL001", "Cà phê hạt Robusta", "gam", 4500, 1000, "Đang sử dụng");
            dtNguyenLieu.Rows.Add("NL002", "Sữa đặc Ngôi Sao", "ml", 400, 1000, "Đang sử dụng");
            dtNguyenLieu.Rows.Add("NL003", "Sữa tươi không đường", "ml", 3200, 1500, "Đang sử dụng");
            dtNguyenLieu.Rows.Add("NL004", "Siro Đào", "ml", 0, 500, "Đang sử dụng");
            dtNguyenLieu.Rows.Add("NL005", "Trà đen pha chế", "gam", 1200, 300, "Đang sử dụng");
            dtNguyenLieu.Rows.Add("NL006", "Ly nhựa 500ml", "cái", 250, 100, "Đang sử dụng");
        }
        private void FrmNguyenLieu_Load(object sender, EventArgs e)
        {
            KhoiTaoDuLieuMau();
            KhoiTaoComboBox();
            HienThiDuLieu(dtNguyenLieu);
            TrangThaiMacDinh();

            dgvNguyenLieu.CellClick += dgvNguyenLieu_CellClick;
            dgvNguyenLieu.CellFormatting += dgvNguyenLieu_CellFormatting;
            btnThemNL.Click += btnThemNL_Click;
            btnSuaNL.Click += btnSuaNL_Click;
            btnXoaNL.Click += btnXoaNL_Click;
            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;
            btnTimkiem.Click += btnTimkiem_Click;
            btnLammoi.Click += btnLammoi_Click;

            this.Activated += (s, ev) =>
            {
                if (trangThaiThaoTac == "")
                    HienThiDuLieu(dtNguyenLieu);
            };
        }
        private void KhoiTaoComboBox()
        {
            cboĐVT2.Items.Clear();
            cboĐVT2.Items.AddRange(new string[] { "gam", "ml", "cái", "gói", "lon" });
            cboĐVT2.DropDownStyle = ComboBoxStyle.DropDownList;

            cboTrangthai2.Items.Clear();
            cboTrangthai2.Items.AddRange(new string[] { "Đang sử dụng", "Ngừng sử dụng" });
            cboTrangthai2.DropDownStyle = ComboBoxStyle.DropDownList;

            cboĐVT1.Items.Clear();
            cboĐVT1.Items.AddRange(new string[] { "Tất cả", "gam", "ml", "cái", "gói", "lon" });
            cboĐVT1.DropDownStyle = ComboBoxStyle.DropDownList;
            cboĐVT1.SelectedIndex = 0;

            cboTrangthai1.Items.Clear();
            cboTrangthai1.Items.AddRange(new string[] { "Tất cả", "Đang sử dụng", "Ngừng sử dụng", "Sắp hết hàng" });
            cboTrangthai1.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangthai1.SelectedIndex = 0;
        }
        private void HienThiDuLieu(DataTable dt)
        {
            dgvNguyenLieu.Rows.Clear();
            int stt = 1;
            foreach (DataRow row in dt.Rows)
            {
                dgvNguyenLieu.Rows.Add(
                    stt++,
                    row["MaNL"],
                    row["TenNL"],
                    row["DonViTinh"],
                    row["SoLuongTon"],
                    row["TonToiThieu"],
                    row["TrangThai"]
                );
            }
        }
        private string SinhMaNguyenLieuMoi()
        {
            int maxSo = 0;
            foreach (DataRow row in dtNguyenLieu.Rows)
            {
                string ma = row["MaNL"].ToString();
                if (ma.StartsWith("NL") && int.TryParse(ma.Substring(2), out int so))
                {
                    if (so > maxSo) maxSo = so;
                }
            }
            return "NL" + (maxSo + 1).ToString("D3");
        }
        private void TrangThaiMacDinh()
        {
            trangThaiThaoTac = "";
            txtTenNL.Enabled = false;
            cboĐVT2.Enabled = false;
            txtTontoithieu.Enabled = false;
            cboTrangthai2.Enabled = false;

            btnThemNL.Enabled = true;
            btnSuaNL.Enabled = true;
            btnXoaNL.Enabled = true;
            btnLuu.Enabled = false;
            btnHuy.Enabled = false;
        }
        private void TrangThaiNhapLieu()
        {
            txtTenNL.Enabled = true;
            cboĐVT2.Enabled = true;
            txtTontoithieu.Enabled = true;
            cboTrangthai2.Enabled = true;

            btnThemNL.Enabled = false;
            btnSuaNL.Enabled = false;
            btnXoaNL.Enabled = false;
            btnLuu.Enabled = true;
            btnHuy.Enabled = true;
        }
        private void XoaTrangONhap()
        {
            txtMaNL.Clear();
            txtTenNL.Clear();
            cboĐVT2.SelectedIndex = 0;
            txtSoluongton.Text = "0";
            txtTontoithieu.Text = "0";
            cboTrangthai2.SelectedIndex = 0;
        }
        private void dgvNguyenLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && trangThaiThaoTac == "")
            {
                DataGridViewRow row = dgvNguyenLieu.Rows[e.RowIndex];
                txtMaNL.Text = row.Cells[1].Value?.ToString();
                txtTenNL.Text = row.Cells[2].Value?.ToString();
                cboĐVT2.Text = row.Cells[3].Value?.ToString();
                txtSoluongton.Text = row.Cells[4].Value?.ToString();
                txtTontoithieu.Text = row.Cells[5].Value?.ToString();
                cboTrangthai2.Text = row.Cells[6].Value?.ToString();
            }
        }
        private void dgvNguyenLieu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvNguyenLieu.Rows[e.RowIndex].Cells[4].Value != null)
            {
                double ton = Convert.ToDouble(dgvNguyenLieu.Rows[e.RowIndex].Cells[4].Value);
                double min = Convert.ToDouble(dgvNguyenLieu.Rows[e.RowIndex].Cells[5].Value);

                if (ton <= 0)
                    dgvNguyenLieu.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
                else if (ton <= min)
                    dgvNguyenLieu.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LemonChiffon;
            }
        }
        private void btnThemNL_Click(object sender, EventArgs e)
        {
            trangThaiThaoTac = "THEM";
            XoaTrangONhap();
            txtMaNL.Text = SinhMaNguyenLieuMoi();
            TrangThaiNhapLieu();
            txtTenNL.Focus();
        }

        private void btnSuaNL_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNL.Text))
            {
                MessageBox.Show("Vui lòng chọn một nguyên liệu trên bảng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            trangThaiThaoTac = "SUA";
            TrangThaiNhapLieu();
            txtTenNL.Focus();
        }

        private void btnXoaNL_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNL.Text))
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa nguyên liệu [{txtTenNL.Text}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (DataRow row in dtNguyenLieu.Rows)
                {
                    if (row["MaNL"].ToString() == txtMaNL.Text)
                    {
                        dtNguyenLieu.Rows.Remove(row);
                        break;
                    }
                }
                HienThiDuLieu(dtNguyenLieu);
                XoaTrangONhap();
                MessageBox.Show("Đã xóa nguyên liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string tenMoi = txtTenNL.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenMoi))
            {
                MessageBox.Show("Tên nguyên liệu không được để trống!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenNL.Focus();
                return;
            }
            if (!double.TryParse(txtTontoithieu.Text, out double tonMin) || tonMin < 0)
            {
                MessageBox.Show("Mức tồn tối thiểu phải là số lớn hơn hoặc bằng 0!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTontoithieu.Focus();
                return;
            }
            foreach (DataRow row in dtNguyenLieu.Rows)
            {
                if (row["TenNL"].ToString().Equals(tenMoi, StringComparison.OrdinalIgnoreCase) &&
                    row["MaNL"].ToString() != txtMaNL.Text)
                {
                    MessageBox.Show("Tên nguyên liệu này đã tồn tại!", "Cảnh báo trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenNL.Focus();
                    return;
                }
            }
            if (trangThaiThaoTac == "THEM")
            {
                dtNguyenLieu.Rows.Add(txtMaNL.Text, tenMoi, cboĐVT1.Text, 0, tonMin, cboTrangthai1.Text);
                MessageBox.Show("Thêm nguyên liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (trangThaiThaoTac == "SUA")
            {
                foreach (DataRow row in dtNguyenLieu.Rows)
                {
                    if (row["MaNL"].ToString() == txtMaNL.Text)
                    {
                        row["TenNL"] = tenMoi;
                        row["DonViTinh"] = cboĐVT2.Text;
                        row["TonToiThieu"] = tonMin;
                        row["TrangThai"] = cboTrangthai2.Text;
                        break;
                    }
                }
                MessageBox.Show("Cập nhật thông tin nguyên liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            HienThiDuLieu(dtNguyenLieu);
            TrangThaiMacDinh();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            XoaTrangONhap();
            TrangThaiMacDinh();
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimkiem.Text.Trim().ToLower();
            string dvt = cboĐVT1.Text;
            string trangThai = cboTrangthai1.Text;

            DataTable dtLoc = dtNguyenLieu.Clone();
            foreach (DataRow row in dtNguyenLieu.Rows)
            {
                bool khopTen = row["MaNL"].ToString().ToLower().Contains(tuKhoa) ||
                               row["TenNL"].ToString().ToLower().Contains(tuKhoa);
                bool khopDVT = (dvt == "Tất cả") || (row["DonViTinh"].ToString() == dvt);
                bool khopTT = true;

                if (trangThai == "Sắp hết hàng")
                    khopTT = Convert.ToDouble(row["SoLuongTon"]) <= Convert.ToDouble(row["TonToiThieu"]);
                else if (trangThai != "Tất cả")
                    khopTT = row["TrangThai"].ToString() == trangThai;

                if (khopTen && khopDVT && khopTT)
                    dtLoc.ImportRow(row);
            }
            HienThiDuLieu(dtLoc);
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            txtTimkiem.Clear();
            cboĐVT1.SelectedIndex = 0;
            cboTrangthai1.SelectedIndex = 0;
            HienThiDuLieu(dtNguyenLieu);
            XoaTrangONhap();
            TrangThaiMacDinh();
        }
    }
}
