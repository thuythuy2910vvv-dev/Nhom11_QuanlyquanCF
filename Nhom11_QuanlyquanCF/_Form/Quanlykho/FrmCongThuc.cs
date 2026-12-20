using Nhom11_QuanlyquanCF.Class;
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
    public partial class FrmCongThuc : Form
    {
        private DataTable dtDoUong;
        public static DataTable dtCongThuc;
        private string trangThaiThaoTac = ""; // "THEM" hoặc "SUA"
        public FrmCongThuc()
        {
            InitializeComponent();
        }
        public static void KhoiTaoDuLieuCongThucMau()
        {
            if (dtCongThuc != null) return;

            dtCongThuc = new DataTable();
            dtCongThuc.Columns.Add("MaDU", typeof(string));
            dtCongThuc.Columns.Add("MaNL", typeof(string));
            dtCongThuc.Columns.Add("DinhLuong", typeof(double));

            // Cà phê đen đá (SP001)
            dtCongThuc.Rows.Add("SP001", "NL001", 25);
            dtCongThuc.Rows.Add("SP001", "NL006", 1);

            // Cà phê sữa đá (SP002)
            dtCongThuc.Rows.Add("SP002", "NL001", 25);
            dtCongThuc.Rows.Add("SP002", "NL002", 35);
            dtCongThuc.Rows.Add("SP002", "NL006", 1);

            // Bạc xỉu (SP003)
            dtCongThuc.Rows.Add("SP003", "NL001", 20);
            dtCongThuc.Rows.Add("SP003", "NL002", 40);
            dtCongThuc.Rows.Add("SP003", "NL003", 80);
            dtCongThuc.Rows.Add("SP003", "NL006", 1);

            // Trà đào cam sả (SP004)
            dtCongThuc.Rows.Add("SP004", "NL005", 15);
            dtCongThuc.Rows.Add("SP004", "NL004", 30);
            dtCongThuc.Rows.Add("SP004", "NL006", 1);
        }
        private void FrmCongThuc_Load(object sender, EventArgs e)
        {
           FrmNguyenLieu.KhoiTaoDuLieuMau();
            KhoiTaoDuLieuDoUongVaCongThuc();

            NapComboBoxDoUong();
            NapComboBoxNguyenLieu();

            // Gắn sự kiện cho các control
            cboChonDU.SelectedIndexChanged += cboChonDU_SelectedIndexChanged;
            cboNguyenLieu.SelectedIndexChanged += cboNguyenLieu_SelectedIndexChanged;
            dgvCongthuc.CellClick += dgvCongthuc_CellClick;

            btnThemNL.Click += btnThemNL_Click;
            btnSuadinhluong.Click += btnSuadinhluong_Click;
            btnXoaCT.Click += btnXoaCT_Click;
            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;
            btnLammoi.Click += btnLammoi_Click;

            // Tự động làm mới danh sách nguyên liệu khi quay lại từ FrmNguyenLieu
            this.Activated += (s, ev) =>
            {
                if (trangThaiThaoTac == "")
                    NapComboBoxNguyenLieu();
            };

            if (cboChonDU.Items.Count > 0)
            {
                cboChonDU.SelectedIndex = 0;
                cboChonDU_SelectedIndexChanged(null, null);
            }

            TrangThaiMacDinh();
        }

        private void KhoiTaoDuLieuDoUongVaCongThuc()
        {
            // 1. Danh mục đồ uống mẫu
            dtDoUong = new DataTable();
            dtDoUong.Columns.Add("MaDU", typeof(string));
            dtDoUong.Columns.Add("TenDU", typeof(string));
            dtDoUong.Columns.Add("GiaBan", typeof(decimal));

            dtDoUong.Rows.Add("SP001", "Cà phê đen đá", 20000);
            dtDoUong.Rows.Add("SP002", "Cà phê sữa đá", 25000);
            dtDoUong.Rows.Add("SP003", "Bạc xỉu", 29000);
            dtDoUong.Rows.Add("SP004", "Trà đào cam sả", 35000);
            dtDoUong.Rows.Add("SP005", "Trà sữa truyền thống", 32000);

            // 2. Bảng công thức pha chế
            if (dtCongThuc == null)
            {
                dtCongThuc = new DataTable();
                dtCongThuc.Columns.Add("MaDU", typeof(string));
                dtCongThuc.Columns.Add("MaNL", typeof(string));
                dtCongThuc.Columns.Add("DinhLuong", typeof(double));

                // Cà phê đen đá
                dtCongThuc.Rows.Add("SP001", "NL001", 25);
                dtCongThuc.Rows.Add("SP001", "NL006", 1);

                // Cà phê sữa đá
                dtCongThuc.Rows.Add("SP002", "NL001", 25);
                dtCongThuc.Rows.Add("SP002", "NL002", 35);
                dtCongThuc.Rows.Add("SP002", "NL006", 1);

                // Bạc xỉu
                dtCongThuc.Rows.Add("SP003", "NL001", 20);
                dtCongThuc.Rows.Add("SP003", "NL002", 40);
                dtCongThuc.Rows.Add("SP003", "NL003", 80);
                dtCongThuc.Rows.Add("SP003", "NL006", 1);

                // Trà đào cam sả
                dtCongThuc.Rows.Add("SP004", "NL005", 15);
                dtCongThuc.Rows.Add("SP004", "NL004", 30);
                dtCongThuc.Rows.Add("SP004", "NL006", 1);
            }
        }

        private void NapComboBoxDoUong()
        {
            cboChonDU.DataSource = dtDoUong;
            cboChonDU.DisplayMember = "TenDU";
            cboChonDU.ValueMember = "MaDU";
            cboChonDU.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void NapComboBoxNguyenLieu()
        {
            string maDangChon = cboNguyenLieu.SelectedValue?.ToString();

            DataView dv = new DataView(FrmNguyenLieu.dtNguyenLieu);
            dv.RowFilter = "TrangThai = 'Đang sử dụng'";

            cboNguyenLieu.DataSource = dv;
            cboNguyenLieu.DisplayMember = "TenNL";
            cboNguyenLieu.ValueMember = "MaNL";
            cboNguyenLieu.DropDownStyle = ComboBoxStyle.DropDownList;

            if (!string.IsNullOrEmpty(maDangChon))
                cboNguyenLieu.SelectedValue = maDangChon;
            else if (cboNguyenLieu.Items.Count > 0)
                cboNguyenLieu.SelectedIndex = 0;

            cboNguyenLieu_SelectedIndexChanged(null, null);
        }

        private void HienThiCongThucTheoDoUong(string maDU)
        {
            dgvCongthuc.Rows.Clear();
            int stt = 1;

            foreach (DataRow ct in dtCongThuc.Rows)
            {
                if (ct["MaDU"].ToString() == maDU)
                {
                    string maNL = ct["MaNL"].ToString();
                    string tenNL = "";
                    string dvt = "";

                    foreach (DataRow nl in FrmNguyenLieu.dtNguyenLieu.Rows)
                    {
                        if (nl["MaNL"].ToString() == maNL)
                        {
                            tenNL = nl["TenNL"].ToString();
                            dvt = nl["DonViTinh"].ToString();
                            break;
                        }
                    }

                    // Đúng thứ tự 5 cột trên lưới: STT | Mã NL | Tên NL | Định lượng | Đơn vị tính
                    dgvCongthuc.Rows.Add(
                        stt++,
                        maNL,
                        tenNL,
                        ct["DinhLuong"],
                        dvt
                    );
                }
            }
        }

        private void TrangThaiMacDinh()
        {
            trangThaiThaoTac = "";
            cboChonDU.Enabled = true;
            cboNguyenLieu.Enabled = false;
            txtĐinhluong.Enabled = false;

            btnThemNL.Enabled = true;
            btnSuadinhluong.Enabled = true;
            btnXoaCT.Enabled = true;
            btnLuu.Enabled = false;
            btnHuy.Enabled = false;
        }

        private void TrangThaiNhapLieu(bool choPhepChonNguyenLieu)
        {
            cboChonDU.Enabled = false; // Khóa chọn đồ uống khi đang thao tác thêm/sửa
            cboNguyenLieu.Enabled = choPhepChonNguyenLieu;
            txtĐinhluong.Enabled = true;

            btnThemNL.Enabled = false;
            btnSuadinhluong.Enabled = false;
            btnXoaCT.Enabled = false;
            btnLuu.Enabled = true;
            btnHuy.Enabled = true;
        }

        private void XoaTrangONhap()
        {
            txtĐinhluong.Clear();
            if (cboNguyenLieu.Items.Count > 0)
            {
                cboNguyenLieu.SelectedIndex = 0;
                cboNguyenLieu_SelectedIndexChanged(null, null);
            }
        }

        private void cboChonDU_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboChonDU.SelectedItem is DataRowView drv)
            {
                string maDU = drv["MaDU"].ToString();
                string tenDU = drv["TenDU"].ToString();
                decimal giaBan = Convert.ToDecimal(drv["GiaBan"]);

                txtGiaban.Text = giaBan.ToString("N0") + " VNĐ";
                txtTenmon.Text = tenDU;

                HienThiCongThucTheoDoUong(maDU);
                XoaTrangONhap();
            }
        }

        private void cboNguyenLieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboNguyenLieu.SelectedItem is DataRowView drv)
            {
                txtĐVT.Text = drv["DonViTinh"].ToString();
            }
        }

        private void dgvCongthuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && trangThaiThaoTac == "")
            {
                DataGridViewRow row = dgvCongthuc.Rows[e.RowIndex];
                cboNguyenLieu.SelectedValue = row.Cells[1].Value?.ToString();
                txtĐinhluong.Text = row.Cells[3].Value?.ToString();
                txtĐVT.Text = row.Cells[4].Value?.ToString();
            }
        }

        private void btnThemNL_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(8, PhanQuyen.THEM))
            {
                MessageBox.Show("Bạn không có quyền này!");
                return;
            }
            if (cboChonDU.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đồ uống trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            trangThaiThaoTac = "THEM";
            XoaTrangONhap();
            TrangThaiNhapLieu(true); // Cho phép chọn nguyên liệu mới
            cboNguyenLieu.Focus();
        }

        private void btnSuadinhluong_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(8, PhanQuyen.SUA))
            {
                MessageBox.Show("Bạn không có quyền này!");
                return;
            }
            if (dgvCongthuc.CurrentRow == null || dgvCongthuc.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn một nguyên liệu trong bảng công thức để sửa định lượng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            trangThaiThaoTac = "SUA";
            TrangThaiNhapLieu(false); // Khóa tên nguyên liệu, chỉ cho sửa số lượng định lượng
            txtĐinhluong.Focus();
            txtĐinhluong.SelectAll();
        }

        private void btnXoaCT_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(8, PhanQuyen.XOA))
            {
                MessageBox.Show("Bạn không có quyền này!");
                return;
            }
            if (cboChonDU.SelectedValue == null) return;

            if (dgvCongthuc.CurrentRow == null || dgvCongthuc.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần xóa khỏi công thức!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDU = cboChonDU.SelectedValue.ToString();
            string maNL = dgvCongthuc.CurrentRow.Cells[1].Value.ToString();
            string tenNL = dgvCongthuc.CurrentRow.Cells[2].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc muốn xóa [{tenNL}] khỏi công thức của món [{txtTenmon.Text}]?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (DataRow row in dtCongThuc.Rows)
                {
                    if (row["MaDU"].ToString() == maDU && row["MaNL"].ToString() == maNL)
                    {
                        dtCongThuc.Rows.Remove(row);
                        break;
                    }
                }

                HienThiCongThucTheoDoUong(maDU);
                XoaTrangONhap();
                MessageBox.Show("Đã xóa nguyên liệu khỏi công thức!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            XoaTrangONhap();
            TrangThaiMacDinh();
            if (cboChonDU.SelectedValue != null)
            {
                HienThiCongThucTheoDoUong(cboChonDU.SelectedValue.ToString());
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(8, PhanQuyen.XACNHAN))
            {
                MessageBox.Show("Bạn không có quyền này!");
                return;
            }
            if (cboChonDU.SelectedValue == null || cboNguyenLieu.SelectedValue == null) return;

            if (!double.TryParse(txtĐinhluong.Text, out double dinhLuong) || dinhLuong <= 0)
            {
                MessageBox.Show("Định lượng phải là số lớn hơn 0!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtĐinhluong.Focus();
                return;
            }

            string maDU = cboChonDU.SelectedValue.ToString();
            string maNL = cboNguyenLieu.SelectedValue.ToString();

            if (trangThaiThaoTac == "THEM")
            {
                // Kiểm tra trùng nguyên liệu trong cùng 1 món
                foreach (DataRow row in dtCongThuc.Rows)
                {
                    if (row["MaDU"].ToString() == maDU && row["MaNL"].ToString() == maNL)
                    {
                        MessageBox.Show("Nguyên liệu này đã có trong công thức của món!\nVui lòng chọn nguyên liệu khác hoặc dùng chức năng 'Sửa định lượng'.",
                            "Trùng nguyên liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cboNguyenLieu.Focus();
                        return;
                    }
                }

                dtCongThuc.Rows.Add(maDU, maNL, dinhLuong);
                MessageBox.Show("Đã thêm nguyên liệu vào công thức thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (trangThaiThaoTac == "SUA")
            {
                foreach (DataRow row in dtCongThuc.Rows)
                {
                    if (row["MaDU"].ToString() == maDU && row["MaNL"].ToString() == maNL)
                    {
                        row["DinhLuong"] = dinhLuong;
                        break;
                    }
                }
                MessageBox.Show("Cập nhật định lượng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            HienThiCongThucTheoDoUong(maDU);
            XoaTrangONhap();
            TrangThaiMacDinh();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            XoaTrangONhap();
            TrangThaiMacDinh();
        }
        private void ApDungQuyen()
        {
            btnLuu.Enabled = PhanQuyen.CoQuyen(8, PhanQuyen.XACNHAN);
            btnThemNL.Enabled = PhanQuyen.CoQuyen(8, PhanQuyen.THEM);
            btnXoaCT.Enabled = PhanQuyen.CoQuyen(8, PhanQuyen.XOA);
            btnSuadinhluong.Enabled = PhanQuyen.CoQuyen(8, PhanQuyen.SUA);
        }

        private void FrmQLBan_Load(object sender, EventArgs e)
        {
            ApDungQuyen();
        }
    }
}
