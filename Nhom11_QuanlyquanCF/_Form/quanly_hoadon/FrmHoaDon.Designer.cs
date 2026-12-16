using System;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF._Form.Quanlyhoadon
{
    partial class FrmHoaDon
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSideBar = new System.Windows.Forms.Panel();
            this.btnCaidat = new System.Windows.Forms.Button();
            this.btnThongke = new System.Windows.Forms.Button();
            this.btnNhanvien = new System.Windows.Forms.Button();
            this.btnHD = new System.Windows.Forms.Button();
            this.btnThucdon = new System.Windows.Forms.Button();
            this.btnGoimon = new System.Windows.Forms.Button();
            this.btnQuanlyban = new System.Windows.Forms.Button();
            this.btnTrangchu = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblMota = new System.Windows.Forms.Label();
            this.lblTieude = new System.Windows.Forms.Label();
            this.panel = new System.Windows.Forms.Panel();
<<<<<<< HEAD
=======
            this.btnTimkiem = new System.Windows.Forms.Button();
            this.txtTimkiem = new System.Windows.Forms.TextBox();
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.txtTongtien = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLammoi = new System.Windows.Forms.Button();
            this.btnThanhtoan = new System.Windows.Forms.Button();
            this.dgvChitiethoadon = new System.Windows.Forms.DataGridView();
            this.STT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cboTrangthai = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.mskNgaylap = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txttenthungân = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSoban = new System.Windows.Forms.TextBox();
            this.txtMahoadon = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlSideBar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChitiethoadon)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSideBar
            // 
            this.pnlSideBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            this.pnlSideBar.Controls.Add(this.btnCaidat);
            this.pnlSideBar.Controls.Add(this.btnThongke);
            this.pnlSideBar.Controls.Add(this.btnNhanvien);
            this.pnlSideBar.Controls.Add(this.btnHD);
            this.pnlSideBar.Controls.Add(this.btnThucdon);
            this.pnlSideBar.Controls.Add(this.btnGoimon);
            this.pnlSideBar.Controls.Add(this.btnQuanlyban);
            this.pnlSideBar.Controls.Add(this.btnTrangchu);
            this.pnlSideBar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSideBar.Location = new System.Drawing.Point(0, 0);
            this.pnlSideBar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlSideBar.Name = "pnlSideBar";
            this.pnlSideBar.Size = new System.Drawing.Size(160, 640);
            this.pnlSideBar.TabIndex = 1;
            // 
            // btnCaidat
            // 
            this.btnCaidat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCaidat.FlatAppearance.BorderSize = 0;
            this.btnCaidat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCaidat.ForeColor = System.Drawing.Color.White;
            this.btnCaidat.Location = new System.Drawing.Point(0, 354);
            this.btnCaidat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCaidat.Name = "btnCaidat";
            this.btnCaidat.Size = new System.Drawing.Size(160, 38);
            this.btnCaidat.TabIndex = 7;
            this.btnCaidat.Text = "⚙ Cài đặt";
            this.btnCaidat.UseVisualStyleBackColor = true;
            // 
            // btnThongke
            // 
            this.btnThongke.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThongke.FlatAppearance.BorderSize = 0;
            this.btnThongke.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongke.ForeColor = System.Drawing.Color.White;
            this.btnThongke.Location = new System.Drawing.Point(0, 315);
            this.btnThongke.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnThongke.Name = "btnThongke";
            this.btnThongke.Size = new System.Drawing.Size(160, 38);
            this.btnThongke.TabIndex = 6;
            this.btnThongke.Text = "▥ Thống kê\n";
            this.btnThongke.UseVisualStyleBackColor = true;
            // 
            // btnNhanvien
            // 
            this.btnNhanvien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhanvien.FlatAppearance.BorderSize = 0;
            this.btnNhanvien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhanvien.ForeColor = System.Drawing.Color.White;
            this.btnNhanvien.Location = new System.Drawing.Point(0, 276);
            this.btnNhanvien.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNhanvien.Name = "btnNhanvien";
            this.btnNhanvien.Size = new System.Drawing.Size(160, 38);
            this.btnNhanvien.TabIndex = 5;
            this.btnNhanvien.Text = "♙ Nhân viên\n";
            this.btnNhanvien.UseVisualStyleBackColor = true;
            // 
            // btnHD
            // 
            this.btnHD.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHD.FlatAppearance.BorderSize = 0;
            this.btnHD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHD.ForeColor = System.Drawing.Color.White;
            this.btnHD.Location = new System.Drawing.Point(0, 237);
            this.btnHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHD.Name = "btnHD";
            this.btnHD.Size = new System.Drawing.Size(160, 38);
            this.btnHD.TabIndex = 4;
            this.btnHD.Text = "▤ Hóa đơn\n";
            this.btnHD.UseVisualStyleBackColor = true;
            // 
            // btnThucdon
            // 
            this.btnThucdon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThucdon.FlatAppearance.BorderSize = 0;
            this.btnThucdon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThucdon.ForeColor = System.Drawing.Color.White;
            this.btnThucdon.Location = new System.Drawing.Point(0, 198);
            this.btnThucdon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnThucdon.Name = "btnThucdon";
            this.btnThucdon.Size = new System.Drawing.Size(160, 38);
            this.btnThucdon.TabIndex = 3;
            this.btnThucdon.Text = "☷ Thực đơn";
            this.btnThucdon.UseVisualStyleBackColor = true;
            // 
            // btnGoimon
            // 
            this.btnGoimon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGoimon.FlatAppearance.BorderSize = 0;
            this.btnGoimon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoimon.ForeColor = System.Drawing.Color.White;
            this.btnGoimon.Location = new System.Drawing.Point(-3, 158);
            this.btnGoimon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGoimon.Name = "btnGoimon";
            this.btnGoimon.Size = new System.Drawing.Size(160, 38);
            this.btnGoimon.TabIndex = 2;
            this.btnGoimon.Text = "☕ Gọi món";
            this.btnGoimon.UseVisualStyleBackColor = true;
            // 
            // btnQuanlyban
            // 
            this.btnQuanlyban.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuanlyban.FlatAppearance.BorderSize = 0;
            this.btnQuanlyban.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuanlyban.ForeColor = System.Drawing.Color.White;
            this.btnQuanlyban.Location = new System.Drawing.Point(0, 119);
            this.btnQuanlyban.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuanlyban.Name = "btnQuanlyban";
            this.btnQuanlyban.Size = new System.Drawing.Size(160, 38);
            this.btnQuanlyban.TabIndex = 1;
            this.btnQuanlyban.Text = "☕ Quản lý bàn";
            this.btnQuanlyban.UseVisualStyleBackColor = true;
            // 
            // btnTrangchu
            // 
            this.btnTrangchu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnTrangchu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrangchu.FlatAppearance.BorderSize = 0;
            this.btnTrangchu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrangchu.ForeColor = System.Drawing.Color.White;
            this.btnTrangchu.Location = new System.Drawing.Point(0, 85);
            this.btnTrangchu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTrangchu.Name = "btnTrangchu";
            this.btnTrangchu.Size = new System.Drawing.Size(160, 38);
            this.btnTrangchu.TabIndex = 0;
            this.btnTrangchu.Text = "\t🏠 Trang chủ";
            this.btnTrangchu.UseVisualStyleBackColor = true;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            this.pnlHeader.Controls.Add(this.lblMota);
            this.pnlHeader.Controls.Add(this.lblTieude);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(160, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1030, 62);
            this.pnlHeader.TabIndex = 2;
            // 
            // lblMota
            // 
            this.lblMota.AutoSize = true;
            this.lblMota.ForeColor = System.Drawing.Color.White;
            this.lblMota.Location = new System.Drawing.Point(3, 43);
            this.lblMota.Name = "lblMota";
            this.lblMota.Size = new System.Drawing.Size(169, 16);
            this.lblMota.TabIndex = 1;
            this.lblMota.Text = "Quản lý danh sách hóa đơn";
            // 
            // lblTieude
            // 
            this.lblTieude.AutoSize = true;
            this.lblTieude.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieude.ForeColor = System.Drawing.Color.White;
            this.lblTieude.Location = new System.Drawing.Point(5, 4);
            this.lblTieude.Name = "lblTieude";
            this.lblTieude.Size = new System.Drawing.Size(300, 41);
            this.lblTieude.TabIndex = 0;
            this.lblTieude.Text = "QUẢN LÝ HÓA ĐƠN";
            // 
            // panel
            // 
            this.panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(234)))));
            this.panel.Controls.Add(this.btnTimkiem);
            this.panel.Controls.Add(this.txtTimkiem);
            this.panel.Controls.Add(this.txtTongtien);
            this.panel.Controls.Add(this.label6);
            this.panel.Controls.Add(this.btnIn);
            this.panel.Controls.Add(this.btnHuy);
            this.panel.Controls.Add(this.btnLammoi);
            this.panel.Controls.Add(this.btnThanhtoan);
            this.panel.Controls.Add(this.dgvChitiethoadon);
            this.panel.Controls.Add(this.cboTrangthai);
            this.panel.Controls.Add(this.label5);
            this.panel.Controls.Add(this.mskNgaylap);
            this.panel.Controls.Add(this.label4);
            this.panel.Controls.Add(this.txttenthungân);
            this.panel.Controls.Add(this.label3);
            this.panel.Controls.Add(this.label2);
            this.panel.Controls.Add(this.txtSoban);
            this.panel.Controls.Add(this.txtMahoadon);
            this.panel.Controls.Add(this.label1);
            this.panel.Location = new System.Drawing.Point(160, 62);
            this.panel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel.Name = "panel";
            this.panel.Size = new System.Drawing.Size(1082, 662);
            this.panel.TabIndex = 3;
            this.panel.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlhoadon_Paint);
            // 
