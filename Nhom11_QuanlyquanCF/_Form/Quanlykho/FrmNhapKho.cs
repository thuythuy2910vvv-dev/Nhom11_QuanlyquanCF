using Nhom11_QuanlyquanCF.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF._Form.Quanlykho
{
    public partial class FrmNhapKho : Form
    {
        private DataTable dtPhieuNhap;
        private DataTable dtChiTietPhieuNhap;
        private DataTable dtChiTietTam;
        public FrmNhapKho()
        {
            InitializeComponent();
            CauHinhDgvChiTietNhap();
        }

        private void CauHinhDgvChiTietNhap()
        {
            dgvChiTietNhap.Columns.Clear();
            dgvChiTietNhap.AutoGenerateColumns = false;
            dgvChiTietNhap.AllowUserToAddRows = false;
            dgvChiTietNhap.ReadOnly = true;
            dgvChiTietNhap.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietNhap.MultiSelect = false;
            dgvChiTietNhap.RowHeadersVisible = false;
            dgvChiTietNhap.DefaultCellStyle.SelectionForeColor = Color.FromArgb(150, 118, 94);

            string[] tenCot = {
        "STT", "MaNL", "TenNL", "DonViTinh",
        "SoLuong", "DonGia", "ThanhTien"
    };

            string[] tieuDe = {
        "STT", "Mã nguyên liệu", "Tên nguyên liệu",
        "Đơn vị tính", "Số lượng", "Đơn giá", "Thành tiền"
    };

            for (int i = 0; i < tenCot.Length; i++)
            {
                dgvChiTietNhap.Columns.Add(tenCot[i], tieuDe[i]);
            }
        }
        private void FrmNhapKho_Load(object sender, EventArgs e)
        {
            FrmNguyenLieu.KhoiTaoDuLieuMau();
            KhoiTaoCacBangPhieuNhap();
            NapDanhSachNhaCungCap();
            NapComboBoxNguyenLieu();
            TaoPhieuMoi();

            // Giữ lại duy nhất sự kiện này vì Designer chưa gắn
            this.Activated += (s, ev) => NapComboBoxNguyenLieu();
        }
        private void KhoiTaoCacBangPhieuNhap()
        {
            // Bảng lưu danh sách phiếu nhập đã chốt
            dtPhieuNhap = new DataTable();
            dtPhieuNhap.Columns.Add("MaPN", typeof(string));
            dtPhieuNhap.Columns.Add("NgayNhap", typeof(DateTime));
            dtPhieuNhap.Columns.Add("NhanVien", typeof(string));
            dtPhieuNhap.Columns.Add("NhaCungCap", typeof(string));
            dtPhieuNhap.Columns.Add("TongTien", typeof(decimal));
            dtPhieuNhap.Columns.Add("GhiChu", typeof(string));

            // Bảng lưu chi tiết của các phiếu nhập đã chốt
            dtChiTietPhieuNhap = new DataTable();
            dtChiTietPhieuNhap.Columns.Add("MaPN", typeof(string));
            dtChiTietPhieuNhap.Columns.Add("MaNL", typeof(string));
            dtChiTietPhieuNhap.Columns.Add("TenNL", typeof(string));
            dtChiTietPhieuNhap.Columns.Add("DonViTinh", typeof(string));
            dtChiTietPhieuNhap.Columns.Add("SoLuong", typeof(double));
            dtChiTietPhieuNhap.Columns.Add("DonGia", typeof(decimal));
            dtChiTietPhieuNhap.Columns.Add("ThanhTien", typeof(decimal));

            // Bảng giỏ hàng tạm cho phiếu đang lập trên màn hình
            dtChiTietTam = dtChiTietPhieuNhap.Clone();
        }
        private void NapDanhSachNhaCungCap()
        {
            cboNhaCungCap.Items.Clear();
            cboNhaCungCap.Items.AddRange(new string[] {
                "Đại lý Cà phê Trung Nguyên",
                "Công ty Sữa Vinamilk",
                "Kho Nguyên liệu Pha chế Hà Nội",
                "Mua lẻ ngoài thị trường"
            });
            cboNhaCungCap.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhaCungCap.SelectedIndex = 0;
        }
        private void NapComboBoxNguyenLieu()
        {
            string maDangChon = cboNguyenLieu.SelectedValue?.ToString();

            DataView dv = new DataView(FrmNguyenLieu.dtNguyenLieu);
            dv.RowFilter = "TrangThai = 'Đang sử dụng'";

            cboNguyenLieu.DisplayMember = "TenNL";
            cboNguyenLieu.ValueMember = "MaNL";
            cboNguyenLieu.DataSource = dv;
            cboNguyenLieu.DropDownStyle = ComboBoxStyle.DropDownList;

            if (!string.IsNullOrEmpty(maDangChon))
                cboNguyenLieu.SelectedValue = maDangChon;
            else if (cboNguyenLieu.Items.Count > 0)
                cboNguyenLieu.SelectedIndex = 0;

            cboNguyenLieu_SelectedIndexChanged(null, null);
        }
        private void TaoPhieuMoi()
        {
            txtMaPhieu.Text = "PN" + DateTime.Now.ToString("yyyyMMddHHmmss");
            mskNgayNhap.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtNhanVien.Text = "Admin";
            txtGhiChu.Clear();
            dtChiTietTam.Rows.Clear();
            HienThiChiTietLenLuoi();
            XoaTrangONhapNL();
        }
        private void XoaTrangONhapNL()
        {
            txtSoluong.Clear();
            txtDongia.Clear();
            if (cboNguyenLieu.Items.Count > 0)
            {
                cboNguyenLieu.SelectedIndex = 0;
                cboNguyenLieu_SelectedIndexChanged(null, null);
            }
        }
        private decimal TinhTongTienPhieu()
        {
            decimal tongTien = 0;
            foreach (DataRow row in dtChiTietTam.Rows)
            {
                tongTien += Convert.ToDecimal(row["ThanhTien"]);
            }
            return tongTien;
        }
        private void HienThiChiTietLenLuoi()
        {
            dgvChiTietNhap.Rows.Clear();

            int stt = 1;

            foreach (DataRow row in dtChiTietTam.Rows)
            {
                dgvChiTietNhap.Rows.Add(
                    stt++,
                    row["MaNL"],
                    row["TenNL"],
                    row["DonViTinh"],
                    row["SoLuong"],
                    Convert.ToDecimal(row["DonGia"]).ToString("N0"),
                    Convert.ToDecimal(row["ThanhTien"]).ToString("N0")
                );
            }

            txtTongTien.Text =
                TinhTongTienPhieu().ToString("N0") + " VNĐ";
        }
        private void cboNguyenLieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboNguyenLieu.SelectedItem is DataRowView drv)
            {
                txtĐVT.Text = drv["DonViTinh"].ToString();
            }
        }
        private void dgvChiTietNhap_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvChiTietNhap.Rows[e.RowIndex];

            if (row.Cells["MaNL"].Value == null)
                return;

            cboNguyenLieu.SelectedValue =
                row.Cells["MaNL"].Value.ToString();

            txtĐVT.Text = row.Cells["DonViTinh"].Value.ToString();

            txtSoluong.Text = row.Cells["SoLuong"].Value.ToString();

            decimal donGia = Convert.ToDecimal(
                dtChiTietTam.Rows[e.RowIndex]["DonGia"]
            );

            txtDongia.Text = donGia.ToString("0.##");
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(9, PhanQuyen.THEM))
            {
                MessageBox.Show("Bạn không có quyền này!");
                return;
            }
            if (cboNguyenLieu.SelectedValue == null)
            {
                MessageBox.Show("Chưa có nguyên liệu nào để chọn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(txtSoluong.Text, out double soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng nhập phải là số lớn hơn 0!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSoluong.Focus();
                return;
            }
            if (!decimal.TryParse(txtDongia.Text, out decimal donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá nhập phải là số lớn hơn hoặc bằng 0!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDongia.Focus();
                return;
            }
            string maNL = cboNguyenLieu.SelectedValue.ToString();
            string tenNL = "";

            if (cboNguyenLieu.SelectedItem is DataRowView drv)
            {
                tenNL = drv["TenNL"].ToString();
            }
            string dvt = txtĐVT.Text;
            foreach (DataRow row in dtChiTietTam.Rows)
            {
                if (row["MaNL"].ToString() == maNL)
                {
                    double slMoi = Convert.ToDouble(row["SoLuong"]) + soLuong;
                    row["SoLuong"] = slMoi;
                    row["DonGia"] = donGia;
                    row["ThanhTien"] = (decimal)slMoi * donGia;
                    HienThiChiTietLenLuoi();
                    XoaTrangONhapNL();
                    return;
                }
            }
            decimal thanhTien = (decimal)soLuong * donGia;
            dtChiTietTam.Rows.Add(txtMaPhieu.Text, maNL, tenNL, dvt, soLuong, donGia, thanhTien);
            HienThiChiTietLenLuoi();
            XoaTrangONhapNL();
        }
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(9, PhanQuyen.SUA))
            {
                MessageBox.Show("Bạn không có quyền này!");
                return;
            }
            if (dgvChiTietNhap.CurrentRow == null || dgvChiTietNhap.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng trong bảng chi tiết phiếu nhập để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtSoluong.Text, out double soLuong) || soLuong <= 0 ||
                !decimal.TryParse(txtDongia.Text, out decimal donGia) || donGia < 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng và đơn giá hợp lệ!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string maNL = dgvChiTietNhap.CurrentRow.Cells[1].Value.ToString();
            foreach (DataRow row in dtChiTietTam.Rows)
            {
                if (row["MaNL"].ToString() == maNL)
                {
                    row["SoLuong"] = soLuong;
                    row["DonGia"] = donGia;
                    row["ThanhTien"] = (decimal)soLuong * donGia;
                    break;
                }
            }
            HienThiChiTietLenLuoi();
            XoaTrangONhapNL();
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!PhanQuyen.CoQuyen(9, PhanQuyen.XOA))
            {
                MessageBox.Show("Bạn không có quyền này!");
                return;
            }
            if (dgvChiTietNhap.CurrentRow == null || dgvChiTietNhap.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa khỏi phiếu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNL = dgvChiTietNhap.CurrentRow.Cells[1].Value.ToString();
            foreach (DataRow row in dtChiTietTam.Rows)
            {
                if (row["MaNL"].ToString() == maNL)
                {
                    dtChiTietTam.Rows.Remove(row);
                    break;
                }
            }
            HienThiChiTietLenLuoi();
            XoaTrangONhapNL();
        }
        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (dtChiTietTam.Rows.Count == 0)
            {
                MessageBox.Show("Phiếu nhập chưa có mặt hàng nào!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal tongTien = TinhTongTienPhieu();
            DialogResult rs = MessageBox.Show(
                $"Xác nhận lưu phiếu nhập [{txtMaPhieu.Text}] với tổng tiền {tongTien:N0} VNĐ?",
                "Xác nhận nhập kho",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (rs == DialogResult.Yes)
            {
                if (!DateTime.TryParseExact(mskNgayNhap.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime ngayNhap))
                {
                    MessageBox.Show("Ngày nhập không hợp lệ! Vui lòng nhập đúng định dạng dd/MM/yyyy.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    mskNgayNhap.Focus();
                    return;
                }
                // 1. Lưu phiếu nhập
                dtPhieuNhap.Rows.Add(txtMaPhieu.Text, ngayNhap, txtNhanVien.Text, cboNhaCungCap.Text, tongTien, txtGhiChu.Text.Trim());
                // 2. Lưu chi tiết phiếu & cộng tồn kho sang bảng của FrmNguyenLieu
                foreach (DataRow ct in dtChiTietTam.Rows)
                {
                    dtChiTietPhieuNhap.ImportRow(ct);

                    string maNL = ct["MaNL"].ToString();
                    double slNhap = Convert.ToDouble(ct["SoLuong"]);
                    foreach (DataRow nl in FrmNguyenLieu.dtNguyenLieu.Rows)
                    {
                        if (nl["MaNL"].ToString() == maNL)
                        {
                            nl["SoLuongTon"] = Convert.ToDouble(nl["SoLuongTon"]) + slNhap;
                            break;
                        }
                    }
                }
                MessageBox.Show($"Đã lưu phiếu nhập [{txtMaPhieu.Text}] và cập nhật số lượng tồn thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaoPhieuMoi();
            }
        }

        private void btnHuyPhieu_Click(object sender, EventArgs e)
        {
            if (dtChiTietTam.Rows.Count > 0)
            {
                if (MessageBox.Show("Hủy bỏ phiếu nhập đang lập hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    TaoPhieuMoi();
                }
            }
            else
            {
                TaoPhieuMoi();
            }
        }
        private void ApDungQuyen()
        {
            
            btnThem.Enabled = PhanQuyen.CoQuyen(9, PhanQuyen.THEM);
            btnCapNhat.Enabled = PhanQuyen.CoQuyen(9, PhanQuyen.SUA);
            btnXoa.Enabled = PhanQuyen.CoQuyen(9, PhanQuyen.XOA);
        }

        private void FrmQLBan_Load(object sender, EventArgs e)
        {
            ApDungQuyen();
        }
    }
}
