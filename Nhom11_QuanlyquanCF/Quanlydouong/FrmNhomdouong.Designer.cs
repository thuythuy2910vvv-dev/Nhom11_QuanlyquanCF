namespace Nhom11_QuanlyquanCF.Quanlydouong
{
    partial class FrmNhomdouong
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnThanhtoan = new System.Windows.Forms.Button();
            this.btnNguyenlieun7 = new System.Windows.Forms.Button();
            this.btnPhache = new System.Windows.Forms.Button();
            this.btnGoimon = new System.Windows.Forms.Button();
            this.btnCongthuc = new System.Windows.Forms.Button();
            this.btnNhomsdouong = new System.Windows.Forms.Button();
            this.btnDanhmucdouong = new System.Windows.Forms.Button();
            this.btnTrangchu = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlThongTin = new System.Windows.Forms.Panel();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.txtMt = new System.Windows.Forms.TextBox();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTenNhom = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMaNhom = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.dgridNhomDoUong = new System.Windows.Forms.DataGridView();
            this.colMaNhom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenNhom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoDoUong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnThemMoi = new System.Windows.Forms.Button();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgridNhomDoUong)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(111)))), ((int)(((byte)(86)))));
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1296, 105);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.White;
            this.lblSubtitle.Location = new System.Drawing.Point(248, 62);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(378, 23);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Phân loại đồ uống, thêm mới và cập nhật nhóm";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(245, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(459, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ NHÓM ĐỒ UỐNG";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(111)))), ((int)(((byte)(86)))));
            this.pnlSidebar.Controls.Add(this.btnThanhtoan);
            this.pnlSidebar.Controls.Add(this.btnNguyenlieun7);
            this.pnlSidebar.Controls.Add(this.btnPhache);
            this.pnlSidebar.Controls.Add(this.btnGoimon);
            this.pnlSidebar.Controls.Add(this.btnCongthuc);
            this.pnlSidebar.Controls.Add(this.btnNhomsdouong);
            this.pnlSidebar.Controls.Add(this.btnDanhmucdouong);
            this.pnlSidebar.Controls.Add(this.btnTrangchu);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 105);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 566);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnThanhtoan
            // 
            this.btnThanhtoan.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnThanhtoan.FlatAppearance.BorderSize = 0;
            this.btnThanhtoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhtoan.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.btnThanhtoan.ForeColor = System.Drawing.Color.White;
            this.btnThanhtoan.Location = new System.Drawing.Point(0, 322);
            this.btnThanhtoan.Name = "btnThanhtoan";
            this.btnThanhtoan.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnThanhtoan.Size = new System.Drawing.Size(220, 46);
            this.btnThanhtoan.TabIndex = 7;
            this.btnThanhtoan.Text = "Thanh toán ";
            this.btnThanhtoan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThanhtoan.UseVisualStyleBackColor = true;
            // 
            // btnNguyenlieun7
            // 
            this.btnNguyenlieun7.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNguyenlieun7.FlatAppearance.BorderSize = 0;
            this.btnNguyenlieun7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNguyenlieun7.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.btnNguyenlieun7.ForeColor = System.Drawing.Color.White;
            this.btnNguyenlieun7.Location = new System.Drawing.Point(0, 276);
            this.btnNguyenlieun7.Name = "btnNguyenlieun7";
            this.btnNguyenlieun7.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnNguyenlieun7.Size = new System.Drawing.Size(220, 46);
            this.btnNguyenlieun7.TabIndex = 6;
            this.btnNguyenlieun7.Text = "Nguyên liệu ";
            this.btnNguyenlieun7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNguyenlieun7.UseVisualStyleBackColor = true;
            // 
            // btnPhache
            // 
            this.btnPhache.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPhache.FlatAppearance.BorderSize = 0;
            this.btnPhache.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhache.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.btnPhache.ForeColor = System.Drawing.Color.White;
            this.btnPhache.Location = new System.Drawing.Point(0, 230);
            this.btnPhache.Name = "btnPhache";
            this.btnPhache.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnPhache.Size = new System.Drawing.Size(220, 46);
            this.btnPhache.TabIndex = 5;
            this.btnPhache.Text = "Pha chế ";
            this.btnPhache.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPhache.UseVisualStyleBackColor = true;
            // 
            // btnGoimon
            // 
            this.btnGoimon.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnGoimon.FlatAppearance.BorderSize = 0;
            this.btnGoimon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoimon.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.btnGoimon.ForeColor = System.Drawing.Color.White;
            this.btnGoimon.Location = new System.Drawing.Point(0, 184);
            this.btnGoimon.Name = "btnGoimon";
            this.btnGoimon.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnGoimon.Size = new System.Drawing.Size(220, 46);
            this.btnGoimon.TabIndex = 4;
            this.btnGoimon.Text = "Gọi món ";
            this.btnGoimon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGoimon.UseVisualStyleBackColor = true;
            // 
            // btnCongthuc
            // 
            this.btnCongthuc.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCongthuc.FlatAppearance.BorderSize = 0;
            this.btnCongthuc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCongthuc.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.btnCongthuc.ForeColor = System.Drawing.Color.White;
            this.btnCongthuc.Location = new System.Drawing.Point(0, 138);
            this.btnCongthuc.Name = "btnCongthuc";
            this.btnCongthuc.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnCongthuc.Size = new System.Drawing.Size(220, 46);
            this.btnCongthuc.TabIndex = 3;
            this.btnCongthuc.Text = "Công thức pha chế";
            this.btnCongthuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCongthuc.UseVisualStyleBackColor = true;
            // 
            // btnNhomsdouong
            // 
            this.btnNhomsdouong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(243)))), ((int)(((byte)(235)))));
            this.btnNhomsdouong.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNhomsdouong.FlatAppearance.BorderSize = 0;
            this.btnNhomsdouong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhomsdouong.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNhomsdouong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(45)))), ((int)(((byte)(32)))));
            this.btnNhomsdouong.Location = new System.Drawing.Point(0, 92);
            this.btnNhomsdouong.Name = "btnNhomsdouong";
            this.btnNhomsdouong.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnNhomsdouong.Size = new System.Drawing.Size(220, 46);
            this.btnNhomsdouong.TabIndex = 2;
            this.btnNhomsdouong.Text = "Nhóm đồ uống\r\n";
            this.btnNhomsdouong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNhomsdouong.UseVisualStyleBackColor = false;
            // 
            // btnDanhmucdouong
            // 
            this.btnDanhmucdouong.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDanhmucdouong.FlatAppearance.BorderSize = 0;
            this.btnDanhmucdouong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDanhmucdouong.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.btnDanhmucdouong.ForeColor = System.Drawing.Color.White;
            this.btnDanhmucdouong.Location = new System.Drawing.Point(0, 46);
            this.btnDanhmucdouong.Name = "btnDanhmucdouong";
            this.btnDanhmucdouong.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnDanhmucdouong.Size = new System.Drawing.Size(220, 46);
            this.btnDanhmucdouong.TabIndex = 1;
            this.btnDanhmucdouong.Text = "Danh mục đồ uống ";
            this.btnDanhmucdouong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDanhmucdouong.UseVisualStyleBackColor = true;
            // 
            // btnTrangchu
            // 
            this.btnTrangchu.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTrangchu.FlatAppearance.BorderSize = 0;
            this.btnTrangchu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrangchu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrangchu.ForeColor = System.Drawing.Color.White;
            this.btnTrangchu.Location = new System.Drawing.Point(0, 0);
            this.btnTrangchu.Name = "btnTrangchu";
            this.btnTrangchu.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.btnTrangchu.Size = new System.Drawing.Size(220, 46);
            this.btnTrangchu.TabIndex = 0;
            this.btnTrangchu.Text = "Trang chủ ";
            this.btnTrangchu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTrangchu.UseVisualStyleBackColor = true;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(243)))), ((int)(((byte)(235)))));
            this.pnlMain.Controls.Add(this.pnlThongTin);
            this.pnlMain.Controls.Add(this.dgridNhomDoUong);
            this.pnlMain.Controls.Add(this.btnLamMoi);
            this.pnlMain.Controls.Add(this.btnXoa);
            this.pnlMain.Controls.Add(this.btnCapNhat);
            this.pnlMain.Controls.Add(this.btnThemMoi);
            this.pnlMain.Controls.Add(this.cboTrangThai);
            this.pnlMain.Controls.Add(this.txtTimKiem);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(220, 105);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnlMain.Size = new System.Drawing.Size(1076, 566);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlThongTin
            // 
            this.pnlThongTin.BackColor = System.Drawing.Color.White;
            this.pnlThongTin.Controls.Add(this.btnHuy);
            this.pnlThongTin.Controls.Add(this.btnLuu);
            this.pnlThongTin.Controls.Add(this.txtMt);
            this.pnlThongTin.Controls.Add(this.txtMoTa);
            this.pnlThongTin.Controls.Add(this.label3);
            this.pnlThongTin.Controls.Add(this.txtTenNhom);
            this.pnlThongTin.Controls.Add(this.label2);
            this.pnlThongTin.Controls.Add(this.txtMaNhom);
            this.pnlThongTin.Controls.Add(this.label1);
            this.pnlThongTin.Controls.Add(this.lblFormTitle);
            this.pnlThongTin.Location = new System.Drawing.Point(755, 123);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.pnlThongTin.Size = new System.Drawing.Size(270, 400);
            this.pnlThongTin.TabIndex = 7;
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(215)))), ((int)(((byte)(204)))));
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(45)))), ((int)(((byte)(32)))));
            this.btnHuy.Location = new System.Drawing.Point(148, 318);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 32);
            this.btnHuy.TabIndex = 9;
            this.btnHuy.Text = "Hủy ";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(90)))), ((int)(((byte)(66)))));
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(31, 318);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(96, 32);
            this.btnLuu.TabIndex = 8;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            // 
            // txtMt
            // 
            this.txtMt.BackColor = System.Drawing.Color.White;
            this.txtMt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMt.Location = new System.Drawing.Point(32, 235);
            this.txtMt.Multiline = true;
            this.txtMt.Name = "txtMt";
            this.txtMt.ReadOnly = true;
            this.txtMt.Size = new System.Drawing.Size(212, 55);
            this.txtMt.TabIndex = 7;
            // 
            // txtMoTa
            // 
            this.txtMoTa.BackColor = System.Drawing.Color.White;
            this.txtMoTa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMoTa.Location = new System.Drawing.Point(30, 251);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.ReadOnly = true;
            this.txtMoTa.Size = new System.Drawing.Size(0, 0);
            this.txtMoTa.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(29, 216);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Mô tả";
            // 
            // txtTenNhom
            // 
            this.txtTenNhom.BackColor = System.Drawing.Color.White;
            this.txtTenNhom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenNhom.Location = new System.Drawing.Point(31, 156);
            this.txtTenNhom.Multiline = true;
            this.txtTenNhom.Name = "txtTenNhom";
            this.txtTenNhom.ReadOnly = true;
            this.txtTenNhom.Size = new System.Drawing.Size(212, 40);
            this.txtTenNhom.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 137);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tên nhóm";
            // 
            // txtMaNhom
            // 
            this.txtMaNhom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(229)))), ((int)(((byte)(224)))));
            this.txtMaNhom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaNhom.Location = new System.Drawing.Point(32, 80);
            this.txtMaNhom.Multiline = true;
            this.txtMaNhom.Name = "txtMaNhom";
            this.txtMaNhom.ReadOnly = true;
            this.txtMaNhom.Size = new System.Drawing.Size(212, 41);
            this.txtMaNhom.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Mã nhóm";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(45)))), ((int)(((byte)(32)))));
            this.lblFormTitle.Location = new System.Drawing.Point(26, 15);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(164, 28);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Thông tin nhóm";
            // 
            // dgridNhomDoUong
            // 
            this.dgridNhomDoUong.AllowUserToAddRows = false;
            this.dgridNhomDoUong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgridNhomDoUong.BackgroundColor = System.Drawing.Color.White;
            this.dgridNhomDoUong.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgridNhomDoUong.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(111)))), ((int)(((byte)(86)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgridNhomDoUong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgridNhomDoUong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgridNhomDoUong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaNhom,
            this.colTenNhom,
            this.colMoTa,
            this.colSoDoUong,
            this.colTrangThai});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(45)))), ((int)(((byte)(32)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(221)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(45)))), ((int)(((byte)(32)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgridNhomDoUong.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgridNhomDoUong.EnableHeadersVisualStyles = false;
            this.dgridNhomDoUong.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(228)))), ((int)(((byte)(218)))));
            this.dgridNhomDoUong.Location = new System.Drawing.Point(48, 123);
            this.dgridNhomDoUong.Name = "dgridNhomDoUong";
            this.dgridNhomDoUong.RowHeadersVisible = false;
            this.dgridNhomDoUong.RowHeadersWidth = 51;
            this.dgridNhomDoUong.RowTemplate.Height = 46;
            this.dgridNhomDoUong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgridNhomDoUong.Size = new System.Drawing.Size(665, 400);
            this.dgridNhomDoUong.TabIndex = 6;
            // 
            // colMaNhom
            // 
            this.colMaNhom.HeaderText = "Mã nhóm";
            this.colMaNhom.MinimumWidth = 6;
            this.colMaNhom.Name = "colMaNhom";
            // 
            // colTenNhom
            // 
            this.colTenNhom.HeaderText = "Tên nhóm";
            this.colTenNhom.MinimumWidth = 6;
            this.colTenNhom.Name = "colTenNhom";
            // 
            // colMoTa
            // 
            this.colMoTa.HeaderText = "Mô tả";
            this.colMoTa.MinimumWidth = 6;
            this.colMoTa.Name = "colMoTa";
            // 
            // colSoDoUong
            // 
            this.colSoDoUong.HeaderText = "Số đồ uống";
            this.colSoDoUong.MinimumWidth = 6;
            this.colSoDoUong.Name = "colSoDoUong";
            // 
            // colTrangThai
            // 
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 6;
            this.colTrangThai.Name = "colTrangThai";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(215)))), ((int)(((byte)(204)))));
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(45)))), ((int)(((byte)(32)))));
            this.btnLamMoi.Location = new System.Drawing.Point(560, 70);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(138, 36);
            this.btnLamMoi.TabIndex = 5;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(176)))), ((int)(((byte)(170)))));
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnXoa.Location = new System.Drawing.Point(389, 70);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(138, 36);
            this.btnXoa.TabIndex = 4;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.BackColor = System.Drawing.Color.White;
            this.btnCapNhat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(215)))), ((int)(((byte)(204)))));
            this.btnCapNhat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(45)))), ((int)(((byte)(32)))));
            this.btnCapNhat.Location = new System.Drawing.Point(219, 70);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(138, 36);
            this.btnCapNhat.TabIndex = 3;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = false;
            // 
            // btnThemMoi
            // 
            this.btnThemMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(90)))), ((int)(((byte)(66)))));
            this.btnThemMoi.FlatAppearance.BorderSize = 0;
            this.btnThemMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemMoi.ForeColor = System.Drawing.Color.White;
            this.btnThemMoi.Location = new System.Drawing.Point(48, 70);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Size = new System.Drawing.Size(138, 36);
            this.btnThemMoi.TabIndex = 2;
            this.btnThemMoi.Text = "Thêm mới ";
            this.btnThemMoi.UseVisualStyleBackColor = false;
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.BackColor = System.Drawing.Color.White;
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] {
            "Tất cả trạng thái ",
            "Đang kinh doanh",
            "Ngừng kinhg doanh "});
            this.cboTrangThai.Location = new System.Drawing.Point(755, 17);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(190, 24);
            this.cboTrangThai.TabIndex = 1;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BackColor = System.Drawing.Color.White;
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Location = new System.Drawing.Point(48, 19);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(650, 22);
            this.txtTimKiem.TabIndex = 0;
            // 
            // FrmNhomdouong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1296, 671);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FrmNhomdouong";
            this.Text = "FrmNhomdouong";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlThongTin.ResumeLayout(false);
            this.pnlThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgridNhomDoUong)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnTrangchu;
        private System.Windows.Forms.Button btnThanhtoan;
        private System.Windows.Forms.Button btnNguyenlieun7;
        private System.Windows.Forms.Button btnPhache;
        private System.Windows.Forms.Button btnGoimon;
        private System.Windows.Forms.Button btnCongthuc;
        private System.Windows.Forms.Button btnNhomsdouong;
        private System.Windows.Forms.Button btnDanhmucdouong;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Button btnThemMoi;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.DataGridView dgridNhomDoUong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaNhom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNhom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMoTa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoDoUong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.Panel pnlThongTin;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTenNhom;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMaNhom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.TextBox txtMt;
        private System.Windows.Forms.Button btnHuy;
    }
}