<<<<<<< HEAD
            // txtTongtien
            // 
            this.txtTongtien.Location = new System.Drawing.Point(162, 172);
            this.txtTongtien.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTongtien.Name = "txtTongtien";
            this.txtTongtien.Size = new System.Drawing.Size(229, 22);
=======
            // btnTimkiem
            // 
            this.btnTimkiem.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimkiem.Location = new System.Drawing.Point(611, 268);
            this.btnTimkiem.Name = "btnTimkiem";
            this.btnTimkiem.Size = new System.Drawing.Size(115, 36);
            this.btnTimkiem.TabIndex = 18;
            this.btnTimkiem.Text = "Tìm kiếm";
            this.btnTimkiem.UseVisualStyleBackColor = true;
            this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
            // 
            // txtTimkiem
            // 
            this.txtTimkiem.Location = new System.Drawing.Point(144, 273);
            this.txtTimkiem.Name = "txtTimkiem";
            this.txtTimkiem.Size = new System.Drawing.Size(438, 26);
            this.txtTimkiem.TabIndex = 17;
            // 
            // txtTongtien
            // 
            this.txtTongtien.Location = new System.Drawing.Point(182, 215);
            this.txtTongtien.Name = "txtTongtien";
            this.txtTongtien.Size = new System.Drawing.Size(257, 26);
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.txtTongtien.TabIndex = 16;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
<<<<<<< HEAD
            this.label6.Location = new System.Drawing.Point(32, 175);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 19);
