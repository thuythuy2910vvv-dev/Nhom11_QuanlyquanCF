using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF.Class
{
    public class MonGoi
    {
        public int MaDoUong;
        public int SoLuong;
    }

    public class DongNhap
    {
        public string MaNL;
        public double SoLuong;
        public decimal DonGia;
    }

    public static class NghiepVu
    {
        // ===== HÀM DÙNG CHUNG =====

        // Chạy trong transaction. Trả về null nếu OK, ngược lại trả về nội dung lỗi.
        private static string ChayGiaoDich(Action<SqlConnection, SqlTransaction> viec)
        {
            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            viec(conn, tran);
                            tran.Commit();
                            return null;
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (InvalidOperationException ex)   // lỗi nghiệp vụ do mình tự ném
            {
                return ex.Message;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    return "Không đủ nguyên liệu trong kho hoặc dữ liệu vi phạm ràng buộc!";
                if (ex.Number == 2627 || ex.Number == 2601)
                    return "Dữ liệu bị trùng (mã đã tồn tại hoặc hóa đơn đã được thanh toán)!";
                return "Lỗi CSDL: " + ex.Message;
            }
        }

        private static int Chay(SqlConnection conn, SqlTransaction tran,
            string sql, params SqlParameter[] ps)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        private static object LayGiaTri(SqlConnection conn, SqlTransaction tran,
            string sql, params SqlParameter[] ps)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddRange(ps);
                return cmd.ExecuteScalar();
            }
        }

        // Hóa đơn phải còn mở (chặn sửa/thanh toán lại hóa đơn đã đóng)
        private static void KiemTraHoaDonMo(SqlConnection conn, SqlTransaction tran, string maHoaDon)
        {
            object tt = LayGiaTri(conn, tran,
                "SELECT TrangThai FROM HoaDon WITH (UPDLOCK) WHERE MaHoaDon = @Ma",
                new SqlParameter("@Ma", maHoaDon));

            if (tt == null)
                throw new InvalidOperationException("Không tìm thấy hóa đơn!");
            if (tt.ToString() != "ChuaThanhToan")
                throw new InvalidOperationException("Hóa đơn đã thanh toán hoặc đã hủy, không thể thay đổi!");
        }

        private static void CapNhatTongTien(SqlConnection conn, SqlTransaction tran, string maHoaDon)
        {
            Chay(conn, tran, @"
                UPDATE HoaDon
                SET TongTienHang = ISNULL((SELECT SUM(ThanhTien) FROM ChiTietHoaDon
                                           WHERE MaHoaDon = @Ma AND TrangThaiCheBien <> N'DaHuy'), 0)
                WHERE MaHoaDon = @Ma;
                UPDATE HoaDon
                SET TongThanhToan = CASE WHEN TongTienHang - GiamGia < 0
                                         THEN 0 ELSE TongTienHang - GiamGia END
                WHERE MaHoaDon = @Ma;",
                new SqlParameter("@Ma", maHoaDon));
        }

        // Thêm 1 món vào hóa đơn mở của bàn (chưa có thì tạo hóa đơn mới)
        private static void ThemDong(SqlConnection conn, SqlTransaction tran,
            int maBan, int maNV, int maDoUong, int soLuong, string ghiChu)
        {
            string tenDU;
            decimal donGia;
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TenDoUong, DonGia FROM DoUong WHERE MaDoUong = @Ma", conn, tran))
            {
                cmd.Parameters.AddWithValue("@Ma", maDoUong);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                        throw new InvalidOperationException("Đồ uống không tồn tại!");
                    tenDU = r.GetString(0);
                    donGia = r.GetDecimal(1);
                }
            }

            object o = LayGiaTri(conn, tran, @"
                SELECT TOP 1 MaHoaDon FROM HoaDon WITH (UPDLOCK)
                WHERE MaBan = @Ban AND TrangThai = N'ChuaThanhToan'
                ORDER BY NgayLap DESC",
                new SqlParameter("@Ban", maBan));

            string maHD;
            if (o == null)
            {
                object max = LayGiaTri(conn, tran, @"
                    SELECT ISNULL(MAX(CAST(SUBSTRING(MaHoaDon, 3, 3) AS INT)), 0)
                    FROM HoaDon WHERE MaHoaDon LIKE 'HD[0-9][0-9][0-9]'");
                maHD = "HD" + (Convert.ToInt32(max) + 1).ToString("000");

                Chay(conn, tran,
                    "INSERT INTO HoaDon (MaHoaDon, MaBan, MaNhanVien, GhiChu) VALUES (@HD, @Ban, @NV, N'')",
                    new SqlParameter("@HD", maHD),
                    new SqlParameter("@Ban", maBan),
                    new SqlParameter("@NV", maNV));
            }
            else
            {
                maHD = o.ToString();
            }

            int daCong = Chay(conn, tran, @"
                UPDATE ChiTietHoaDon
                SET SoLuong = SoLuong + @SL, ThanhTien = (SoLuong + @SL) * DonGia
                WHERE MaHoaDon = @HD AND MaDoUong = @DU AND TrangThaiCheBien = N'ChoCheBien'",
                new SqlParameter("@SL", soLuong),
                new SqlParameter("@HD", maHD),
                new SqlParameter("@DU", maDoUong));

            if (daCong == 0)
            {
                Chay(conn, tran, @"
                    INSERT INTO ChiTietHoaDon
                        (MaCTHD, MaHoaDon, MaDoUong, TenDoUong, SoLuong, DonGia, ThanhTien, GhiChu)
                    VALUES (@CT, @HD, @DU, @Ten, @SL, @Gia, @TT, @GhiChu)",
                    new SqlParameter("@CT", "CT" + Guid.NewGuid().ToString("N").Substring(0, 10)),
                    new SqlParameter("@HD", maHD),
                    new SqlParameter("@DU", maDoUong),
                    new SqlParameter("@Ten", tenDU),
                    new SqlParameter("@SL", soLuong),
                    new SqlParameter("@Gia", donGia),
                    new SqlParameter("@TT", donGia * soLuong),
                    new SqlParameter("@GhiChu", (object)ghiChu ?? DBNull.Value));
            }

            CapNhatTongTien(conn, tran, maHD);
        }

        // ===== 1. GỌI MÓN / GỬI BẾP =====

        public static string GoiMon(int maBan, int maNV, int maDoUong, int soLuong, string ghiChu)
        {
            if (soLuong <= 0)
                return "Số lượng phải lớn hơn 0!";

            return ChayGiaoDich((conn, tran) =>
                ThemDong(conn, tran, maBan, maNV, maDoUong, soLuong, ghiChu));
        }

        // Gửi nhiều món cùng lúc + chuyển bàn sang "Đang sử dụng"
        public static string GuiBep(int maBan, int maNV, List<MonGoi> dsMon)
        {
            if (dsMon == null || dsMon.Count == 0)
                return "Chưa có món nào để gửi bếp!";

            foreach (MonGoi m in dsMon)
            {
                if (m.SoLuong <= 0)
                    return "Số lượng phải lớn hơn 0!";
            }

            return ChayGiaoDich((conn, tran) =>
            {
                foreach (MonGoi m in dsMon)
                    ThemDong(conn, tran, maBan, maNV, m.MaDoUong, m.SoLuong, null);

                Chay(conn, tran,
                    "UPDATE Ban SET TrangThai = N'Đang sử dụng' WHERE MaBan = @Ban",
                    new SqlParameter("@Ban", maBan));
            });
        }

        // Mã hóa đơn đang mở của bàn (null nếu bàn chưa có món nào)
        public static string LayHoaDonMo(int maBan)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT TOP 1 MaHoaDon FROM HoaDon
                    WHERE MaBan = @Ban AND TrangThai = N'ChuaThanhToan'
                    ORDER BY NgayLap DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@Ban", maBan);
                    object o = cmd.ExecuteScalar();
                    return o == null ? null : o.ToString();
                }
            }
        }

        // ===== 2. XÁC NHẬN CHẾ BIẾN (trừ nguyên liệu theo công thức) =====

        public static string XacNhanCheBien(string maCTHD, string maHoaDon, int maDoUong)
        {
            return ChayGiaoDich((conn, tran) =>
            {
                KiemTraHoaDonMo(conn, tran, maHoaDon);

                // Khóa dòng + kiểm tra còn "chờ chế biến" => không trừ kho 2 lần
                object sl = LayGiaTri(conn, tran, @"
                    SELECT SoLuong FROM ChiTietHoaDon WITH (UPDLOCK, ROWLOCK)
                    WHERE MaCTHD = @CT AND MaHoaDon = @HD AND MaDoUong = @DU
                      AND TrangThaiCheBien = N'ChoCheBien'",
                    new SqlParameter("@CT", maCTHD),
                    new SqlParameter("@HD", maHoaDon),
                    new SqlParameter("@DU", maDoUong));

                if (sl == null)
                    throw new InvalidOperationException("Món này đã chế biến, đã hủy hoặc không tồn tại!");

                // Thiếu nguyên liệu => CHECK (SoLuongTon >= 0) báo lỗi 547 => rollback
                Chay(conn, tran, @"
                    UPDATE nl SET nl.SoLuongTon = nl.SoLuongTon - ct.DinhLuong * @SL
                    FROM NguyenLieu nl
                    JOIN CongThuc ct ON ct.MaNL = nl.MaNL
                    WHERE ct.MaDU = @DU",
                    new SqlParameter("@SL", Convert.ToInt32(sl)),
                    new SqlParameter("@DU", maDoUong));

                Chay(conn, tran, @"
                    UPDATE ChiTietHoaDon SET TrangThaiCheBien = N'DaCheBien'
                    WHERE MaCTHD = @CT AND MaHoaDon = @HD AND MaDoUong = @DU",
                    new SqlParameter("@CT", maCTHD),
                    new SqlParameter("@HD", maHoaDon),
                    new SqlParameter("@DU", maDoUong));
            });
        }

        // Xác nhận chế biến tất cả món đang chờ của hóa đơn
        private static void CheBienTatCa(SqlConnection conn, SqlTransaction tran, string maHoaDon)
        {
            Chay(conn, tran, @"
                UPDATE nl SET nl.SoLuongTon = nl.SoLuongTon - x.Can
                FROM NguyenLieu nl
                JOIN (SELECT ct.MaNL, SUM(ct.DinhLuong * c.SoLuong) AS Can
                      FROM ChiTietHoaDon c
                      JOIN CongThuc ct ON ct.MaDU = c.MaDoUong
                      WHERE c.MaHoaDon = @HD AND c.TrangThaiCheBien = N'ChoCheBien'
                      GROUP BY ct.MaNL) x ON x.MaNL = nl.MaNL",
                new SqlParameter("@HD", maHoaDon));

            Chay(conn, tran, @"
                UPDATE ChiTietHoaDon SET TrangThaiCheBien = N'DaCheBien'
                WHERE MaHoaDon = @HD AND TrangThaiCheBien = N'ChoCheBien'",
                new SqlParameter("@HD", maHoaDon));
        }

        // Bàn không còn món nào (đã hủy hết) thì hủy hóa đơn rỗng và trả bàn về Trống
        public static void DonBanNeuHetMon(int maBan)
        {
            ChayGiaoDich((conn, tran) =>
            {
                Chay(conn, tran, @"
                    UPDATE h SET h.TrangThai = N'DaHuy'
                    FROM HoaDon h
                    WHERE h.MaBan = @Ban AND h.TrangThai = N'ChuaThanhToan'
                      AND NOT EXISTS (SELECT 1 FROM ChiTietHoaDon c
                                      WHERE c.MaHoaDon = h.MaHoaDon
                                        AND c.TrangThaiCheBien <> N'DaHuy')",
                    new SqlParameter("@Ban", maBan));

                Chay(conn, tran, @"
                    UPDATE Ban SET TrangThai = N'Trống'
                    WHERE MaBan = @Ban
                      AND NOT EXISTS (SELECT 1 FROM HoaDon
                                      WHERE MaBan = @Ban AND TrangThai = N'ChuaThanhToan')",
                    new SqlParameter("@Ban", maBan));
            });
        }

        // ===== 3. HỦY MÓN =====
        // Chưa chế biến: chỉ đánh dấu hủy. Đã chế biến: hủy + hoàn kho (hoanKho = true)
        // hoặc tính hao hụt, không cộng lại kho (hoanKho = false).

        public static string HuyMon(string maCTHD, string maHoaDon, int maDoUong, bool hoanKho)
        {
            return ChayGiaoDich((conn, tran) =>
            {
                KiemTraHoaDonMo(conn, tran, maHoaDon);

                int soLuong;
                string trangThai;
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT SoLuong, TrangThaiCheBien FROM ChiTietHoaDon WITH (UPDLOCK, ROWLOCK)
                    WHERE MaCTHD = @CT AND MaHoaDon = @HD AND MaDoUong = @DU", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@CT", maCTHD);
                    cmd.Parameters.AddWithValue("@HD", maHoaDon);
                    cmd.Parameters.AddWithValue("@DU", maDoUong);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read())
                            throw new InvalidOperationException("Không tìm thấy món cần hủy!");
                        soLuong = r.GetInt32(0);
                        trangThai = r.GetString(1);
                    }
                }

                if (trangThai == "DaHuy")
                    throw new InvalidOperationException("Món này đã được hủy rồi!");

                if (trangThai == "DaCheBien" && hoanKho)
                {
                    Chay(conn, tran, @"
                        UPDATE nl SET nl.SoLuongTon = nl.SoLuongTon + ct.DinhLuong * @SL
                        FROM NguyenLieu nl
                        JOIN CongThuc ct ON ct.MaNL = nl.MaNL
                        WHERE ct.MaDU = @DU",
                        new SqlParameter("@SL", soLuong),
                        new SqlParameter("@DU", maDoUong));
                }

                Chay(conn, tran, @"
                    UPDATE ChiTietHoaDon
                    SET TrangThaiCheBien = N'DaHuy',
                        GhiChu = ISNULL(GhiChu + N' | ', N'') + N'Hủy lúc ' + CONVERT(NVARCHAR(16), GETDATE(), 120)
                    WHERE MaCTHD = @CT AND MaHoaDon = @HD AND MaDoUong = @DU",
                    new SqlParameter("@CT", maCTHD),
                    new SqlParameter("@HD", maHoaDon),
                    new SqlParameter("@DU", maDoUong));

                CapNhatTongTien(conn, tran, maHoaDon);
            });
        }

        // ===== 4. THANH TOÁN =====

        // Thanh toán khi mọi món đã được xác nhận chế biến
        public static string ThanhToan(string maHoaDon, string phuongThuc, decimal? tienKhachDua)
        {
            return ChayGiaoDich((conn, tran) =>
                ThucHienThanhToan(conn, tran, maHoaDon, phuongThuc, tienKhachDua));
        }

        // Thanh toán 1 hóa đơn: tự xác nhận chế biến các món còn chờ (trừ kho) rồi thanh toán
        public static string ThanhToanHoaDon(string maHoaDon, string phuongThuc, decimal? tienKhachDua)
        {
            return ChayGiaoDich((conn, tran) =>
            {
                KiemTraHoaDonMo(conn, tran, maHoaDon);
                CheBienTatCa(conn, tran, maHoaDon);
                ThucHienThanhToan(conn, tran, maHoaDon, phuongThuc, tienKhachDua);
            });
        }

        private static void ThucHienThanhToan(SqlConnection conn, SqlTransaction tran,
            string maHoaDon, string phuongThuc, decimal? tienKhachDua)
        {
            KiemTraHoaDonMo(conn, tran, maHoaDon);   // chặn thanh toán lần 2

            int chuaCB = Convert.ToInt32(LayGiaTri(conn, tran,
                "SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaHoaDon = @Ma AND TrangThaiCheBien = N'ChoCheBien'",
                new SqlParameter("@Ma", maHoaDon)));
            int daCB = Convert.ToInt32(LayGiaTri(conn, tran,
                "SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaHoaDon = @Ma AND TrangThaiCheBien = N'DaCheBien'",
                new SqlParameter("@Ma", maHoaDon)));

            if (daCB == 0)
                throw new InvalidOperationException("Hóa đơn chưa có món nào được chế biến!");
            if (chuaCB > 0)
                throw new InvalidOperationException("Còn món chưa xác nhận chế biến, chưa thể thanh toán!");

            CapNhatTongTien(conn, tran, maHoaDon);

            decimal tong;
            int maBan;
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TongThanhToan, MaBan FROM HoaDon WHERE MaHoaDon = @Ma", conn, tran))
            {
                cmd.Parameters.AddWithValue("@Ma", maHoaDon);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    r.Read();
                    tong = r.GetDecimal(0);
                    maBan = r.GetInt32(1);
                }
            }

            if (tienKhachDua.HasValue && tienKhachDua.Value < tong)
                throw new InvalidOperationException("Tiền khách đưa chưa đủ!");

            object tienThua = tienKhachDua.HasValue
                ? (object)(tienKhachDua.Value - tong) : DBNull.Value;

            Chay(conn, tran, @"
                INSERT INTO ThanhToan (MaThanhToan, MaHoaDon, PhuongThuc, SoTien, TienKhachDua, TienThua)
                VALUES (@MaTT, @HD, @PT, @Tien, @Dua, @Thua)",
                new SqlParameter("@MaTT", "TT" + maHoaDon),
                new SqlParameter("@HD", maHoaDon),
                new SqlParameter("@PT", phuongThuc),
                new SqlParameter("@Tien", tong),
                new SqlParameter("@Dua", tienKhachDua.HasValue ? (object)tienKhachDua.Value : DBNull.Value),
                new SqlParameter("@Thua", tienThua));

            Chay(conn, tran,
                "UPDATE HoaDon SET TrangThai = N'DaThanhToan' WHERE MaHoaDon = @Ma",
                new SqlParameter("@Ma", maHoaDon));

            Chay(conn, tran,
                "UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = @Ban",
                new SqlParameter("@Ban", maBan));
        }

        // ===== 5. NHẬP NGUYÊN LIỆU =====

        public static string NhapNguyenLieu(string maPN, int maNV, string nhaCungCap, List<DongNhap> dong)
        {
            if (dong == null || dong.Count == 0)
                return "Phiếu nhập chưa có nguyên liệu nào!";

            return ChayGiaoDich((conn, tran) =>
            {
                Chay(conn, tran,
                    "INSERT INTO PhieuNhap (MaPN, MaNV, NhaCungCap) VALUES (@PN, @NV, @NCC)",
                    new SqlParameter("@PN", maPN),
                    new SqlParameter("@NV", maNV),
                    new SqlParameter("@NCC", (object)nhaCungCap ?? DBNull.Value));

                decimal tong = 0;
                foreach (DongNhap d in dong)
                {
                    if (d.SoLuong <= 0)
                        throw new InvalidOperationException("Số lượng nhập phải lớn hơn 0!");
                    if (d.DonGia < 0)
                        throw new InvalidOperationException("Đơn giá không được âm!");

                    decimal thanhTien = Math.Round((decimal)d.SoLuong * d.DonGia, 0);
                    tong += thanhTien;

                    Chay(conn, tran, @"
                        INSERT INTO ChiTietPhieuNhap (MaPN, MaNL, SoLuong, DonGia, ThanhTien)
                        VALUES (@PN, @NL, @SL, @Gia, @TT)",
                        new SqlParameter("@PN", maPN),
                        new SqlParameter("@NL", d.MaNL),
                        new SqlParameter("@SL", d.SoLuong),
                        new SqlParameter("@Gia", d.DonGia),
                        new SqlParameter("@TT", thanhTien));

                    int n = Chay(conn, tran,
                        "UPDATE NguyenLieu SET SoLuongTon = SoLuongTon + @SL WHERE MaNL = @NL",
                        new SqlParameter("@SL", d.SoLuong),
                        new SqlParameter("@NL", d.MaNL));

                    if (n == 0)
                        throw new InvalidOperationException("Nguyên liệu " + d.MaNL + " không tồn tại!");
                }

                Chay(conn, tran,
                    "UPDATE PhieuNhap SET TongTien = @Tong WHERE MaPN = @PN",
                    new SqlParameter("@Tong", tong),
                    new SqlParameter("@PN", maPN));
            });
        }
    }
}