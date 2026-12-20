
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF.Class
{
    public static class PhanQuyen
    {
        public static int MaTaiKhoanDangNhap
        {
            get { return phiendangnhap.MaTaiKhoan; }
        }
        //public static bool LaAdmin()
        //{
        //    return phiendangnhap.MaVaiTro == "ADM";
        //}

        //public static bool LaThuNgan()
        //{
        //    return phiendangnhap.MaVaiTro == "TN";
        //}

        //public static bool LaNhanVienPhucVu()
        //{
        //    return phiendangnhap.MaVaiTro == "NV";
        //}

        //public static bool LaQuanLyKho()
        //{
        //    return phiendangnhap.MaVaiTro == "QLY";
        //}
        //public static bool LaPhaChe()
        //{
        //    return phiendangnhap.MaVaiTro == "PC";
        //}
        // Loại quyền*/
        public const int XEM = 0, THEM = 1, SUA = 2, XOA = 3, XACNHAN = 4;

        private static Dictionary<int, bool[]> dsQuyen = new Dictionary<int, bool[]>();

        // Gọi 1 lần sau khi đăng nhập (hoặc đầu FrmTrangchu)
        public static void TaiPhanQuyen()
        {
            dsQuyen.Clear();

            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT MaChucNang, DuocXem, DuocThem,
                           DuocSua, DuocXoa, DuocXacNhan
                    FROM tblPhanQuyen
                    WHERE MaVaiTro = @MaVaiTro";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaVaiTro", SqlDbType.VarChar, 3).Value =
                        phiendangnhap.MaVaiTro;

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            dsQuyen[Convert.ToInt32(rd[0])] = new bool[]
                            {
                                Convert.ToBoolean(rd[1]),
                                Convert.ToBoolean(rd[2]),
                                Convert.ToBoolean(rd[3]),
                                Convert.ToBoolean(rd[4]),
                                Convert.ToBoolean(rd[5])
                            };
                        }
                    }
                }
            }
        }

        // Kiểm tra quyền: PhanQuyen.CoQuyen(4, PhanQuyen.THEM)
        public static bool CoQuyen(int maChucNang, int loaiQuyen = XEM)
        {
            return dsQuyen.ContainsKey(maChucNang) && dsQuyen[maChucNang][loaiQuyen];
        }
        //public static bool YeuCauAdmin()
        //{
        //    if (!LaAdmin())
        //    {
        //        MessageBox.Show(
        //            "Bạn không có quyền thực hiện chức năng này!",
        //            "Thông báo",
        //            MessageBoxButtons.OK,
        //            MessageBoxIcon.Warning
        //        );
        //        return false;
        //    }

        //    return true;
        //}
    }
}
