
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF.Class
{
    public static class PhanQuyen
    {
        public static bool LaAdmin()
        {
            return phiendangnhap.MaVaiTro == "1";
        }

        public static bool LaThuNgan()
        {
            return phiendangnhap.MaVaiTro == "2";
        }

        public static bool LaNhanVienPhucVu()
        {
            return phiendangnhap.MaVaiTro == "3";
        }

        public static bool LaQuanLyKho()
        {
            return phiendangnhap.MaVaiTro == "4";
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
