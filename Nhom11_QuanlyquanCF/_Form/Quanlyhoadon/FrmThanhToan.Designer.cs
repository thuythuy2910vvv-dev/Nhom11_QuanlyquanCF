using System;

namespace Nhom11_QuanlyquanCF._Form.Quanlyhoadon
{
    partial class FrmThanhToan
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
            this.panel = new System.Windows.Forms.Panel();
            this.btnTinhtongtien = new System.Windows.Forms.Button();
            this.txtTongthanhtoan = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cboPhuongthuc = new System.Windows.Forms.ComboBox();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnLammoi = new System.Windows.Forms.Button();
            this.btnXacnhan = new System.Windows.Forms.Button();
            this.dgvChitietthanhtoan = new System.Windows.Forms.DataGridView();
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pctAvatar = new System.Windows.Forms.PictureBox();
            this.lblMota = new System.Windows.Forms.Label();
            this.lblTieude = new System.Windows.Forms.Label();
            this.panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChitietthanhtoan)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctAvatar)).BeginInit();
            this.SuspendLayout();
            // 
            // panel
            // 
            this.panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(234)))));
            this.panel.Controls.Add(this.btnTinhtongtien);
            this.panel.Controls.Add(this.txtTongthanhtoan);
            this.panel.Controls.Add(this.label7);
            this.panel.Controls.Add(this.label6);
            this.panel.Controls.Add(this.cboPhuongthuc);
            this.panel.Controls.Add(this.btnIn);
            this.panel.Controls.Add(this.btnLammoi);
            this.panel.Controls.Add(this.btnXacnhan);
            this.panel.Controls.Add(this.dgvChitietthanhtoan);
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
            this.panel.Location = new System.Drawing.Point(0, 38);
            this.panel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel.Name = "panel";
            this.panel.Size = new System.Drawing.Size(1108, 532);
            this.panel.TabIndex = 4;
            // 
            // btnTinhtongtien
            // 
            this.btnTinhtongtien.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTinhtongtien.Location = new System.Drawing.Point(95, 388);
            this.btnTinhtongtien.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTinhtongtien.Name = "btnTinhtongtien";
            this.btnTinhtongtien.Size = new System.Drawing.Size(108, 55);
            this.btnTinhtongtien.TabIndex = 20;
            this.btnTinhtongtien.Text = "Tổng tiền";
            this.btnTinhtongtien.UseVisualStyleBackColor = true;
            this.btnTinhtongtien.Click += new System.EventHandler(this.btnTinhtongtien_Click);
            // 
            // txtTongthanhtoan
            // 
            this.txtTongthanhtoan.Location = new System.Drawing.Point(692, 81);
            this.txtTongthanhtoan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTongthanhtoan.Name = "txtTongthanhtoan";
            this.txtTongthanhtoan.Size = new System.Drawing.Size(229, 22);
            this.txtTongthanhtoan.TabIndex = 19;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(503, 81);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 19);
            this.label7.TabIndex = 18;
            this.label7.Text = "Tổng Thanh toán";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(503, 48);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(168, 19);
            this.label6.TabIndex = 17;
            this.label6.Text = "Phương thức thanh toán";
            // 
            // cboPhuongthuc
            // 
            this.cboPhuongthuc.FormattingEnabled = true;
            this.cboPhuongthuc.Items.AddRange(new object[] {
            "Tiền mặt",
            "Chuyển khoản"});
            this.cboPhuongthuc.Location = new System.Drawing.Point(692, 47);
            this.cboPhuongthuc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboPhuongthuc.Name = "cboPhuongthuc";
            this.cboPhuongthuc.Size = new System.Drawing.Size(205, 24);
            this.cboPhuongthuc.TabIndex = 16;
            // 
            // btnIn
            // 
            this.btnIn.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.Location = new System.Drawing.Point(717, 393);
            this.btnIn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(109, 49);
            this.btnIn.TabIndex = 14;
            this.btnIn.Text = "In hóa đơn";
            this.btnIn.UseVisualStyleBackColor = true;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnLammoi
            // 
            this.btnLammoi.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLammoi.Location = new System.Drawing.Point(537, 388);
            this.btnLammoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLammoi.Name = "btnLammoi";
            this.btnLammoi.Size = new System.Drawing.Size(104, 55);
            this.btnLammoi.TabIndex = 12;
            this.btnLammoi.Text = "Làm mới";
            this.btnLammoi.UseVisualStyleBackColor = true;
            this.btnLammoi.Click += new System.EventHandler(this.btnLammoi_Click);
            // 
            // btnXacnhan
            // 
            this.btnXacnhan.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXacnhan.Location = new System.Drawing.Point(311, 388);
            this.btnXacnhan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnXacnhan.Name = "btnXacnhan";
            this.btnXacnhan.Size = new System.Drawing.Size(108, 55);
            this.btnXacnhan.TabIndex = 11;
            this.btnXacnhan.Text = "Xác nhận thanh toán";
            this.btnXacnhan.UseVisualStyleBackColor = true;
            this.btnXacnhan.Click += new System.EventHandler(this.btnXacnhan_Click);
            // 
            // dgvChitietthanhtoan
            // 
            this.dgvChitietthanhtoan.BackgroundColor = System.Drawing.Color.White;
            this.dgvChitietthanhtoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChitietthanhtoan.Location = new System.Drawing.Point(71, 198);
            this.dgvChitietthanhtoan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvChitietthanhtoan.Name = "dgvChitietthanhtoan";
            this.dgvChitietthanhtoan.RowHeadersWidth = 62;
            this.dgvChitietthanhtoan.RowTemplate.Height = 28;
            this.dgvChitietthanhtoan.Size = new System.Drawing.Size(647, 154);
            this.dgvChitietthanhtoan.TabIndex = 10;
            // 
            // cboTrangthai
            // 
            this.cboTrangthai.FormattingEnabled = true;
            this.cboTrangthai.Location = new System.Drawing.Point(215, 146);
            this.cboTrangthai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboTrangthai.Name = "cboTrangthai";
            this.cboTrangthai.Size = new System.Drawing.Size(229, 24);
            this.cboTrangthai.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(32, 146);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(148, 19);
            this.label5.TabIndex = 8;
            this.label5.Text = "Trạng thái thanh toán";
            // 
            // mskNgaylap
            // 
            this.mskNgaylap.Location = new System.Drawing.Point(215, 116);
            this.mskNgaylap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.mskNgaylap.Mask = "00/00/0000";
            this.mskNgaylap.Name = "mskNgaylap";
            this.mskNgaylap.Size = new System.Drawing.Size(229, 22);
            this.mskNgaylap.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(32, 118);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 19);
            this.label4.TabIndex = 6;
            this.label4.Text = "Ngày lập";
            // 
            // txttenthungân
            // 
            this.txttenthungân.Location = new System.Drawing.Point(215, 89);
            this.txttenthungân.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txttenthungân.Name = "txttenthungân";
            this.txttenthungân.Size = new System.Drawing.Size(229, 22);
            this.txttenthungân.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(32, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 19);
            this.label3.TabIndex = 4;
            this.label3.Text = "Thu ngân";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(32, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 19);
            this.label2.TabIndex = 3;
            this.label2.Text = "Số bàn";
            // 
            // txtSoban
            // 
            this.txtSoban.Location = new System.Drawing.Point(215, 58);
            this.txtSoban.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSoban.Name = "txtSoban";
            this.txtSoban.Size = new System.Drawing.Size(229, 22);
            this.txtSoban.TabIndex = 2;
            // 
            // txtMahoadon
            // 
            this.txtMahoadon.Location = new System.Drawing.Point(215, 28);
            this.txtMahoadon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMahoadon.Name = "txtMahoadon";
            this.txtMahoadon.Size = new System.Drawing.Size(229, 22);
            this.txtMahoadon.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(32, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã hóa đơn";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            this.pnlHeader.Controls.Add(this.pctAvatar);
            this.pnlHeader.Controls.Add(this.lblMota);
            this.pnlHeader.Controls.Add(this.lblTieude);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1079, 62);
            this.pnlHeader.TabIndex = 6;
            // 
            // pctAvatar
            // 
            this.pctAvatar.Location = new System.Drawing.Point(721, 10);
            this.pctAvatar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pctAvatar.Name = "pctAvatar";
            this.pctAvatar.Size = new System.Drawing.Size(72, 41);
            this.pctAvatar.TabIndex = 3;
            this.pctAvatar.TabStop = false;
            // 
            // lblMota
            // 
            this.lblMota.AutoSize = true;
            this.lblMota.ForeColor = System.Drawing.Color.White;
            this.lblMota.Location = new System.Drawing.Point(3, 43);
            this.lblMota.Name = "lblMota";
            this.lblMota.Size = new System.Drawing.Size(305, 16);
            this.lblMota.TabIndex = 1;
            this.lblMota.Text = "Quản lý danh sách khách hàng thanh toán hóa đơn";
            // 
            // lblTieude
            // 
            this.lblTieude.AutoSize = true;
            this.lblTieude.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieude.ForeColor = System.Drawing.Color.White;
            this.lblTieude.Location = new System.Drawing.Point(5, 4);
            this.lblTieude.Name = "lblTieude";
            this.lblTieude.Size = new System.Drawing.Size(358, 41);
            this.lblTieude.TabIndex = 0;
            this.lblTieude.Text = "QUẢN LÝ THANH TOÁN";
            // 
            // FrmThanhToan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1079, 540);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.panel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmThanhToan";
            this.Text = "FrmThanhToan";
            this.panel.ResumeLayout(false);
            this.panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChitietthanhtoan)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctAvatar)).EndInit();
            this.ResumeLayout(false);

        }

        private void btn_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnLammoi;
        private System.Windows.Forms.Button btnXacnhan;
        private System.Windows.Forms.DataGridView dgvChitietthanhtoan;
        private System.Windows.Forms.ComboBox cboTrangthai;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.MaskedTextBox mskNgaylap;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txttenthungân;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSoban;
        private System.Windows.Forms.TextBox txtMahoadon;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox pctAvatar;
        private System.Windows.Forms.Label lblMota;
        private System.Windows.Forms.Label lblTieude;
        private System.Windows.Forms.ComboBox cboPhuongthuc;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTongthanhtoan;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnTinhtongtien;
    }
}