=======
            this.label6.Location = new System.Drawing.Point(36, 219);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 22);
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.label6.TabIndex = 15;
            this.label6.Text = "Tổng tiền";
            // 
            // btnIn
            // 
            this.btnIn.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.Location = new System.Drawing.Point(785, 511);
            this.btnIn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(102, 29);
            this.btnIn.TabIndex = 14;
            this.btnIn.Text = "In hóa đơn";
            this.btnIn.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            this.btnHuy.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Location = new System.Drawing.Point(543, 511);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(114, 29);
            this.btnHuy.TabIndex = 13;
            this.btnHuy.Text = "Hủy hóa đơn";
            this.btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnLammoi
            // 
            this.btnLammoi.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLammoi.Location = new System.Drawing.Point(319, 511);
            this.btnLammoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLammoi.Name = "btnLammoi";
            this.btnLammoi.Size = new System.Drawing.Size(91, 29);
            this.btnLammoi.TabIndex = 12;
            this.btnLammoi.Text = "Làm mới";
            this.btnLammoi.UseVisualStyleBackColor = true;
            // 
            // btnThanhtoan
            // 
            this.btnThanhtoan.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThanhtoan.Location = new System.Drawing.Point(80, 511);
            this.btnThanhtoan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnThanhtoan.Name = "btnThanhtoan";
            this.btnThanhtoan.Size = new System.Drawing.Size(102, 29);
            this.btnThanhtoan.TabIndex = 11;
            this.btnThanhtoan.Text = "Thanh toán";
            this.btnThanhtoan.UseVisualStyleBackColor = true;
            // 
            // dgvChitiethoadon
            // 
            this.dgvChitiethoadon.AllowUserToAddRows = false;
            this.dgvChitiethoadon.BackgroundColor = System.Drawing.Color.White;
            this.dgvChitiethoadon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChitiethoadon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.STT,
            this.TenMon,
            this.SoLuong,
            this.DonGia,
            this.ThanhTien,
            this.GhiChu});
