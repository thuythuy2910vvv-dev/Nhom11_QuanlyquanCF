
namespace Nhom11_QuanlyquanCF._Form.Goimon
{
    partial class FrmGoimon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TableLayoutPanel tblMain;
        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.Label lblChonBan;
        private System.Windows.Forms.ComboBox cboBan;
        private System.Windows.Forms.Label lblDanhMuc;
        private System.Windows.Forms.FlowLayoutPanel flpNhomMon;
        private System.Windows.Forms.Panel pnlGiua;
        private System.Windows.Forms.Label lblDanhSachMon;
        private System.Windows.Forms.FlowLayoutPanel flpDanhSachMon;
        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Label lblChiTiet;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Button btnXacNhan;

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.tblMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.lblChonBan = new System.Windows.Forms.Label();
            this.cboBan = new System.Windows.Forms.ComboBox();
            this.lblDanhMuc = new System.Windows.Forms.Label();
            this.flpNhomMon = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlGiua = new System.Windows.Forms.Panel();
            this.lblDanhSachMon = new System.Windows.Forms.Label();
            this.flpDanhSachMon = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlPhai = new System.Windows.Forms.Panel();
            this.lblChiTiet = new System.Windows.Forms.Label();
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnThanhtoan = new System.Windows.Forms.Button();
            this.btnTamtinh = new System.Windows.Forms.Button();
            this.btnGuibep = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.tblMain.SuspendLayout();
            this.pnlTrai.SuspendLayout();
            this.pnlGiua.SuspendLayout();
            this.pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(120)))), ((int)(((byte)(95)))));
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Controls.Add(this.lblMoTa);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1482, 95);
            this.pnlHeader.TabIndex = 2;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(25, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(174, 38);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "GỌI MÓN";
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Italic);
            this.lblMoTa.ForeColor = System.Drawing.Color.White;
            this.lblMoTa.Location = new System.Drawing.Point(28, 55);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(384, 21);
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Chọn bàn, chọn món và thêm vào phiếu gọi món";
            // 
            // tblMain
            // 
            this.tblMain.ColumnCount = 3;
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 205F));
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tblMain.Controls.Add(this.pnlTrai, 0, 0);
            this.tblMain.Controls.Add(this.pnlGiua, 1, 0);
            this.tblMain.Controls.Add(this.pnlPhai, 2, 0);
            this.tblMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMain.Location = new System.Drawing.Point(0, 95);
            this.tblMain.Name = "tblMain";
            this.tblMain.Padding = new System.Windows.Forms.Padding(12);
            this.tblMain.RowCount = 1;
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMain.Size = new System.Drawing.Size(1482, 488);
            this.tblMain.TabIndex = 0;
            // 
            // pnlTrai
            // 
            this.pnlTrai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(248)))), ((int)(((byte)(243)))));
            this.pnlTrai.Controls.Add(this.lblChonBan);
            this.pnlTrai.Controls.Add(this.cboBan);
            this.pnlTrai.Controls.Add(this.lblDanhMuc);
            this.pnlTrai.Controls.Add(this.flpNhomMon);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrai.Location = new System.Drawing.Point(15, 15);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Padding = new System.Windows.Forms.Padding(10);
            this.pnlTrai.Size = new System.Drawing.Size(199, 458);
            this.pnlTrai.TabIndex = 0;
            // 
            // lblChonBan
            // 
            this.lblChonBan.AutoSize = true;
            this.lblChonBan.Font = new System.Drawing.Font("Times New Roman", 13F, System.Drawing.FontStyle.Bold);
            this.lblChonBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(75)))), ((int)(((byte)(53)))));
            this.lblChonBan.Location = new System.Drawing.Point(10, 18);
            this.lblChonBan.Name = "lblChonBan";
            this.lblChonBan.Size = new System.Drawing.Size(131, 25);
            this.lblChonBan.TabIndex = 0;
            this.lblChonBan.Text = "CHỌN BÀN";
            // 
            // cboBan
            // 
            this.cboBan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBan.Font = new System.Drawing.Font("Times New Roman", 11F);
            this.cboBan.Location = new System.Drawing.Point(12, 55);
            this.cboBan.Name = "cboBan";
            this.cboBan.Size = new System.Drawing.Size(174, 28);
            this.cboBan.TabIndex = 1;
            // 
            // lblDanhMuc
            // 
            this.lblDanhMuc.AutoSize = true;
            this.lblDanhMuc.Font = new System.Drawing.Font("Times New Roman", 13F, System.Drawing.FontStyle.Bold);
            this.lblDanhMuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(75)))), ((int)(((byte)(53)))));
            this.lblDanhMuc.Location = new System.Drawing.Point(10, 110);
            this.lblDanhMuc.Name = "lblDanhMuc";
            this.lblDanhMuc.Size = new System.Drawing.Size(134, 25);
            this.lblDanhMuc.TabIndex = 2;
            this.lblDanhMuc.Text = "DANH MỤC";
            // 
            // flpNhomMon
            // 
            this.flpNhomMon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpNhomMon.AutoScroll = true;
            this.flpNhomMon.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpNhomMon.Location = new System.Drawing.Point(10, 150);
            this.flpNhomMon.Name = "flpNhomMon";
            this.flpNhomMon.Size = new System.Drawing.Size(184, 838);
            this.flpNhomMon.TabIndex = 3;
            this.flpNhomMon.WrapContents = false;
            // 
            // pnlGiua
            // 
            this.pnlGiua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(231)))));
            this.pnlGiua.Controls.Add(this.lblDanhSachMon);
            this.pnlGiua.Controls.Add(this.flpDanhSachMon);
            this.pnlGiua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGiua.Location = new System.Drawing.Point(220, 15);
            this.pnlGiua.Name = "pnlGiua";
            this.pnlGiua.Padding = new System.Windows.Forms.Padding(10);
            this.pnlGiua.Size = new System.Drawing.Size(683, 458);
            this.pnlGiua.TabIndex = 1;
            // 
            // lblDanhSachMon
            // 
            this.lblDanhSachMon.AutoSize = true;
            this.lblDanhSachMon.Font = new System.Drawing.Font("Times New Roman", 17F, System.Drawing.FontStyle.Bold);
            this.lblDanhSachMon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(75)))), ((int)(((byte)(53)))));
            this.lblDanhSachMon.Location = new System.Drawing.Point(10, 12);
            this.lblDanhSachMon.Name = "lblDanhSachMon";
            this.lblDanhSachMon.Size = new System.Drawing.Size(265, 32);
            this.lblDanhSachMon.TabIndex = 0;
            this.lblDanhSachMon.Text = "DANH SÁCH MÓN";
            // 
            // flpDanhSachMon
            // 
            this.flpDanhSachMon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpDanhSachMon.AutoScroll = true;
            this.flpDanhSachMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(231)))));
            this.flpDanhSachMon.Location = new System.Drawing.Point(-5, 55);
            this.flpDanhSachMon.Name = "flpDanhSachMon";
            this.flpDanhSachMon.Size = new System.Drawing.Size(688, 390);
            this.flpDanhSachMon.TabIndex = 1;
            this.flpDanhSachMon.Paint += new System.Windows.Forms.PaintEventHandler(this.flpDanhSachMon_Paint);
            // 
            // pnlPhai
            // 
            this.pnlPhai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(248)))), ((int)(((byte)(243)))));
            this.pnlPhai.Controls.Add(this.lblChiTiet);
            this.pnlPhai.Controls.Add(this.dgvGioHang);
            this.pnlPhai.Controls.Add(this.lblTongTien);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPhai.Location = new System.Drawing.Point(909, 15);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Padding = new System.Windows.Forms.Padding(10);
            this.pnlPhai.Size = new System.Drawing.Size(558, 458);
            this.pnlPhai.TabIndex = 2;
            // 
            // lblChiTiet
            // 
            this.lblChiTiet.AutoSize = true;
            this.lblChiTiet.Font = new System.Drawing.Font("Times New Roman", 17F, System.Drawing.FontStyle.Bold);
            this.lblChiTiet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(75)))), ((int)(((byte)(53)))));
            this.lblChiTiet.Location = new System.Drawing.Point(12, 12);
            this.lblChiTiet.Name = "lblChiTiet";
            this.lblChiTiet.Size = new System.Drawing.Size(279, 32);
            this.lblChiTiet.TabIndex = 0;
            this.lblChiTiet.Text = "CHI TIẾT GỌI MÓN";
            // 
            // dgvGioHang
            // 
            this.dgvGioHang.AllowUserToAddRows = false;
            this.dgvGioHang.AllowUserToDeleteRows = false;
            this.dgvGioHang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGioHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvGioHang.ColumnHeadersHeight = 29;
            this.dgvGioHang.Location = new System.Drawing.Point(0, 55);
            this.dgvGioHang.MultiSelect = false;
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.RowHeadersVisible = false;
            this.dgvGioHang.RowHeadersWidth = 51;
            this.dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGioHang.Size = new System.Drawing.Size(558, 403);
            this.dgvGioHang.TabIndex = 1;
            this.dgvGioHang.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGioHang_CellContentClick_1);
            // 
            // lblTongTien
            // 
            this.lblTongTien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(75)))), ((int)(((byte)(53)))));
            this.lblTongTien.Location = new System.Drawing.Point(12, 913);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(177, 31);
            this.lblTongTien.TabIndex = 2;
            this.lblTongTien.Text = "Tổng tiền: 0 đ";
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(231)))));
            this.pnlBottom.Controls.Add(this.btnThanhtoan);
            this.pnlBottom.Controls.Add(this.btnTamtinh);
            this.pnlBottom.Controls.Add(this.btnGuibep);
            this.pnlBottom.Controls.Add(this.btnDong);
            this.pnlBottom.Controls.Add(this.btnXacNhan);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 583);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1482, 70);
            this.pnlBottom.TabIndex = 1;
            // 
            // btnThanhtoan
            // 
            this.btnThanhtoan.Location = new System.Drawing.Point(1257, 18);
            this.btnThanhtoan.Name = "btnThanhtoan";
            this.btnThanhtoan.Size = new System.Drawing.Size(115, 40);
            this.btnThanhtoan.TabIndex = 4;
            this.btnThanhtoan.Text = "Thanh toán";
            this.btnThanhtoan.UseVisualStyleBackColor = true;
            this.btnThanhtoan.Click += new System.EventHandler(this.btnThanhtoan_Click);
            // 
            // btnTamtinh
            // 
            this.btnTamtinh.Location = new System.Drawing.Point(1085, 18);
            this.btnTamtinh.Name = "btnTamtinh";
            this.btnTamtinh.Size = new System.Drawing.Size(115, 40);
            this.btnTamtinh.TabIndex = 3;
            this.btnTamtinh.Text = "In tạm tính";
            this.btnTamtinh.UseVisualStyleBackColor = true;
            this.btnTamtinh.Click += new System.EventHandler(this.btnTamtinh_Click);
            // 
            // btnGuibep
            // 
            this.btnGuibep.Location = new System.Drawing.Point(909, 18);
            this.btnGuibep.Name = "btnGuibep";
            this.btnGuibep.Size = new System.Drawing.Size(115, 40);
            this.btnGuibep.TabIndex = 2;
            this.btnGuibep.Text = "Gửi bếp";
            this.btnGuibep.UseVisualStyleBackColor = true;
            this.btnGuibep.Click += new System.EventHandler(this.btnGuibep_Click);
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(75)))), ((int)(((byte)(53)))));
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.btnDong.ForeColor = System.Drawing.Color.White;
            this.btnDong.Location = new System.Drawing.Point(2132, 10);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(120, 45);
            this.btnDong.TabIndex = 0;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(86)))), ((int)(((byte)(64)))));
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(2267, 10);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(190, 45);
            this.btnXacNhan.TabIndex = 1;
            this.btnXacNhan.Text = "XÁC NHẬN GỌI MÓN";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            // 
            // FrmGoimon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(231)))));
            this.ClientSize = new System.Drawing.Size(1482, 653);
            this.Controls.Add(this.tblMain);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Times New Roman", 10.2F);
            this.MinimumSize = new System.Drawing.Size(1050, 650);
            this.Name = "FrmGoimon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gọi món";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tblMain.ResumeLayout(false);
            this.pnlTrai.ResumeLayout(false);
            this.pnlTrai.PerformLayout();
            this.pnlGiua.ResumeLayout(false);
            this.pnlGiua.PerformLayout();
            this.pnlPhai.ResumeLayout(false);
            this.pnlPhai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button btnThanhtoan;
        private System.Windows.Forms.Button btnTamtinh;
        private System.Windows.Forms.Button btnGuibep;
    }
}
