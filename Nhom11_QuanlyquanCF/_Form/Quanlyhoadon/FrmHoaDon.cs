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

namespace Nhom11_QuanlyquanCF._Form.Quanlyhoadon
{
    public partial class FrmHoaDon : Form
    {
        public FrmHoaDon()
        {
            InitializeComponent();
        }


        // Chuyển dữ liệu thành số
        private decimal ChuyenSangSo(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0;

            decimal result;

            decimal.TryParse(
                value.ToString(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out result
            );

            return result;
        }

        // Tính tổng tiền hóa đơn
        private void TinhTongTien()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dgvChitiethoadon.Rows)
            {
                if (row.IsNewRow)
                    continue;

                decimal soLuong =
                    ChuyenSangSo(row.Cells["SoLuong"].Value);

                decimal donGia =
                    ChuyenSangSo(row.Cells["DonGia"].Value);

                decimal thanhTien = soLuong * donGia;

                
                row.Cells["ThanhTien"].Value = thanhTien;

                tongTien += thanhTien;
            }
           
            txtTongtien.Text = tongTien.ToString("N0");
        }

        private void dgvChiTietHoaDon_CellValueChanged(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                TinhTongTien();
        }

        // Khi sửa xong một ô
        private void dgvChiTietHoaDon_CellEndEdit(
            object sender, DataGridViewCellEventArgs e)
        {
            TinhTongTien();
        }

        // Khi xóa dòng
        private void dgvChiTietHoaDon_RowsRemoved(
            object sender, DataGridViewRowsRemovedEventArgs e)
        {
            TinhTongTien();
        }

        private void DanhSoThuTu()
        {
            int stt = 1;

            foreach (DataGridViewRow row in dgvChitiethoadon.Rows)
            {
                if (!row.IsNewRow)
                {
                    row.Cells["STT"].Value = stt++;
                }
            }
        }

    }
}
