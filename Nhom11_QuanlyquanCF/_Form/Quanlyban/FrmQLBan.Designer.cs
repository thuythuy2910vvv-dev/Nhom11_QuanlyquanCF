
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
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
            this.btnDongban = new System.Windows.Forms.Button();
            this.btnChuyenban = new System.Windows.Forms.Button();
            this.btnLammoi = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlSoban.SuspendLayout();
            this.pnlTongban.SuspendLayout();
            this.pnlBantrong.SuspendLayout();
            this.pnlDangphucvu.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.flpDanhsachban.SuspendLayout();
            this.SuspendLayout();

            // FrmQLBan
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 234);
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Name = "FrmQLBan";
            this.Text = "Quản lý bàn";

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(150, 118, 94);
            this.pnlHeader.Controls.Add(this.lblMota);
            this.pnlHeader.Controls.Add(this.lblTieude);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 76);
            this.pnlHeader.TabIndex = 0;

            // lblTieude
            this.lblTieude.AutoSize = true;
            this.lblTieude.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTieude.ForeColor = System.Drawing.Color.White;
            this.lblTieude.Location = new System.Drawing.Point(24, 9);
            this.lblTieude.Name = "lblTieude";
            this.lblTieude.Size = new System.Drawing.Size(176, 40);
            this.lblTieude.TabIndex = 0;
            this.lblTieude.Text = "QUẢN LÝ BÀN";

            // lblMota
            this.lblMota.AutoSize = true;
            this.lblMota.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMota.ForeColor = System.Drawing.Color.White;
            this.lblMota.Location = new System.Drawing.Point(28, 49);
            this.lblMota.Name = "lblMota";
            this.lblMota.Size = new System.Drawing.Size(240, 20);
            this.lblMota.TabIndex = 1;
            this.lblMota.Text = "Theo dõi trạng thái bàn trong quán";

            // pnlMain
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(248, 243, 234);
            this.pnlMain.Controls.Add(this.pnlSoban);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 76);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(18);
            this.pnlMain.Size = new System.Drawing.Size(1100, 624);
            this.pnlMain.TabIndex = 1;

            // pnlSoban
            this.pnlSoban.BackColor = System.Drawing.Color.FromArgb(248, 243, 234);
            this.pnlSoban.Controls.Add(this.pnlTongban);
            this.pnlSoban.Controls.Add(this.pnlBantrong);
            this.pnlSoban.Controls.Add(this.pnlDangphucvu);
            this.pnlSoban.Controls.Add(this.tableLayoutPanel1);
            this.pnlSoban.Controls.Add(this.lblTieudeSodo);
            this.pnlSoban.Controls.Add(this.lblBantrongthongbao);
            this.pnlSoban.Controls.Add(this.lblDangphucvu);
            this.pnlSoban.Controls.Add(this.flpDanhsachban);
            this.pnlSoban.Controls.Add(this.btnDongban);
            this.pnlSoban.Controls.Add(this.btnChuyenban);
            this.pnlSoban.Controls.Add(this.btnLammoi);
            this.pnlSoban.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSoban.Location = new System.Drawing.Point(18, 18);
            this.pnlSoban.Name = "pnlSoban";
            this.pnlSoban.Size = new System.Drawing.Size(1064, 588);
            this.pnlSoban.TabIndex = 0;

            // pnlTongban
            this.pnlTongban.BackColor = System.Drawing.Color.White;
            this.pnlTongban.Controls.Add(this.lblTongban);
            this.pnlTongban.Controls.Add(this.label1);
            this.pnlTongban.Location = new System.Drawing.Point(5, 5);
            this.pnlTongban.Name = "pnlTongban";
            this.pnlTongban.Size = new System.Drawing.Size(310, 85);
            this.pnlTongban.TabIndex = 0;

            this.lblTongban.AutoSize = true;
            this.lblTongban.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTongban.ForeColor = System.Drawing.Color.FromArgb(150, 118, 94);
            this.lblTongban.Location = new System.Drawing.Point(20, 7);
            this.lblTongban.Name = "lblTongban";
            this.lblTongban.Size = new System.Drawing.Size(38, 46);
            this.lblTongban.TabIndex = 0;
            this.lblTongban.Text = "0";

            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(22, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tổng bàn";

            // pnlBantrong
            this.pnlBantrong.BackColor = System.Drawing.Color.White;
            this.pnlBantrong.Controls.Add(this.lblBantrong);
            this.pnlBantrong.Controls.Add(this.label2);
            this.pnlBantrong.Location = new System.Drawing.Point(345, 5);
            this.pnlBantrong.Name = "pnlBantrong";
            this.pnlBantrong.Size = new System.Drawing.Size(310, 85);
            this.pnlBantrong.TabIndex = 1;

            this.lblBantrong.AutoSize = true;
            this.lblBantrong.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBantrong.ForeColor = System.Drawing.Color.FromArgb(75, 145, 100);
            this.lblBantrong.Location = new System.Drawing.Point(20, 7);
            this.lblBantrong.Name = "lblBantrong";
            this.lblBantrong.Size = new System.Drawing.Size(38, 46);
            this.lblBantrong.TabIndex = 0;
            this.lblBantrong.Text = "0";

            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(22, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Bàn trống";

            // pnlDangphucvu
            this.pnlDangphucvu.BackColor = System.Drawing.Color.White;
            this.pnlDangphucvu.Controls.Add(this.lblDPV);
            this.pnlDangphucvu.Controls.Add(this.label3);
            this.pnlDangphucvu.Location = new System.Drawing.Point(685, 5);
            this.pnlDangphucvu.Name = "pnlDangphucvu";
            this.pnlDangphucvu.Size = new System.Drawing.Size(310, 85);
            this.pnlDangphucvu.TabIndex = 2;

            this.lblDPV.AutoSize = true;
            this.lblDPV.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblDPV.ForeColor = System.Drawing.Color.FromArgb(190, 125, 75);
            this.lblDPV.Location = new System.Drawing.Point(20, 7);
            this.lblDPV.Name = "lblDPV";
            this.lblDPV.Size = new System.Drawing.Size(38, 46);
            this.lblDPV.TabIndex = 0;
            this.lblDPV.Text = "0";

            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(22, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 23);
            this.label3.TabIndex = 1;
            this.label3.Text = "Đang phục vụ";

            // Tiêu đề sơ đồ
            this.lblTieudeSodo.AutoSize = true;
            this.lblTieudeSodo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieudeSodo.ForeColor = System.Drawing.Color.FromArgb(90, 65, 48);
            this.lblTieudeSodo.Location = new System.Drawing.Point(5, 110);
            this.lblTieudeSodo.Name = "lblTieudeSodo";
            this.lblTieudeSodo.Size = new System.Drawing.Size(130, 30);
            this.lblTieudeSodo.TabIndex = 3;
            this.lblTieudeSodo.Text = "Sơ đồ bàn";

            // Chú thích
            this.lblBantrongthongbao.AutoSize = true;
            this.lblBantrongthongbao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBantrongthongbao.ForeColor = System.Drawing.Color.FromArgb(75, 145, 100);
            this.lblBantrongthongbao.Location = new System.Drawing.Point(650, 116);
            this.lblBantrongthongbao.Name = "lblBantrongthongbao";
            this.lblBantrongthongbao.Size = new System.Drawing.Size(83, 20);
            this.lblBantrongthongbao.TabIndex = 4;
            this.lblBantrongthongbao.Text = "● Bàn trống";

            this.lblDangphucvu.AutoSize = true;
            this.lblDangphucvu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDangphucvu.ForeColor = System.Drawing.Color.FromArgb(190, 125, 75);
            this.lblDangphucvu.Location = new System.Drawing.Point(790, 116);
            this.lblDangphucvu.Name = "lblDangphucvu";
            this.lblDangphucvu.Size = new System.Drawing.Size(112, 20);
            this.lblDangphucvu.TabIndex = 5;
            this.lblDangphucvu.Text = "● Đang phục vụ";

            // tableLayoutPanel1
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(5, 145);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1, 1);
            this.tableLayoutPanel1.TabIndex = 6;

            // flpDanhsachban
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
            this.flpDanhsachban.Location = new System.Drawing.Point(5, 150);
            this.flpDanhsachban.Name = "flpDanhsachban";
            this.flpDanhsachban.Padding = new System.Windows.Forms.Padding(10);
            this.flpDanhsachban.Size = new System.Drawing.Size(990, 340);
            this.flpDanhsachban.TabIndex = 7;

            // Các nút bàn mẫu
            System.Windows.Forms.Button[] buttons = {
                btnB1, btnB2, btnB3, btnB4, btnB5, btnB6, btnB7,
                btnB8, btnB9, btnB10, btnB11, btnB12, btnB13, btnB14
            };

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].BackColor = System.Drawing.Color.FromArgb(224, 240, 229);
                buttons[i].FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                buttons[i].FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(150, 190, 160);
                buttons[i].Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                buttons[i].ForeColor = System.Drawing.Color.FromArgb(65, 85, 65);
                buttons[i].Name = "btnB" + (i + 1);
                buttons[i].Size = new System.Drawing.Size(150, 100);
                buttons[i].Margin = new System.Windows.Forms.Padding(8);
                buttons[i].Text = "Bàn " + (i + 1).ToString("00") + "\r\nTrống";
                buttons[i].UseVisualStyleBackColor = false;
            }

            // btnDongban
            this.btnDongban.BackColor = System.Drawing.Color.FromArgb(150, 118, 94);
            this.btnDongban.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDongban.FlatAppearance.BorderSize = 0;
            this.btnDongban.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDongban.ForeColor = System.Drawing.Color.White;
            this.btnDongban.Location = new System.Drawing.Point(620, 515);
            this.btnDongban.Name = "btnDongban";
            this.btnDongban.Size = new System.Drawing.Size(120, 40);
            this.btnDongban.TabIndex = 8;
            this.btnDongban.Text = "Đóng bàn";
            this.btnDongban.UseVisualStyleBackColor = false;

            // btnChuyenban
            this.btnChuyenban.BackColor = System.Drawing.Color.FromArgb(190, 155, 125);
            this.btnChuyenban.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenban.FlatAppearance.BorderSize = 0;
            this.btnChuyenban.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnChuyenban.ForeColor = System.Drawing.Color.White;
            this.btnChuyenban.Location = new System.Drawing.Point(755, 515);
            this.btnChuyenban.Name = "btnChuyenban";
            this.btnChuyenban.Size = new System.Drawing.Size(120, 40);
            this.btnChuyenban.TabIndex = 9;
            this.btnChuyenban.Text = "Chuyển bàn";
            this.btnChuyenban.UseVisualStyleBackColor = false;
            this.btnChuyenban.Click += new System.EventHandler(this.btnChuyenban_Click);

            // btnLammoi
            this.btnLammoi.BackColor = System.Drawing.Color.FromArgb(105, 135, 105);
            this.btnLammoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLammoi.FlatAppearance.BorderSize = 0;
            this.btnLammoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLammoi.ForeColor = System.Drawing.Color.White;
            this.btnLammoi.Location = new System.Drawing.Point(890, 515);
            this.btnLammoi.Name = "btnLammoi";
            this.btnLammoi.Size = new System.Drawing.Size(105, 40);
            this.btnLammoi.TabIndex = 10;
            this.btnLammoi.Text = "Làm mới";
            this.btnLammoi.UseVisualStyleBackColor = false;
            this.btnLammoi.Click += new System.EventHandler(this.btnLammoi_Click);

            // Add controls
            this.pnlSoban.ResumeLayout(false);
            this.pnlSoban.PerformLayout();
            this.pnlDangphucvu.ResumeLayout(false);
            this.pnlDangphucvu.PerformLayout();
            this.pnlBantrong.ResumeLayout(false);
            this.pnlBantrong.PerformLayout();
            this.pnlTongban.ResumeLayout(false);
            this.pnlTongban.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.flpDanhsachban.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();

            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);
        }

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
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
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
        private System.Windows.Forms.Button btnDongban;
        private System.Windows.Forms.Button btnChuyenban;
        private System.Windows.Forms.Button btnLammoi;
    }
}
