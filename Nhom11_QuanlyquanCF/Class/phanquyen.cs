
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF.Class
{
    public static class PhanQuyen
    {
        public static int MaTaiKhoanDangNhap
        {
            get { return phiendangnhap.MaTaiKhoan; }
        }
        public static bool LaAdmin()
        {
            return phiendangnhap.MaVaiTro == "ADM";
        }

        public static bool LaThuNgan()
        {
            return phiendangnhap.MaVaiTro == "TN";
        }

        public static bool LaNhanVienPhucVu()
        {
            return phiendangnhap.MaVaiTro == "NV";
        }

        public static bool LaQuanLyKho()
        {
            return phiendangnhap.MaVaiTro == "QLY";
        }
        public static bool LaPhaChe()
        {
            return phiendangnhap.MaVaiTro == "PC";
        }
        public static bool YeuCauAdmin()
        {
            if (!LaAdmin())
            {
                MessageBox.Show(
                    "Bạn không có quyền thực hiện chức năng này!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            return true;
        }
    }
}
