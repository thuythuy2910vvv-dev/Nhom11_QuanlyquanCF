using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

// Đổi namespace bên dưới thành namespace trong FrmGoimon.cs của nhóm.
namespace Nhom11_QuanlyquanCF._Form.Goimon
{
    public partial class FrmGoimon
    {
        // Sửa Server cho đúng với SQL Server trên máy hoặc dùng chuỗi kết nối chung của nhóm.
        private const string ChuoiKetNoiGoiMon = @"Data Source=DESKTOP-BUOESTU\SQLEXPRESS01;Initial Catalog=QuanLyQuanCaPhe;Integrated Security=True;Encrypt=False";
        private const string ChoCheBien = "Chờ chế biến";
        private const string DaHuy = "Đã hủy";
        private int maBanGoiMon;
        private int maPhieuGoiMon;
        private bool daKhoiTaoGoiMon;
        private bool daThayDoiGoiMon;
        private readonly List<DongGoiMon> dsGoiMon = new List<DongGoiMon>();
        private readonly CultureInfo tienViet = CultureInfo.GetCultureInfo("vi-VN");

        private class DongGoiMon
        {
            public int MaCT, MaMon, SoLuong, SoLuongGoc;
            public string TenMon, TrangThai, TrangThaiGoc;
            public decimal DonGia;
        }

