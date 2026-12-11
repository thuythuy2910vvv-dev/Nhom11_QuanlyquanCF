
namespace Nhom11_QuanlyquanCF.Class
{
    public static class phiendangnhap
    {
        public static int MaTaiKhoan { get; set; }

        public static string TenDangNhap { get; set; }

        public static string HoTen { get; set; }

        public static string MaVaiTro { get; set; }

        public static void DangXuat()
        {
            MaTaiKhoan = 0;
            TenDangNhap = null;
            HoTen = null;
            MaVaiTro = null;
        }
    }
}
