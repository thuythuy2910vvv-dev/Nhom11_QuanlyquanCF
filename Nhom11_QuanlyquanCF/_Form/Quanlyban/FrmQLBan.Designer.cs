
using System.Drawing;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF._Form.Quanlyban
{
    partial class FrmQLBan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblMota = new System.Windows.Forms.Label();
            this.lblTieude = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlSoban = new System.Windows.Forms.Panel();
            this.pnlTongban = new System.Windows.Forms.Panel();
            this.lblTongban = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlBantrong = new System.Windows.Forms.Panel();
            this.lblBantrong = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlDangphucvu = new System.Windows.Forms.Panel();
            this.lblDPV = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTieudeSodo = new System.Windows.Forms.Label();
            this.lblBantrongthongbao = new System.Windows.Forms.Label();
            this.lblDangphucvu = new System.Windows.Forms.Label();
            this.flpDanhsachban = new System.Windows.Forms.FlowLayoutPanel();
            this.btnB1 = new System.Windows.Forms.Button();
            this.btnB2 = new System.Windows.Forms.Button();
            this.btnB3 = new System.Windows.Forms.Button();
            this.btnB4 = new System.Windows.Forms.Button();
            this.btnB5 = new System.Windows.Forms.Button();
            this.btnB6 = new System.Windows.Forms.Button();
            this.btnB7 = new System.Windows.Forms.Button();
            this.btnB8 = new System.Windows.Forms.Button();
            this.btnB9 = new System.Windows.Forms.Button();
            this.btnB10 = new System.Windows.Forms.Button();
            this.btnB11 = new System.Windows.Forms.Button();
            this.btnB12 = new System.Windows.Forms.Button();
            this.btnB13 = new System.Windows.Forms.Button();
            this.btnB14 = new System.Windows.Forms.Button();
            this.btnB15 = new System.Windows.Forms.Button();
            this.btnB16 = new System.Windows.Forms.Button();
            this.btnB17 = new System.Windows.Forms.Button();
            this.btnDongban = new System.Windows.Forms.Button();
            this.btnChuyenban = new System.Windows.Forms.Button();
            this.btnLammoi = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlSoban.SuspendLayout();
            this.pnlTongban.SuspendLayout();
            this.pnlBantrong.SuspendLayout();
            this.pnlDangphucvu.SuspendLayout();
            this.flpDanhsachban.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            this.pnlHeader.Controls.Add(this.lblMota);
            this.pnlHeader.Controls.Add(this.lblTieude);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1028, 62);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblMota
            // 
            this.lblMota.AutoSize = true;
            this.lblMota.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMota.ForeColor = System.Drawing.Color.White;
            this.lblMota.Location = new System.Drawing.Point(21, 40);
            this.lblMota.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMota.Name = "lblMota";
            this.lblMota.Size = new System.Drawing.Size(192, 15);
            this.lblMota.TabIndex = 1;
            this.lblMota.Text = "Theo dõi trạng thái bàn trong quán";
            // 
            // lblTieude
            // 
            this.lblTieude.AutoSize = true;
            this.lblTieude.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTieude.ForeColor = System.Drawing.Color.White;
            this.lblTieude.Location = new System.Drawing.Point(18, 7);
            this.lblTieude.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTieude.Name = "lblTieude";
            this.lblTieude.Size = new System.Drawing.Size(168, 31);
            this.lblTieude.TabIndex = 0;
            this.lblTieude.Text = "QUẢN LÝ BÀN";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(234)))));
            this.pnlMain.Controls.Add(this.pnlSoban);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 62);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(14, 15, 14, 15);
            this.pnlMain.Size = new System.Drawing.Size(1028, 469);
            this.pnlMain.TabIndex = 1;
            // 
            // pnlSoban
            // 
            this.pnlSoban.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(234)))));
            this.pnlSoban.Controls.Add(this.pnlTongban);
            this.pnlSoban.Controls.Add(this.pnlBantrong);
            this.pnlSoban.Controls.Add(this.pnlDangphucvu);
            this.pnlSoban.Controls.Add(this.lblTieudeSodo);
            this.pnlSoban.Controls.Add(this.lblBantrongthongbao);
            this.pnlSoban.Controls.Add(this.lblDangphucvu);
            this.pnlSoban.Controls.Add(this.flpDanhsachban);
            this.pnlSoban.Controls.Add(this.btnDongban);
            this.pnlSoban.Controls.Add(this.btnChuyenban);
            this.pnlSoban.Controls.Add(this.btnLammoi);
            this.pnlSoban.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSoban.Location = new System.Drawing.Point(14, 15);
            this.pnlSoban.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlSoban.Name = "pnlSoban";
            this.pnlSoban.Size = new System.Drawing.Size(1000, 439);
            this.pnlSoban.TabIndex = 0;
            // 
            // pnlTongban
            // 
            this.pnlTongban.BackColor = System.Drawing.Color.White;
            this.pnlTongban.Controls.Add(this.lblTongban);
            this.pnlTongban.Controls.Add(this.label1);
            this.pnlTongban.Location = new System.Drawing.Point(4, 4);
            this.pnlTongban.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlTongban.Name = "pnlTongban";
            this.pnlTongban.Size = new System.Drawing.Size(232, 69);
            this.pnlTongban.TabIndex = 0;
            // 
            // lblTongban
            // 
            this.lblTongban.AutoSize = true;
            this.lblTongban.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTongban.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            this.lblTongban.Location = new System.Drawing.Point(15, 6);
            this.lblTongban.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTongban.Name = "lblTongban";
            this.lblTongban.Size = new System.Drawing.Size(33, 37);
            this.lblTongban.TabIndex = 0;
            this.lblTongban.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(16, 42);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tổng bàn";
            // 
            // pnlBantrong
            // 
            this.pnlBantrong.BackColor = System.Drawing.Color.White;
            this.pnlBantrong.Controls.Add(this.lblBantrong);
            this.pnlBantrong.Controls.Add(this.label2);
            this.pnlBantrong.Location = new System.Drawing.Point(358, 4);
            this.pnlBantrong.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlBantrong.Name = "pnlBantrong";
            this.pnlBantrong.Size = new System.Drawing.Size(232, 69);
            this.pnlBantrong.TabIndex = 1;
            // 
            // lblBantrong
            // 
            this.lblBantrong.AutoSize = true;
            this.lblBantrong.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBantrong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(145)))), ((int)(((byte)(100)))));
            this.lblBantrong.Location = new System.Drawing.Point(15, 6);
            this.lblBantrong.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBantrong.Name = "lblBantrong";
            this.lblBantrong.Size = new System.Drawing.Size(33, 37);
            this.lblBantrong.TabIndex = 0;
            this.lblBantrong.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(16, 42);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Bàn trống";
            // 
            // pnlDangphucvu
            // 
            this.pnlDangphucvu.BackColor = System.Drawing.Color.White;
            this.pnlDangphucvu.Controls.Add(this.lblDPV);
            this.pnlDangphucvu.Controls.Add(this.label3);
            this.pnlDangphucvu.Location = new System.Drawing.Point(723, 4);
            this.pnlDangphucvu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlDangphucvu.Name = "pnlDangphucvu";
            this.pnlDangphucvu.Size = new System.Drawing.Size(232, 69);
            this.pnlDangphucvu.TabIndex = 2;
            // 
            // lblDPV
            // 
            this.lblDPV.AutoSize = true;
            this.lblDPV.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblDPV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(125)))), ((int)(((byte)(75)))));
            this.lblDPV.Location = new System.Drawing.Point(15, 6);
            this.lblDPV.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDPV.Name = "lblDPV";
            this.lblDPV.Size = new System.Drawing.Size(33, 37);
            this.lblDPV.TabIndex = 0;
            this.lblDPV.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(16, 42);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 19);
            this.label3.TabIndex = 1;
            this.label3.Text = "Đang phục vụ";
            // 
            // lblTieudeSodo
            // 
            this.lblTieudeSodo.AutoSize = true;
            this.lblTieudeSodo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieudeSodo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(65)))), ((int)(((byte)(48)))));
            this.lblTieudeSodo.Location = new System.Drawing.Point(4, 89);
            this.lblTieudeSodo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTieudeSodo.Name = "lblTieudeSodo";
            this.lblTieudeSodo.Size = new System.Drawing.Size(97, 25);
            this.lblTieudeSodo.TabIndex = 3;
            this.lblTieudeSodo.Text = "Sơ đồ bàn";
            // 
            // lblBantrongthongbao
            // 
            this.lblBantrongthongbao.AutoSize = true;
            this.lblBantrongthongbao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBantrongthongbao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(145)))), ((int)(((byte)(100)))));
            this.lblBantrongthongbao.Location = new System.Drawing.Point(488, 94);
            this.lblBantrongthongbao.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBantrongthongbao.Name = "lblBantrongthongbao";
            this.lblBantrongthongbao.Size = new System.Drawing.Size(69, 15);
            this.lblBantrongthongbao.TabIndex = 4;
            this.lblBantrongthongbao.Text = "● Bàn trống";
            // 
            // lblDangphucvu
            // 
            this.lblDangphucvu.AutoSize = true;
            this.lblDangphucvu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDangphucvu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(125)))), ((int)(((byte)(75)))));
            this.lblDangphucvu.Location = new System.Drawing.Point(592, 94);
            this.lblDangphucvu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDangphucvu.Name = "lblDangphucvu";
            this.lblDangphucvu.Size = new System.Drawing.Size(91, 15);
            this.lblDangphucvu.TabIndex = 5;
            this.lblDangphucvu.Text = "● Đang phục vụ";
            // 
            // flpDanhsachban
            // 
            this.flpDanhsachban.AutoScroll = true;
            this.flpDanhsachban.BackColor = System.Drawing.Color.White;
            this.flpDanhsachban.Controls.Add(this.btnB1);
            this.flpDanhsachban.Controls.Add(this.btnB2);
            this.flpDanhsachban.Controls.Add(this.btnB3);
            this.flpDanhsachban.Controls.Add(this.btnB4);
            this.flpDanhsachban.Controls.Add(this.btnB5);
            this.flpDanhsachban.Controls.Add(this.btnB6);
            this.flpDanhsachban.Controls.Add(this.btnB7);
            this.flpDanhsachban.Controls.Add(this.btnB8);
            this.flpDanhsachban.Controls.Add(this.btnB9);
            this.flpDanhsachban.Controls.Add(this.btnB10);
            this.flpDanhsachban.Controls.Add(this.btnB11);
            this.flpDanhsachban.Controls.Add(this.btnB12);
            this.flpDanhsachban.Controls.Add(this.btnB13);
            this.flpDanhsachban.Controls.Add(this.btnB14);
            this.flpDanhsachban.Controls.Add(this.btnB15);
            this.flpDanhsachban.Controls.Add(this.btnB16);
            this.flpDanhsachban.Controls.Add(this.btnB17);
            this.flpDanhsachban.Location = new System.Drawing.Point(4, 122);
            this.flpDanhsachban.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.flpDanhsachban.Name = "flpDanhsachban";
            this.flpDanhsachban.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.flpDanhsachban.Size = new System.Drawing.Size(952, 276);
            this.flpDanhsachban.TabIndex = 7;
            // 
            // btnB1
            // 
            this.btnB1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB1.Location = new System.Drawing.Point(14, 14);
            this.btnB1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB1.Name = "btnB1";
            this.btnB1.Size = new System.Drawing.Size(112, 81);
            this.btnB1.TabIndex = 0;
            this.btnB1.Text = "Bàn 01\r\nTrống";
            this.btnB1.UseVisualStyleBackColor = false;
            // 
            // btnB2
            // 
            this.btnB2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB2.Location = new System.Drawing.Point(138, 14);
            this.btnB2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB2.Name = "btnB2";
            this.btnB2.Size = new System.Drawing.Size(112, 81);
            this.btnB2.TabIndex = 1;
            this.btnB2.Text = "Bàn 02\r\nTrống";
            this.btnB2.UseVisualStyleBackColor = false;
            // 
            // btnB3
            // 
            this.btnB3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB3.Location = new System.Drawing.Point(262, 14);
            this.btnB3.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB3.Name = "btnB3";
            this.btnB3.Size = new System.Drawing.Size(112, 81);
            this.btnB3.TabIndex = 2;
            this.btnB3.Text = "Bàn 03\r\nTrống";
            this.btnB3.UseVisualStyleBackColor = false;
            // 
            // btnB4
            // 
            this.btnB4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB4.Location = new System.Drawing.Point(386, 14);
            this.btnB4.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB4.Name = "btnB4";
            this.btnB4.Size = new System.Drawing.Size(112, 81);
            this.btnB4.TabIndex = 3;
            this.btnB4.Text = "Bàn 04\r\nTrống";
            this.btnB4.UseVisualStyleBackColor = false;
            // 
            // btnB5
            // 
            this.btnB5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB5.Location = new System.Drawing.Point(510, 14);
            this.btnB5.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB5.Name = "btnB5";
            this.btnB5.Size = new System.Drawing.Size(112, 81);
            this.btnB5.TabIndex = 4;
            this.btnB5.Text = "Bàn 05\r\nTrống";
            this.btnB5.UseVisualStyleBackColor = false;
            // 
            // btnB6
            // 
            this.btnB6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB6.Location = new System.Drawing.Point(634, 14);
            this.btnB6.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB6.Name = "btnB6";
            this.btnB6.Size = new System.Drawing.Size(112, 81);
            this.btnB6.TabIndex = 5;
            this.btnB6.Text = "Bàn 06\r\nTrống";
            this.btnB6.UseVisualStyleBackColor = false;
            // 
            // btnB7
            // 
            this.btnB7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB7.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB7.Location = new System.Drawing.Point(758, 14);
            this.btnB7.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB7.Name = "btnB7";
            this.btnB7.Size = new System.Drawing.Size(112, 81);
            this.btnB7.TabIndex = 6;
            this.btnB7.Text = "Bàn 07\r\nTrống";
            this.btnB7.UseVisualStyleBackColor = false;
            // 
            // btnB8
            // 
            this.btnB8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB8.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB8.Location = new System.Drawing.Point(14, 107);
            this.btnB8.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB8.Name = "btnB8";
            this.btnB8.Size = new System.Drawing.Size(112, 81);
            this.btnB8.TabIndex = 7;
            this.btnB8.Text = "Bàn 08\r\nTrống";
            this.btnB8.UseVisualStyleBackColor = false;
            // 
            // btnB9
            // 
            this.btnB9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB9.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB9.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB9.Location = new System.Drawing.Point(138, 107);
            this.btnB9.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB9.Name = "btnB9";
            this.btnB9.Size = new System.Drawing.Size(112, 81);
            this.btnB9.TabIndex = 8;
            this.btnB9.Text = "Bàn 09\r\nTrống";
            this.btnB9.UseVisualStyleBackColor = false;
            // 
            // btnB10
            // 
            this.btnB10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB10.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB10.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB10.Location = new System.Drawing.Point(262, 107);
            this.btnB10.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB10.Name = "btnB10";
            this.btnB10.Size = new System.Drawing.Size(112, 81);
            this.btnB10.TabIndex = 9;
            this.btnB10.Text = "Bàn 10\r\nTrống";
            this.btnB10.UseVisualStyleBackColor = false;
            // 
            // btnB11
            // 
            this.btnB11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB11.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB11.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB11.Location = new System.Drawing.Point(386, 107);
            this.btnB11.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB11.Name = "btnB11";
            this.btnB11.Size = new System.Drawing.Size(112, 81);
            this.btnB11.TabIndex = 10;
            this.btnB11.Text = "Bàn 11\r\nTrống";
            this.btnB11.UseVisualStyleBackColor = false;
            // 
            // btnB12
            // 
            this.btnB12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB12.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB12.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB12.Location = new System.Drawing.Point(510, 107);
            this.btnB12.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB12.Name = "btnB12";
            this.btnB12.Size = new System.Drawing.Size(112, 81);
            this.btnB12.TabIndex = 11;
            this.btnB12.Text = "Bàn 12\r\nTrống";
            this.btnB12.UseVisualStyleBackColor = false;
            // 
            // btnB13
            // 
            this.btnB13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB13.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB13.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB13.Location = new System.Drawing.Point(634, 107);
            this.btnB13.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB13.Name = "btnB13";
            this.btnB13.Size = new System.Drawing.Size(112, 81);
            this.btnB13.TabIndex = 12;
            this.btnB13.Text = "Bàn 13\r\nTrống";
            this.btnB13.UseVisualStyleBackColor = false;
            // 
            // btnB14
            // 
            this.btnB14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB14.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB14.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB14.Location = new System.Drawing.Point(758, 107);
            this.btnB14.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB14.Name = "btnB14";
            this.btnB14.Size = new System.Drawing.Size(112, 81);
            this.btnB14.TabIndex = 13;
            this.btnB14.Text = "Bàn 14\r\nTrống";
            this.btnB14.UseVisualStyleBackColor = false;
            // 
            // btnB15
            // 
            this.btnB15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB15.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB15.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB15.Location = new System.Drawing.Point(14, 200);
            this.btnB15.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB15.Name = "btnB15";
            this.btnB15.Size = new System.Drawing.Size(112, 81);
            this.btnB15.TabIndex = 14;
            this.btnB15.Text = "Bàn 15\r\nTrống";
            this.btnB15.UseVisualStyleBackColor = false;
            // 
            // btnB16
            // 
            this.btnB16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB16.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB16.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB16.Location = new System.Drawing.Point(138, 200);
            this.btnB16.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB16.Name = "btnB16";
            this.btnB16.Size = new System.Drawing.Size(112, 81);
            this.btnB16.TabIndex = 15;
            this.btnB16.Text = "Bàn 16\r\nTrống";
            this.btnB16.UseVisualStyleBackColor = false;
            // 
            // btnB17
            // 
            this.btnB17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(240)))), ((int)(((byte)(229)))));
            this.btnB17.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(190)))), ((int)(((byte)(160)))));
            this.btnB17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB17.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnB17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(85)))), ((int)(((byte)(65)))));
            this.btnB17.Location = new System.Drawing.Point(262, 200);
            this.btnB17.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnB17.Name = "btnB17";
            this.btnB17.Size = new System.Drawing.Size(112, 81);
            this.btnB17.TabIndex = 16;
            this.btnB17.Text = "Bàn 17\r\nTrống";
            this.btnB17.UseVisualStyleBackColor = false;
            // 
            // btnDongban
            // 
            this.btnDongban.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            this.btnDongban.FlatAppearance.BorderSize = 0;
            this.btnDongban.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDongban.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDongban.ForeColor = System.Drawing.Color.White;
            this.btnDongban.Location = new System.Drawing.Point(596, 407);
            this.btnDongban.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDongban.Name = "btnDongban";
            this.btnDongban.Size = new System.Drawing.Size(90, 32);
            this.btnDongban.TabIndex = 8;
            this.btnDongban.Text = "Đóng bàn";
            this.btnDongban.UseVisualStyleBackColor = false;
            // 
            // btnChuyenban
            // 
            this.btnChuyenban.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(155)))), ((int)(((byte)(125)))));
            this.btnChuyenban.FlatAppearance.BorderSize = 0;
            this.btnChuyenban.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenban.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnChuyenban.ForeColor = System.Drawing.Color.White;
            this.btnChuyenban.Location = new System.Drawing.Point(737, 407);
            this.btnChuyenban.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnChuyenban.Name = "btnChuyenban";
            this.btnChuyenban.Size = new System.Drawing.Size(90, 32);
            this.btnChuyenban.TabIndex = 9;
            this.btnChuyenban.Text = "Chuyển bàn";
            this.btnChuyenban.UseVisualStyleBackColor = false;
            this.btnChuyenban.Click += new System.EventHandler(this.btnChuyenban_Click_1);
            // 
            // btnLammoi
            // 
            this.btnLammoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(135)))), ((int)(((byte)(105)))));
            this.btnLammoi.FlatAppearance.BorderSize = 0;
            this.btnLammoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLammoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLammoi.ForeColor = System.Drawing.Color.White;
            this.btnLammoi.Location = new System.Drawing.Point(877, 406);
            this.btnLammoi.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLammoi.Name = "btnLammoi";
            this.btnLammoi.Size = new System.Drawing.Size(79, 32);
            this.btnLammoi.TabIndex = 10;
            this.btnLammoi.Text = "Làm mới";
            this.btnLammoi.UseVisualStyleBackColor = false;
            // 
            // FrmQLBan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(234)))));
            this.ClientSize = new System.Drawing.Size(1028, 531);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FrmQLBan";
            this.Text = "Quản lý bàn";
            this.Load += new System.EventHandler(this.FrmQLBan_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlSoban.ResumeLayout(false);
            this.pnlSoban.PerformLayout();
            this.pnlTongban.ResumeLayout(false);
            this.pnlTongban.PerformLayout();
            this.pnlBantrong.ResumeLayout(false);
            this.pnlBantrong.PerformLayout();
            this.pnlDangphucvu.ResumeLayout(false);
            this.pnlDangphucvu.PerformLayout();
            this.flpDanhsachban.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblMota;
        private System.Windows.Forms.Label lblTieude;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlSoban;
        private System.Windows.Forms.Panel pnlTongban;
        private System.Windows.Forms.Label lblTongban;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlBantrong;
        private System.Windows.Forms.Label lblBantrong;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlDangphucvu;
        private System.Windows.Forms.Label lblDPV;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTieudeSodo;
        private System.Windows.Forms.Label lblBantrongthongbao;
        private System.Windows.Forms.Label lblDangphucvu;
        private System.Windows.Forms.FlowLayoutPanel flpDanhsachban;
        private System.Windows.Forms.Button btnB1;
        private System.Windows.Forms.Button btnB2;
        private System.Windows.Forms.Button btnB3;
        private System.Windows.Forms.Button btnB4;
        private System.Windows.Forms.Button btnB5;
        private System.Windows.Forms.Button btnB6;
        private System.Windows.Forms.Button btnB7;
        private System.Windows.Forms.Button btnB8;
        private System.Windows.Forms.Button btnB9;
        private System.Windows.Forms.Button btnB10;
        private System.Windows.Forms.Button btnB11;
        private System.Windows.Forms.Button btnB12;
        private System.Windows.Forms.Button btnB13;
        private System.Windows.Forms.Button btnB14;
        private System.Windows.Forms.Button btnB15;
        private System.Windows.Forms.Button btnB16;
        private System.Windows.Forms.Button btnB17;
        private System.Windows.Forms.Button btnDongban;
        private System.Windows.Forms.Button btnChuyenban;
        private System.Windows.Forms.Button btnLammoi;
    }
}