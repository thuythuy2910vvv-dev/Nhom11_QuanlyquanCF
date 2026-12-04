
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
    }
}