<<<<<<< HEAD
            this.dgvChitiethoadon.Location = new System.Drawing.Point(80, 234);
            this.dgvChitiethoadon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
=======
            this.dgvChitiethoadon.Location = new System.Drawing.Point(63, 317);
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.dgvChitiethoadon.Name = "dgvChitiethoadon";
            this.dgvChitiethoadon.RowHeadersVisible = false;
            this.dgvChitiethoadon.RowHeadersWidth = 62;
            this.dgvChitiethoadon.RowTemplate.Height = 28;
            this.dgvChitiethoadon.Size = new System.Drawing.Size(842, 238);
            this.dgvChitiethoadon.TabIndex = 10;
            // 
            // STT
            // 
            this.STT.HeaderText = "STT";
            this.STT.MinimumWidth = 8;
            this.STT.Name = "STT";
            this.STT.Width = 150;
            // 
            // TenMon
            // 
            this.TenMon.HeaderText = "Tên món";
            this.TenMon.MinimumWidth = 8;
            this.TenMon.Name = "TenMon";
            this.TenMon.Width = 150;
            // 
            // SoLuong
            // 
            this.SoLuong.HeaderText = "Số lượng";
            this.SoLuong.MinimumWidth = 8;
            this.SoLuong.Name = "SoLuong";
            this.SoLuong.Width = 150;
            // 
            // DonGia
            // 
            this.DonGia.HeaderText = "Đơn giá";
            this.DonGia.MinimumWidth = 8;
            this.DonGia.Name = "DonGia";
            this.DonGia.Width = 150;
            // 
            // ThanhTien
            // 
            this.ThanhTien.HeaderText = "Thành tiền";
            this.ThanhTien.MinimumWidth = 8;
            this.ThanhTien.Name = "ThanhTien";
            this.ThanhTien.Width = 150;
            // 
            // GhiChu
            // 
            this.GhiChu.HeaderText = "Ghi chú";
            this.GhiChu.MinimumWidth = 8;
            this.GhiChu.Name = "GhiChu";
            this.GhiChu.Width = 150;
            // 
            // cboTrangthai
            // 
            this.cboTrangthai.FormattingEnabled = true;
<<<<<<< HEAD
            this.cboTrangthai.Location = new System.Drawing.Point(162, 145);
            this.cboTrangthai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboTrangthai.Name = "cboTrangthai";
            this.cboTrangthai.Size = new System.Drawing.Size(229, 24);
=======
            this.cboTrangthai.Location = new System.Drawing.Point(182, 181);
            this.cboTrangthai.Name = "cboTrangthai";
            this.cboTrangthai.Size = new System.Drawing.Size(257, 28);
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.cboTrangthai.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
<<<<<<< HEAD
            this.label5.Location = new System.Drawing.Point(32, 146);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 19);
=======
            this.label5.Location = new System.Drawing.Point(36, 183);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 22);
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.label5.TabIndex = 8;
            this.label5.Text = "Trạng thái";
            // 
            // mskNgaylap
            // 
<<<<<<< HEAD
            this.mskNgaylap.Location = new System.Drawing.Point(162, 118);
            this.mskNgaylap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.mskNgaylap.Mask = "00/00/00";
            this.mskNgaylap.Name = "mskNgaylap";
            this.mskNgaylap.Size = new System.Drawing.Size(229, 22);
=======
            this.mskNgaylap.Location = new System.Drawing.Point(182, 147);
            this.mskNgaylap.Mask = "00/00/00";
            this.mskNgaylap.Name = "mskNgaylap";
            this.mskNgaylap.Size = new System.Drawing.Size(257, 26);
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.mskNgaylap.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
<<<<<<< HEAD
            this.label4.Location = new System.Drawing.Point(32, 118);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 19);