        // Gọi sau InitializeComponent(), từ constructor nhận mã bàn.
        private void KhoiTaoNghiepVuGoiMon(int maBan)
        {
            if (daKhoiTaoGoiMon) return;
            if (maBan <= 0) throw new ArgumentException("Mã bàn không hợp lệ.");
            daKhoiTaoGoiMon = true;
            maBanGoiMon = maBan;
            flpDanhsachmon.AutoScroll = true;
            flpDanhsachmon.FlowDirection = FlowDirection.LeftToRight;
            flpDanhsachmon.WrapContents = true;
            flpGiohang.AutoScroll = true;
            flpGiohang.FlowDirection = FlowDirection.TopDown;
            flpGiohang.WrapContents = false;
            btnCafe.Click += (s, e) => HienThiDanhMuc("Cafe");
            btnTra.Click += (s, e) => HienThiDanhMuc("Trà");
            btnNuocep.Click += (s, e) => HienThiDanhMuc("Nước ép");
            btnGiainhiet.Click += (s, e) => HienThiDanhMuc("Giải nhiệt");
            btnAnvat.Click += (s, e) => HienThiDanhMuc("Ăn vặt");
            btnXacnhan.Click += (s, e) => XacNhanGoiMon();
            btnDong.Click += (s, e) => Close();
            FormClosing += (s, e) => {
                if (daThayDoiGoiMon && MessageBox.Show("Thay đổi chưa được lưu. Bạn muốn đóng?", "Gọi món", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    e.Cancel = true;
            };
            Load += (s, e) => {
                try { TaiPhieuHienTai(); HienThiChiTietGoiMon(); HienThiDanhMuc("Cafe"); }
                catch (Exception ex) { btnXacnhan.Enabled = false; MessageBox.Show(ex.Message, "Lỗi tải phiếu"); }
            };
        }

        private string DinhDangTien(decimal tien) { return tien.ToString("N0", tienViet) + " đ"; }

        private void XoaControlDong(FlowLayoutPanel flp)
        {
            while (flp.Controls.Count > 0) flp.Controls[0].Dispose();
        }

        private void HienThiDanhMuc(string loai)
        {
            flpDanhmuc.Text = loai;
            try
            {
                XoaControlDong(flpDanhsachmon);
                using (var cn = new SqlConnection(ChuoiKetNoiGoiMon))
                using (var cmd = new SqlCommand("SELECT MaMon, TenMon, DonGia FROM dbo.Mon WHERE LoaiMon=@Loai AND TrangThai=1 ORDER BY TenMon", cn))
                {
                    cmd.Parameters.Add("@Loai", SqlDbType.NVarChar, 50).Value = loai;
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    while (rd.Read())
                    {
                        int id = rd.GetInt32(0);
                        string ten = rd.GetString(1);
                        decimal gia = rd.GetDecimal(2);
                        var nut = new Button { Width = 155, Height = 100, Margin = new Padding(7), Text = ten + "\n" + DinhDangTien(gia) + "\n+ Thêm", BackColor = Color.FromArgb(232, 219, 200), ForeColor = Color.FromArgb(100, 65, 40), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
                        nut.FlatAppearance.BorderSize = 0;
                        nut.Click += (s, e) => ThemMonVaoPhieu(id, ten, gia);
                        flpDanhsachmon.Controls.Add(nut);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi tải món"); }
        }

        private void TaiPhieuHienTai()
        {
            dsGoiMon.Clear(); maPhieuGoiMon = 0;
            using (var cn = new SqlConnection(ChuoiKetNoiGoiMon))
            {
                cn.Open();
                using (var cmd = new SqlCommand("SELECT MaPhieu FROM dbo.PhieuGoiMon WHERE MaBan=@Ban AND TrangThai=N'Đang phục vụ'", cn))
                {
                    cmd.Parameters.Add("@Ban", SqlDbType.Int).Value = maBanGoiMon;
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read()) maPhieuGoiMon = rd.GetInt32(0);
                        if (rd.Read()) throw new InvalidOperationException("Bàn có nhiều phiếu đang phục vụ. Cần kiểm tra dữ liệu.");
                    }
                }
                if (maPhieuGoiMon == 0) return;
                using (var cmd = new SqlCommand("SELECT c.MaCT,c.MaMon,m.TenMon,c.SoLuong,c.DonGia,c.TrangThai FROM dbo.ChiTietMon c JOIN dbo.Mon m ON m.MaMon=c.MaMon WHERE c.MaPhieu=@Phieu", cn))
                {
                    cmd.Parameters.Add("@Phieu", SqlDbType.Int).Value = maPhieuGoiMon;
                    using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) dsGoiMon.Add(new DongGoiMon { MaCT=rd.GetInt32(0), MaMon=rd.GetInt32(1), TenMon=rd.GetString(2), SoLuong=rd.GetInt32(3), SoLuongGoc=rd.GetInt32(3), DonGia=rd.GetDecimal(4), TrangThai=rd.GetString(5), TrangThaiGoc=rd.GetString(5) });
                }
            }
        }

        private void ThemMonVaoPhieu(int maMon, string ten, decimal gia)
        {
            var dong = dsGoiMon.FirstOrDefault(x => x.MaMon == maMon && x.TrangThai == ChoCheBien && x.DonGia == gia);
            if (dong == null) dsGoiMon.Add(new DongGoiMon { MaMon=maMon, TenMon=ten, DonGia=gia, SoLuong=1, TrangThai=ChoCheBien });
            else dong.SoLuong++;
            daThayDoiGoiMon = true;
            HienThiChiTietGoiMon();
        }

        private void BotMon(DongGoiMon dong, bool xoaHet)
        {
            if (dong.TrangThai != ChoCheBien) return;
            if (!xoaHet && dong.SoLuong > 1) dong.SoLuong--;
            else if (dong.MaCT == 0) dsGoiMon.Remove(dong);
            else { dong.TrangThai = DaHuy; dong.SoLuong = dong.SoLuongGoc; }
            daThayDoiGoiMon = true;
            HienThiChiTietGoiMon();
        }

        private Button TaoNutChiTiet(string text, int x, EventHandler click)
        {
            var b = new Button { Text=text, Left=x, Top=40, Width=32, Height=28, FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(225,210,190) };
            b.Click += click; return b;
        }

        private void HienThiChiTietGoiMon()
        {
            XoaControlDong(flpGiohang);
            int w = Math.Max(280, flpGiohang.ClientSize.Width - 30);
            foreach (var dong in dsGoiMon.Where(x => x.TrangThai != DaHuy))
            {
                var p = new Panel { Width=w, Height=110, Margin=new Padding(4), BackColor=Color.FromArgb(240,230,215) };
                p.Controls.Add(new Label { Text=dong.TenMon, Left=8, Top=5, Width=w-16, Height=30, Font=new Font("Segoe UI", 11, FontStyle.Bold) });
                p.Controls.Add(new Label { Text=DinhDangTien(dong.DonGia), Left=8, Top=44, Width=w-160 });
                p.Controls.Add(new Label { Text=dong.SoLuong.ToString(), Left=w-104, Top=44, Width=28, TextAlign=ContentAlignment.MiddleCenter });
                var tru = TaoNutChiTiet("−", w-138, (s,e) => BotMon(dong,false));
                var cong = TaoNutChiTiet("+", w-73, (s,e) => { if(dong.TrangThai==ChoCheBien) { dong.SoLuong++; daThayDoiGoiMon=true; HienThiChiTietGoiMon(); } });
                var xoa = TaoNutChiTiet("X", w-38, (s,e) => BotMon(dong,true));
                tru.Enabled = cong.Enabled = xoa.Enabled = dong.TrangThai == ChoCheBien;
                p.Controls.Add(tru); p.Controls.Add(cong); p.Controls.Add(xoa);
                p.Controls.Add(new Label { Text="Thành tiền: " + DinhDangTien(dong.DonGia*dong.SoLuong), Left=8, Top=72, Width=w-16 });
                p.Controls.Add(new Label { Text=dong.TrangThai, Left=8, Top=91, Width=w-16 });
                flpGiohang.Controls.Add(p);
            }
            lblTongtien.Text = DinhDangTien(dsGoiMon.Where(x=>x.TrangThai!=DaHuy).Sum(x=>x.DonGia*x.SoLuong));
        }

        private SqlCommand LenhGoiMon(SqlConnection cn, SqlTransaction tx, string sql)
        { return new SqlCommand(sql, cn, tx); }

        private void XacNhanGoiMon()
        {
            if (!daThayDoiGoiMon) { DialogResult=DialogResult.OK; Close(); return; }
            if (!dsGoiMon.Any(x=>x.TrangThai!=DaHuy)) { MessageBox.Show("Phiếu phải còn ít nhất một món. Nếu muốn hủy toàn bộ, dùng chức năng hủy phiếu."); return; }
            try
            {
                using (var cn = new SqlConnection(ChuoiKetNoiGoiMon))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        int phieu = 0;
                        using (var cmd = LenhGoiMon(cn,tx,"SELECT MaBan FROM dbo.Ban WITH (UPDLOCK,HOLDLOCK) WHERE MaBan=@Ban"))
                        { cmd.Parameters.Add("@Ban",SqlDbType.Int).Value=maBanGoiMon; if(cmd.ExecuteScalar()==null) throw new Exception("Bàn không tồn tại."); }
                        using (var cmd = LenhGoiMon(cn,tx,"SELECT MaPhieu FROM dbo.PhieuGoiMon WITH (UPDLOCK,HOLDLOCK) WHERE MaBan=@Ban AND TrangThai=N'Đang phục vụ'"))
                        {
                            cmd.Parameters.Add("@Ban",SqlDbType.Int).Value=maBanGoiMon;
                            using(var rd=cmd.ExecuteReader()) { if(rd.Read()) phieu=rd.GetInt32(0); if(rd.Read()) throw new Exception("Bàn có nhiều phiếu đang phục vụ."); }
                        }
                        if(phieu!=maPhieuGoiMon) throw new Exception("Phiếu đã thay đổi. Hãy đóng và mở lại bàn.");
                        if(phieu!=0)
                        {
                            int dem=0;
                            using(var cmd=LenhGoiMon(cn,tx,"SELECT MaCT,SoLuong,TrangThai,DonGia FROM dbo.ChiTietMon WITH (UPDLOCK,HOLDLOCK) WHERE MaPhieu=@P"))
                            {
                                cmd.Parameters.Add("@P",SqlDbType.Int).Value=phieu;
                                using(var rd=cmd.ExecuteReader()) while(rd.Read())
                                {
                                    var cu=dsGoiMon.FirstOrDefault(x=>x.MaCT==rd.GetInt32(0));
                                    if(cu==null || cu.SoLuongGoc!=rd.GetInt32(1) || cu.TrangThaiGoc!=rd.GetString(2) || cu.DonGia!=rd.GetDecimal(3)) throw new Exception("Chi tiết phiếu đã thay đổi. Hãy mở lại bàn.");
                                    dem++;
                                }
                            }
                            if(dem!=dsGoiMon.Count(x=>x.MaCT!=0)) throw new Exception("Chi tiết phiếu đã thay đổi. Hãy mở lại bàn.");
                        }
                        else
                        {
                            using(var cmd=LenhGoiMon(cn,tx,"INSERT INTO dbo.PhieuGoiMon(MaBan) OUTPUT INSERTED.MaPhieu VALUES(@Ban)"))
                            { cmd.Parameters.Add("@Ban",SqlDbType.Int).Value=maBanGoiMon; phieu=Convert.ToInt32(cmd.ExecuteScalar()); }
                        }
                        foreach(var d in dsGoiMon)
                        {
                            if(d.MaCT==0)
                            {
                                using(var cmd=LenhGoiMon(cn,tx,"INSERT INTO dbo.ChiTietMon(MaPhieu,MaMon,SoLuong,DonGia) SELECT @P,MaMon,@SL,@Gia FROM dbo.Mon WHERE MaMon=@M AND TrangThai=1 AND DonGia=@Gia"))
                                {
                                    cmd.Parameters.Add("@P",SqlDbType.Int).Value=phieu; cmd.Parameters.Add("@M",SqlDbType.Int).Value=d.MaMon; cmd.Parameters.Add("@SL",SqlDbType.Int).Value=d.SoLuong;
                                    var gia=cmd.Parameters.Add("@Gia",SqlDbType.Decimal); gia.Precision=18; gia.Scale=2; gia.Value=d.DonGia;
                                    if(cmd.ExecuteNonQuery()!=1) throw new Exception("Món đã ngừng bán hoặc đổi giá. Hãy mở lại bàn.");
                                }
                            }
                            else if(d.SoLuong!=d.SoLuongGoc || d.TrangThai!=d.TrangThaiGoc)
                            {
                                if(d.SoLuong>d.SoLuongGoc)
                                {
                                    using(var cmd=LenhGoiMon(cn,tx,"SELECT COUNT(*) FROM dbo.Mon WHERE MaMon=@M AND TrangThai=1 AND DonGia=@Gia"))
                                    { cmd.Parameters.Add("@M",SqlDbType.Int).Value=d.MaMon; var gia=cmd.Parameters.Add("@Gia",SqlDbType.Decimal); gia.Precision=18; gia.Scale=2; gia.Value=d.DonGia; if(Convert.ToInt32(cmd.ExecuteScalar())!=1) throw new Exception("Món đã ngừng bán hoặc đổi giá."); }
                                }
                                using(var cmd=LenhGoiMon(cn,tx,"UPDATE dbo.ChiTietMon SET SoLuong=@SL,TrangThai=@TT WHERE MaCT=@CT AND MaPhieu=@P AND TrangThai=N'Chờ chế biến'"))
                                {
                                    cmd.Parameters.Add("@SL",SqlDbType.Int).Value=d.SoLuong; cmd.Parameters.Add("@TT",SqlDbType.NVarChar,30).Value=d.TrangThai; cmd.Parameters.Add("@CT",SqlDbType.Int).Value=d.MaCT; cmd.Parameters.Add("@P",SqlDbType.Int).Value=phieu;
                                    if(cmd.ExecuteNonQuery()!=1) throw new Exception("Món không còn ở trạng thái chờ chế biến.");
                                }
                            }
                        }
                        using(var cmd=LenhGoiMon(cn,tx,"UPDATE dbo.Ban SET TrangThai=N'Đang phục vụ' WHERE MaBan=@Ban"))
                        { cmd.Parameters.Add("@Ban",SqlDbType.Int).Value=maBanGoiMon; cmd.ExecuteNonQuery(); }
                        tx.Commit();
                    }
                }
                daThayDoiGoiMon=false;
                MessageBox.Show("Xác nhận gọi món thành công!");
                DialogResult=DialogResult.OK; Close();
            }
            catch(Exception ex) { MessageBox.Show(ex.Message,"Không thể lưu phiếu"); }
        }
    }
}
