namespace Nhom11_QuanlyquanCF._Form.Quanlykho
{
    partial class FrmNguyenLieu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnLuu = new System.Windows.Forms.Button();
            this.dgvNguyenLieu = new System.Windows.Forms.DataGridView();
            this.colSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaNL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenNL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colĐVT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoluongton = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTontoithieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangthai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlThongtinNL = new System.Windows.Forms.Panel();
            this.txtTontoithieu = new System.Windows.Forms.TextBox();
            this.cboĐVT2 = new System.Windows.Forms.ComboBox();
            this.cboTrangthai2 = new System.Windows.Forms.ComboBox();
            this.txtTenNL = new System.Windows.Forms.TextBox();
            this.txtSoluongton = new System.Windows.Forms.TextBox();
            this.txtMaNL = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnXoaNL = new System.Windows.Forms.Button();
            this.btnThongbao = new System.Windows.Forms.Button();
            this.lblTenNV = new System.Windows.Forms.Label();
            this.lblMota = new System.Windows.Forms.Label();
            this.lblTieude = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pctAvatar = new System.Windows.Forms.PictureBox();
            this.pnlCongcu = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnLammoi = new System.Windows.Forms.Button();
            this.btnTimkiem = new System.Windows.Forms.Button();
            this.cboTrangthai1 = new System.Windows.Forms.ComboBox();
            this.cboĐVT1 = new System.Windows.Forms.ComboBox();
            this.txtTimkiem = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSuaNL = new System.Windows.Forms.Button();
            this.btnThemNL = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguyenLieu)).BeginInit();
            this.pnlThongtinNL.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctAvatar)).BeginInit();
            this.pnlCongcu.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnLuu.Location = new System.Drawing.Point(1336, 569);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(124, 48);
            this.btnLuu.TabIndex = 28;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // dgvNguyenLieu
            // 
            this.dgvNguyenLieu.AllowUserToAddRows = false;
            this.dgvNguyenLieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNguyenLieu.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvNguyenLieu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvNguyenLieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNguyenLieu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSTT,
            this.colMaNL,
            this.colTenNL,
            this.colĐVT,
            this.colSoluongton,
            this.colTontoithieu,
            this.colTrangthai});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvNguyenLieu.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvNguyenLieu.EnableHeadersVisualStyles = false;
            this.dgvNguyenLieu.Location = new System.Drawing.Point(86, 271);
            this.dgvNguyenLieu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvNguyenLieu.MultiSelect = false;
            this.dgvNguyenLieu.Name = "dgvNguyenLieu";
            this.dgvNguyenLieu.ReadOnly = true;
            this.dgvNguyenLieu.RowHeadersVisible = false;
            this.dgvNguyenLieu.RowHeadersWidth = 62;
            this.dgvNguyenLieu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNguyenLieu.Size = new System.Drawing.Size(1476, 242);
            this.dgvNguyenLieu.TabIndex = 26;
            this.dgvNguyenLieu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNguyenLieu_CellClick);
            this.dgvNguyenLieu.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvNguyenLieu_CellFormatting);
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
            // colĐVT
            // 
            this.colĐVT.HeaderText = "Đơn vị tính";
            this.colĐVT.MinimumWidth = 8;
            this.colĐVT.Name = "colĐVT";
            this.colĐVT.ReadOnly = true;
            // 
            // colSoluongton
            // 
            this.colSoluongton.HeaderText = "Số lượng tồn";
            this.colSoluongton.MinimumWidth = 8;
            this.colSoluongton.Name = "colSoluongton";
            this.colSoluongton.ReadOnly = true;
            // 
            // colTontoithieu
            // 
            this.colTontoithieu.HeaderText = "Tồn tối thiểu";
            this.colTontoithieu.MinimumWidth = 8;
            this.colTontoithieu.Name = "colTontoithieu";
            this.colTontoithieu.ReadOnly = true;
            // 
            // colTrangthai
            // 
            this.colTrangthai.HeaderText = "Trạng thái";
            this.colTrangthai.MinimumWidth = 8;
            this.colTrangthai.Name = "colTrangthai";
            this.colTrangthai.ReadOnly = true;
            // 
            // pnlThongtinNL
            // 
            this.pnlThongtinNL.Controls.Add(this.txtTontoithieu);
            this.pnlThongtinNL.Controls.Add(this.cboĐVT2);
            this.pnlThongtinNL.Controls.Add(this.cboTrangthai2);
            this.pnlThongtinNL.Controls.Add(this.txtTenNL);
            this.pnlThongtinNL.Controls.Add(this.txtSoluongton);
            this.pnlThongtinNL.Controls.Add(this.txtMaNL);
            this.pnlThongtinNL.Controls.Add(this.label11);
            this.pnlThongtinNL.Controls.Add(this.label10);
            this.pnlThongtinNL.Controls.Add(this.label9);
            this.pnlThongtinNL.Controls.Add(this.label8);
            this.pnlThongtinNL.Controls.Add(this.label6);
            this.pnlThongtinNL.Controls.Add(this.label5);
            this.pnlThongtinNL.Controls.Add(this.label4);
            this.pnlThongtinNL.Location = new System.Drawing.Point(86, 523);
            this.pnlThongtinNL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlThongtinNL.Name = "pnlThongtinNL";
            this.pnlThongtinNL.Size = new System.Drawing.Size(1198, 240);
            this.pnlThongtinNL.TabIndex = 27;
            // 
            // txtTontoithieu
            // 
            this.txtTontoithieu.Location = new System.Drawing.Point(798, 125);
            this.txtTontoithieu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTontoithieu.Name = "txtTontoithieu";
            this.txtTontoithieu.Size = new System.Drawing.Size(308, 27);
            this.txtTontoithieu.TabIndex = 16;
            // 
            // cboĐVT2
            // 
            this.cboĐVT2.FormattingEnabled = true;
            this.cboĐVT2.Location = new System.Drawing.Point(184, 190);
            this.cboĐVT2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboĐVT2.Name = "cboĐVT2";
            this.cboĐVT2.Size = new System.Drawing.Size(308, 27);
            this.cboĐVT2.TabIndex = 15;
            // 
            // cboTrangthai2
            // 
            this.cboTrangthai2.FormattingEnabled = true;
            this.cboTrangthai2.Location = new System.Drawing.Point(798, 190);
            this.cboTrangthai2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboTrangthai2.Name = "cboTrangthai2";
            this.cboTrangthai2.Size = new System.Drawing.Size(308, 27);
            this.cboTrangthai2.TabIndex = 14;
            // 
            // txtTenNL
            // 
            this.txtTenNL.Location = new System.Drawing.Point(184, 125);
            this.txtTenNL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTenNL.Name = "txtTenNL";
            this.txtTenNL.Size = new System.Drawing.Size(308, 27);
            this.txtTenNL.TabIndex = 12;
            // 
            // txtSoluongton
            // 
            this.txtSoluongton.Location = new System.Drawing.Point(798, 58);
            this.txtSoluongton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSoluongton.Name = "txtSoluongton";
            this.txtSoluongton.ReadOnly = true;
            this.txtSoluongton.Size = new System.Drawing.Size(308, 27);
            this.txtSoluongton.TabIndex = 9;
            // 
            // txtMaNL
            // 
            this.txtMaNL.Location = new System.Drawing.Point(184, 63);
            this.txtMaNL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMaNL.Name = "txtMaNL";
            this.txtMaNL.ReadOnly = true;
            this.txtMaNL.Size = new System.Drawing.Size(308, 27);
            this.txtMaNL.TabIndex = 8;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(36, 133);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(121, 19);
            this.label11.TabIndex = 7;
            this.label11.Text = "Tên nguyên liệu:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(667, 69);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 19);
            this.label10.TabIndex = 6;
            this.label10.Text = "Số lượng tồn:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(40, 71);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(118, 19);
            this.label9.TabIndex = 5;
            this.label9.Text = "Mã nguyên liệu:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(36, 193);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(89, 19);
            this.label8.TabIndex = 4;
            this.label8.Text = "Đơn vị tính:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(666, 193);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(80, 19);
            this.label6.TabIndex = 2;
            this.label6.Text = "Trạng thái:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(666, 133);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 19);
            this.label5.TabIndex = 1;
            this.label5.Text = "Tồn tối thiểu:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(36, 17);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 18);
            this.label4.TabIndex = 0;
            this.label4.Text = "Thông tin nguyên liệu";
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnHuy.Location = new System.Drawing.Point(1336, 656);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(124, 48);
            this.btnHuy.TabIndex = 29;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnXoaNL
            // 
            this.btnXoaNL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnXoaNL.Location = new System.Drawing.Point(659, 202);
            this.btnXoaNL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXoaNL.Name = "btnXoaNL";
            this.btnXoaNL.Size = new System.Drawing.Size(216, 48);
            this.btnXoaNL.TabIndex = 23;
            this.btnXoaNL.Text = "Xóa nguyên liệu";
            this.btnXoaNL.UseVisualStyleBackColor = false;
            this.btnXoaNL.Click += new System.EventHandler(this.btnXoaNL_Click);
            // 
            // btnThongbao
            // 
            this.btnThongbao.Location = new System.Drawing.Point(1009, 38);
            this.btnThongbao.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThongbao.Name = "btnThongbao";
            this.btnThongbao.Size = new System.Drawing.Size(158, 38);
            this.btnThongbao.TabIndex = 4;
            this.btnThongbao.Text = "Xin chào Admin";
            this.btnThongbao.UseVisualStyleBackColor = true;
            // 
            // lblTenNV
            // 
            this.lblTenNV.AutoSize = true;
            this.lblTenNV.Location = new System.Drawing.Point(1397, 46);
            this.lblTenNV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenNV.Name = "lblTenNV";
            this.lblTenNV.Size = new System.Drawing.Size(34, 19);
            this.lblTenNV.TabIndex = 2;
            this.lblTenNV.Text = "Tên";
            // 
            // lblMota
            // 
            this.lblMota.AutoSize = true;
            this.lblMota.ForeColor = System.Drawing.Color.White;
            this.lblMota.Location = new System.Drawing.Point(14, 69);
            this.lblMota.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMota.Name = "lblMota";
            this.lblMota.Size = new System.Drawing.Size(432, 19);
            this.lblMota.TabIndex = 1;
            this.lblMota.Text = "Quản lý danh mục, đơn vị tính và định mức tồn kho nguyên liệu";
            // 
            // lblTieude
            // 
            this.lblTieude.AutoSize = true;
            this.lblTieude.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieude.ForeColor = System.Drawing.Color.White;
            this.lblTieude.Location = new System.Drawing.Point(9, 8);
            this.lblTieude.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieude.Name = "lblTieude";
            this.lblTieude.Size = new System.Drawing.Size(352, 41);
            this.lblTieude.TabIndex = 0;
            this.lblTieude.Text = "QUẢN LÝ NGUYÊN LIỆU";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(118)))), ((int)(((byte)(94)))));
            this.pnlHeader.Controls.Add(this.btnThongbao);
            this.pnlHeader.Controls.Add(this.pctAvatar);
            this.pnlHeader.Controls.Add(this.lblTenNV);
            this.pnlHeader.Controls.Add(this.lblMota);
            this.pnlHeader.Controls.Add(this.lblTieude);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1794, 102);
            this.pnlHeader.TabIndex = 18;
            // 
            // pctAvatar
            // 
            this.pctAvatar.Location = new System.Drawing.Point(1208, 14);
            this.pctAvatar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pctAvatar.Name = "pctAvatar";
            this.pctAvatar.Size = new System.Drawing.Size(122, 78);
            this.pctAvatar.TabIndex = 3;
            this.pctAvatar.TabStop = false;
            // 
            // pnlCongcu
            // 
            this.pnlCongcu.Controls.Add(this.label3);
            this.pnlCongcu.Controls.Add(this.label2);
            this.pnlCongcu.Controls.Add(this.btnLammoi);
            this.pnlCongcu.Controls.Add(this.btnTimkiem);
            this.pnlCongcu.Controls.Add(this.cboTrangthai1);
            this.pnlCongcu.Controls.Add(this.cboĐVT1);
            this.pnlCongcu.Controls.Add(this.txtTimkiem);
            this.pnlCongcu.Controls.Add(this.label1);
            this.pnlCongcu.Location = new System.Drawing.Point(68, 120);
            this.pnlCongcu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlCongcu.Name = "pnlCongcu";
            this.pnlCongcu.Size = new System.Drawing.Size(1494, 60);
            this.pnlCongcu.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(773, 19);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 19);
            this.label3.TabIndex = 7;
            this.label3.Text = "Trạng thái:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(494, 19);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 19);
            this.label2.TabIndex = 6;
            this.label2.Text = "ĐVT:";
            // 
            // btnLammoi
            // 
            this.btnLammoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnLammoi.Location = new System.Drawing.Point(1294, 5);
            this.btnLammoi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLammoi.Name = "btnLammoi";
            this.btnLammoi.Size = new System.Drawing.Size(135, 49);
            this.btnLammoi.TabIndex = 5;
            this.btnLammoi.Text = "Làm mới";
            this.btnLammoi.UseVisualStyleBackColor = false;
            this.btnLammoi.Click += new System.EventHandler(this.btnLammoi_Click);
            // 
            // btnTimkiem
            // 
            this.btnTimkiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnTimkiem.Location = new System.Drawing.Point(1142, 6);
            this.btnTimkiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTimkiem.Name = "btnTimkiem";
            this.btnTimkiem.Size = new System.Drawing.Size(124, 48);
            this.btnTimkiem.TabIndex = 4;
            this.btnTimkiem.Text = "Tìm kiếm";
            this.btnTimkiem.UseVisualStyleBackColor = false;
            this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
            // 
            // cboTrangthai1
            // 
            this.cboTrangthai1.FormattingEnabled = true;
            this.cboTrangthai1.Location = new System.Drawing.Point(892, 15);
            this.cboTrangthai1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboTrangthai1.Name = "cboTrangthai1";
            this.cboTrangthai1.Size = new System.Drawing.Size(180, 27);
            this.cboTrangthai1.TabIndex = 3;
            // 
            // cboĐVT1
            // 
            this.cboĐVT1.FormattingEnabled = true;
            this.cboĐVT1.Location = new System.Drawing.Point(556, 15);
            this.cboĐVT1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboĐVT1.Name = "cboĐVT1";
            this.cboĐVT1.Size = new System.Drawing.Size(180, 27);
            this.cboĐVT1.TabIndex = 2;
            // 
            // txtTimkiem
            // 
            this.txtTimkiem.Location = new System.Drawing.Point(113, 15);
            this.txtTimkiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTimkiem.Name = "txtTimkiem";
            this.txtTimkiem.Size = new System.Drawing.Size(344, 27);
            this.txtTimkiem.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tìm kiếm:";
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(-8, 9);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1503, 82);
            this.panel1.TabIndex = 19;
            // 
            // btnSuaNL
            // 
            this.btnSuaNL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnSuaNL.Location = new System.Drawing.Point(371, 202);
            this.btnSuaNL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSuaNL.Name = "btnSuaNL";
            this.btnSuaNL.Size = new System.Drawing.Size(207, 48);
            this.btnSuaNL.TabIndex = 22;
            this.btnSuaNL.Text = "Sửa nguyên liệu";
            this.btnSuaNL.UseVisualStyleBackColor = false;
            this.btnSuaNL.Click += new System.EventHandler(this.btnSuaNL_Click);
            // 
            // btnThemNL
            // 
            this.btnThemNL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(213)))));
            this.btnThemNL.Location = new System.Drawing.Point(86, 202);
            this.btnThemNL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThemNL.Name = "btnThemNL";
            this.btnThemNL.Size = new System.Drawing.Size(205, 48);
            this.btnThemNL.TabIndex = 21;
            this.btnThemNL.Text = "Thêm nguyên liệu";
            this.btnThemNL.UseVisualStyleBackColor = false;
            this.btnThemNL.Click += new System.EventHandler(this.btnThemNL_Click);
            // 
            // FrmNguyenLieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(234)))));
            this.ClientSize = new System.Drawing.Size(1794, 806);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.dgvNguyenLieu);
            this.Controls.Add(this.pnlThongtinNL);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnXoaNL);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlCongcu);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSuaNL);
            this.Controls.Add(this.btnThemNL);
            this.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximumSize = new System.Drawing.Size(1816, 862);
            this.Name = "FrmNguyenLieu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BYTE - QUẢN LÝ NGUYÊN LIỆU";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmNguyenLieu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguyenLieu)).EndInit();
            this.pnlThongtinNL.ResumeLayout(false);
            this.pnlThongtinNL.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctAvatar)).EndInit();
            this.pnlCongcu.ResumeLayout(false);
            this.pnlCongcu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.DataGridView dgvNguyenLieu;
        private System.Windows.Forms.Panel pnlThongtinNL;
        private System.Windows.Forms.ComboBox cboTrangthai2;
        private System.Windows.Forms.TextBox txtTenNL;
        private System.Windows.Forms.TextBox txtSoluongton;
        private System.Windows.Forms.TextBox txtMaNL;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnXoaNL;
        private System.Windows.Forms.Button btnThongbao;
        private System.Windows.Forms.Label lblTenNV;
        private System.Windows.Forms.Label lblMota;
        private System.Windows.Forms.Label lblTieude;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox pctAvatar;
        private System.Windows.Forms.Panel pnlCongcu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnLammoi;
        private System.Windows.Forms.Button btnTimkiem;
        private System.Windows.Forms.ComboBox cboTrangthai1;
        private System.Windows.Forms.ComboBox cboĐVT1;
        private System.Windows.Forms.TextBox txtTimkiem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSuaNL;
        private System.Windows.Forms.Button btnThemNL;
        private System.Windows.Forms.ComboBox cboĐVT2;
        private System.Windows.Forms.TextBox txtTontoithieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaNL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colĐVT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoluongton;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTontoithieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangthai;
    }
}