=======
            this.label4.Location = new System.Drawing.Point(36, 147);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 22);
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.label4.TabIndex = 6;
            this.label4.Text = "Ngày lập";
            // 
            // txttenthungân
            // 
<<<<<<< HEAD
            this.txttenthungân.Location = new System.Drawing.Point(162, 88);
            this.txttenthungân.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txttenthungân.Name = "txttenthungân";
            this.txttenthungân.Size = new System.Drawing.Size(229, 22);
=======
            this.txttenthungân.Location = new System.Drawing.Point(182, 110);
            this.txttenthungân.Name = "txttenthungân";
            this.txttenthungân.Size = new System.Drawing.Size(257, 26);
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.txttenthungân.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
<<<<<<< HEAD
            this.label3.Location = new System.Drawing.Point(32, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 19);
=======
            this.label3.Location = new System.Drawing.Point(36, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 22);
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.label3.TabIndex = 4;
            this.label3.Text = "Thu ngân";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
<<<<<<< HEAD
            this.label2.Location = new System.Drawing.Point(32, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 19);
            this.label2.TabIndex = 3;
            this.label2.Text = "Số bàn";
            // 
            // txtMaban
            // 
            this.txtMaban.Location = new System.Drawing.Point(162, 58);
            this.txtMaban.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMaban.Name = "txtMaban";
            this.txtMaban.Size = new System.Drawing.Size(229, 22);
            this.txtMaban.TabIndex = 2;
            // 
            // txtMahoadon
            // 
            this.txtMahoadon.Location = new System.Drawing.Point(162, 26);
            this.txtMahoadon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMahoadon.Name = "txtMahoadon";
            this.txtMahoadon.Size = new System.Drawing.Size(229, 22);
=======
            this.label2.Location = new System.Drawing.Point(36, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 22);
            this.label2.TabIndex = 3;
            this.label2.Text = "Số bàn";
            // 
            // txtSoban
            // 
            this.txtSoban.Location = new System.Drawing.Point(182, 72);
            this.txtSoban.Name = "txtSoban";
            this.txtSoban.Size = new System.Drawing.Size(257, 26);
            this.txtSoban.TabIndex = 2;
            // 
            // txtMahoadon
            // 
            this.txtMahoadon.Location = new System.Drawing.Point(182, 32);
            this.txtMahoadon.Name = "txtMahoadon";
            this.txtMahoadon.Size = new System.Drawing.Size(257, 26);
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.txtMahoadon.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
<<<<<<< HEAD
            this.label1.Location = new System.Drawing.Point(32, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 19);
=======
            this.label1.Location = new System.Drawing.Point(36, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 22);
>>>>>>> 985991814808b130ee355ea60534ef846528921c
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã hóa đơn";
            // 
            // FrmHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1190, 640);
            this.Controls.Add(this.panel);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSideBar);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmHoaDon";
            this.Text = "FrmHoaDon";
            this.pnlSideBar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.panel.ResumeLayout(false);
            this.panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChitiethoadon)).EndInit();
            this.ResumeLayout(false);

        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void pnlhoadon_Paint(object sender, PaintEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Panel pnlSideBar;
        private System.Windows.Forms.Button btnCaidat;
        private System.Windows.Forms.Button btnThongke;
        private System.Windows.Forms.Button btnNhanvien;
        private System.Windows.Forms.Button btnHD;
        private System.Windows.Forms.Button btnThucdon;
        private System.Windows.Forms.Button btnGoimon;
        private System.Windows.Forms.Button btnQuanlyban;
        private System.Windows.Forms.Button btnTrangchu;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblMota;
        private System.Windows.Forms.Label lblTieude;
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.TextBox txtMahoadon;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSoban;
        private System.Windows.Forms.TextBox txttenthungân;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MaskedTextBox mskNgaylap;
        private System.Windows.Forms.DataGridView dgvChitiethoadon;
        private System.Windows.Forms.ComboBox cboTrangthai;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLammoi;
        private System.Windows.Forms.Button btnThanhtoan;
        private System.Windows.Forms.TextBox txtTongtien;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridViewTextBoxColumn STT;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThanhTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChu;
        private Button btnTimkiem;
        private TextBox txtTimkiem;
    }
}