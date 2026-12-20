namespace Nhom11_QuanlyquanCF._Form.Quanlykho
{
    partial class FrmCongThuc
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblMota = new System.Windows.Forms.Label();
            this.lblTieude = new System.Windows.Forms.Label();
            this.pnlCongcu = new System.Windows.Forms.Panel();
            this.txtGiaban = new System.Windows.Forms.TextBox();
            this.cboChonDU = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnLammoi = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSuadinhluong = new System.Windows.Forms.Button();
            this.btnThemNL = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.dgvCongthuc = new System.Windows.Forms.DataGridView();
            this.colSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaNL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenNL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colĐinhLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colĐVT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlChitietdinhluong = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.txtĐVT = new System.Windows.Forms.TextBox();
            this.cboNguyenLieu = new System.Windows.Forms.ComboBox();
            this.txtĐinhluong = new System.Windows.Forms.TextBox();
            this.txtTenmon = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnXoaCT = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlCongcu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCongthuc)).BeginInit();
            this.pnlChitietdinhluong.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            this.pnlHeader.Controls.Add(this.lblMota);
            this.pnlHeader.Controls.Add(this.lblTieude);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1788, 102);
            this.pnlHeader.TabIndex = 31;
            // 
            // lblMota
            // 
            this.lblMota.AutoSize = true;
            this.lblMota.ForeColor = System.Drawing.Color.White;
            this.lblMota.Location = new System.Drawing.Point(26, 70);
            this.lblMota.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMota.Name = "lblMota";
            this.lblMota.Size = new System.Drawing.Size(407, 19);
            this.lblMota.TabIndex = 1;
            this.lblMota.Text = "Thiết lập định lượng nguyên liệu tiêu hao cho từng đồ uống";
            // 
            // lblTieude
            // 
            this.lblTieude.AutoSize = true;
            this.lblTieude.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieude.ForeColor = System.Drawing.Color.White;
            this.lblTieude.Location = new System.Drawing.Point(9, 8);
            this.lblTieude.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieude.Name = "lblTieude";
            this.lblTieude.Size = new System.Drawing.Size(470, 41);
            this.lblTieude.TabIndex = 0;
            this.lblTieude.Text = "QUẢN LÝ CÔNG THỨC PHA CHẾ";
            // 
            // pnlCongcu
            // 
            this.pnlCongcu.Controls.Add(this.txtGiaban);
            this.pnlCongcu.Controls.Add(this.cboChonDU);
            this.pnlCongcu.Controls.Add(this.label2);
            this.pnlCongcu.Controls.Add(this.btnLammoi);
            this.pnlCongcu.Controls.Add(this.label1);
            this.pnlCongcu.Location = new System.Drawing.Point(16, 102);
            this.pnlCongcu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlCongcu.Name = "pnlCongcu";
            this.pnlCongcu.Size = new System.Drawing.Size(1420, 61);
            this.pnlCongcu.TabIndex = 33;
            // 
            // txtGiaban
            // 
            this.txtGiaban.Location = new System.Drawing.Point(856, 16);
            this.txtGiaban.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtGiaban.Name = "txtGiaban";
            this.txtGiaban.ReadOnly = true;
            this.txtGiaban.Size = new System.Drawing.Size(278, 27);
            this.txtGiaban.TabIndex = 17;
            // 
            // cboChonDU
            // 
            this.cboChonDU.FormattingEnabled = true;
            this.cboChonDU.Location = new System.Drawing.Point(155, 15);
            this.cboChonDU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboChonDU.Name = "cboChonDU";
            this.cboChonDU.Size = new System.Drawing.Size(443, 27);
            this.cboChonDU.TabIndex = 8;
            this.cboChonDU.SelectedIndexChanged += new System.EventHandler(this.cboChonDU_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(710, 19);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 19);
            this.label2.TabIndex = 6;
            this.label2.Text = "Giá bán (VNĐ):";
            // 
            // btnLammoi
            // 
            this.btnLammoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnLammoi.Location = new System.Drawing.Point(1237, 6);
            this.btnLammoi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLammoi.Name = "btnLammoi";
            this.btnLammoi.Size = new System.Drawing.Size(135, 49);
            this.btnLammoi.TabIndex = 5;
            this.btnLammoi.Text = "Làm mới";
            this.btnLammoi.UseVisualStyleBackColor = false;
            this.btnLammoi.Click += new System.EventHandler(this.btnLammoi_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Chọn đồ uống:";
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(-4, 9);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1503, 82);
            this.panel1.TabIndex = 32;
            // 
            // btnSuadinhluong
            // 
            this.btnSuadinhluong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnSuadinhluong.Location = new System.Drawing.Point(301, 187);
            this.btnSuadinhluong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSuadinhluong.Name = "btnSuadinhluong";
            this.btnSuadinhluong.Size = new System.Drawing.Size(133, 49);
            this.btnSuadinhluong.TabIndex = 35;
            this.btnSuadinhluong.Text = "Sửa định lượng";
            this.btnSuadinhluong.UseVisualStyleBackColor = false;
            this.btnSuadinhluong.Click += new System.EventHandler(this.btnSuadinhluong_Click);
            // 
            // btnThemNL
            // 
            this.btnThemNL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnThemNL.Location = new System.Drawing.Point(16, 187);
            this.btnThemNL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThemNL.Name = "btnThemNL";
            this.btnThemNL.Size = new System.Drawing.Size(131, 49);
            this.btnThemNL.TabIndex = 34;
            this.btnThemNL.Text = "Thêm nguyên liệu";
            this.btnThemNL.UseVisualStyleBackColor = false;
            this.btnThemNL.Click += new System.EventHandler(this.btnThemNL_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnLuu.Location = new System.Drawing.Point(1530, 682);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(124, 48);
            this.btnLuu.TabIndex = 39;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // dgvCongthuc
            // 
            this.dgvCongthuc.AllowUserToAddRows = false;
            this.dgvCongthuc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCongthuc.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCongthuc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvCongthuc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCongthuc.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSTT,
            this.colMaNL,
            this.colTenNL,
            this.colĐinhLuong,
            this.colĐVT});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCongthuc.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvCongthuc.EnableHeadersVisualStyles = false;
            this.dgvCongthuc.Location = new System.Drawing.Point(16, 246);
            this.dgvCongthuc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvCongthuc.MultiSelect = false;
            this.dgvCongthuc.Name = "dgvCongthuc";
            this.dgvCongthuc.ReadOnly = true;
            this.dgvCongthuc.RowHeadersVisible = false;
            this.dgvCongthuc.RowHeadersWidth = 62;
            this.dgvCongthuc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCongthuc.Size = new System.Drawing.Size(1384, 172);
            this.dgvCongthuc.TabIndex = 37;
            this.dgvCongthuc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCongthuc_CellClick);
            // 
            // colSTT
            // 
            this.colSTT.HeaderText = "STT";
            this.colSTT.MinimumWidth = 8;
            this.colSTT.Name = "colSTT";
            this.colSTT.ReadOnly = true;
            // 
            // colMaNL
            // 
            this.colMaNL.HeaderText = "Mã nguyên liệu";
            this.colMaNL.MinimumWidth = 8;
            this.colMaNL.Name = "colMaNL";
            this.colMaNL.ReadOnly = true;
            // 
            // colTenNL
            // 
            this.colTenNL.HeaderText = "Tên nguyên liệu";
            this.colTenNL.MinimumWidth = 8;
            this.colTenNL.Name = "colTenNL";
            this.colTenNL.ReadOnly = true;
            // 
            // colĐinhLuong
            // 
            this.colĐinhLuong.HeaderText = "Định lượng";
            this.colĐinhLuong.MinimumWidth = 8;
            this.colĐinhLuong.Name = "colĐinhLuong";
            this.colĐinhLuong.ReadOnly = true;
            // 
            // colĐVT
            // 
            this.colĐVT.HeaderText = "Đơn vị tính";
            this.colĐVT.MinimumWidth = 8;
            this.colĐVT.Name = "colĐVT";
            this.colĐVT.ReadOnly = true;
            // 
            // pnlChitietdinhluong
            // 
            this.pnlChitietdinhluong.Controls.Add(this.label3);
            this.pnlChitietdinhluong.Controls.Add(this.txtĐVT);
            this.pnlChitietdinhluong.Controls.Add(this.cboNguyenLieu);
            this.pnlChitietdinhluong.Controls.Add(this.txtĐinhluong);
            this.pnlChitietdinhluong.Controls.Add(this.txtTenmon);
            this.pnlChitietdinhluong.Controls.Add(this.label11);
            this.pnlChitietdinhluong.Controls.Add(this.label10);
            this.pnlChitietdinhluong.Controls.Add(this.label9);
            this.pnlChitietdinhluong.Controls.Add(this.label4);
            this.pnlChitietdinhluong.Location = new System.Drawing.Point(16, 419);
            this.pnlChitietdinhluong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlChitietdinhluong.Name = "pnlChitietdinhluong";
            this.pnlChitietdinhluong.Size = new System.Drawing.Size(1110, 212);
            this.pnlChitietdinhluong.TabIndex = 38;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(665, 183);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 19);
            this.label3.TabIndex = 17;
            this.label3.Text = "Đơn vị tính:";
            // 
            // txtĐVT
            // 
            this.txtĐVT.Location = new System.Drawing.Point(798, 175);
            this.txtĐVT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtĐVT.Name = "txtĐVT";
            this.txtĐVT.ReadOnly = true;
            this.txtĐVT.Size = new System.Drawing.Size(308, 27);
            this.txtĐVT.TabIndex = 16;
            // 
            // cboNguyenLieu
            // 
            this.cboNguyenLieu.FormattingEnabled = true;
            this.cboNguyenLieu.Location = new System.Drawing.Point(184, 172);
            this.cboNguyenLieu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboNguyenLieu.Name = "cboNguyenLieu";
            this.cboNguyenLieu.Size = new System.Drawing.Size(308, 27);
            this.cboNguyenLieu.TabIndex = 15;
            this.cboNguyenLieu.SelectedIndexChanged += new System.EventHandler(this.cboNguyenLieu_SelectedIndexChanged);
            // 
            // txtĐinhluong
            // 
            this.txtĐinhluong.Location = new System.Drawing.Point(798, 81);
            this.txtĐinhluong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtĐinhluong.Name = "txtĐinhluong";
            this.txtĐinhluong.Size = new System.Drawing.Size(308, 27);
            this.txtĐinhluong.TabIndex = 9;
            // 
            // txtTenmon
            // 
            this.txtTenmon.Location = new System.Drawing.Point(184, 81);
            this.txtTenmon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTenmon.Name = "txtTenmon";
            this.txtTenmon.ReadOnly = true;
            this.txtTenmon.Size = new System.Drawing.Size(308, 27);
            this.txtTenmon.TabIndex = 8;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(40, 180);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(96, 19);
            this.label11.TabIndex = 7;
            this.label11.Text = "Nguyên liệu:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(665, 89);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(90, 19);
            this.label10.TabIndex = 6;
            this.label10.Text = "Định lượng:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(40, 89);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(105, 19);
            this.label9.TabIndex = 5;
            this.label9.Text = "Món đồ uống:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(40, 27);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(264, 18);
            this.label4.TabIndex = 0;
            this.label4.Text = "Chi tiết định lượng món đang chọn";
            // 
            // btnXoaCT
            // 
            this.btnXoaCT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnXoaCT.Location = new System.Drawing.Point(589, 187);
            this.btnXoaCT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXoaCT.Name = "btnXoaCT";
            this.btnXoaCT.Size = new System.Drawing.Size(142, 49);
            this.btnXoaCT.TabIndex = 36;
            this.btnXoaCT.Text = "Xóa khỏi công thức";
            this.btnXoaCT.UseVisualStyleBackColor = false;
            this.btnXoaCT.Click += new System.EventHandler(this.btnXoaCT_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnHuy.Location = new System.Drawing.Point(1664, 682);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(124, 48);
            this.btnHuy.TabIndex = 40;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // FrmCongThuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(234)))));
            this.ClientSize = new System.Drawing.Size(1482, 653);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlCongcu);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSuadinhluong);
            this.Controls.Add(this.btnThemNL);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.dgvCongthuc);
            this.Controls.Add(this.pnlChitietdinhluong);
            this.Controls.Add(this.btnXoaCT);
            this.Controls.Add(this.btnHuy);
            this.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "FrmCongThuc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BYTE - QUẢN LÝ CÔNG THỨC PHA CHẾ";
            this.Load += new System.EventHandler(this.FrmCongThuc_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCongcu.ResumeLayout(false);
            this.pnlCongcu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCongthuc)).EndInit();
            this.pnlChitietdinhluong.ResumeLayout(false);
            this.pnlChitietdinhluong.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblMota;
        private System.Windows.Forms.Label lblTieude;
        private System.Windows.Forms.Panel pnlCongcu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnLammoi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSuadinhluong;
        private System.Windows.Forms.Button btnThemNL;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.DataGridView dgvCongthuc;
        private System.Windows.Forms.Panel pnlChitietdinhluong;
        private System.Windows.Forms.TextBox txtĐVT;
        private System.Windows.Forms.ComboBox cboNguyenLieu;
        private System.Windows.Forms.TextBox txtĐinhluong;
        private System.Windows.Forms.TextBox txtTenmon;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnXoaCT;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.TextBox txtGiaban;
        private System.Windows.Forms.ComboBox cboChonDU;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaNL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colĐinhLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colĐVT;
        private System.Windows.Forms.Label label3;
    }
}