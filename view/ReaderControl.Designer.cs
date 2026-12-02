namespace Baibaocao.net
{
    partial class ReaderControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSpacerRight = new Panel();
            pnlSpacerTop = new Panel();
            panel1 = new Panel();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            panel2 = new Panel();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            panel3 = new Panel();
            lblFormTitle = new Label();
            tblForm = new TableLayoutPanel();
            label1 = new Label();
            txtHoTen = new TextBox();
            label2 = new Label();
            dtpNgaySinh = new DateTimePicker();
            label3 = new Label();
            cboGioiTinh = new ComboBox();
            label4 = new Label();
            txtDiaChi = new TextBox();
            label5 = new Label();
            txtSDT = new TextBox();
            label6 = new Label();
            dtpNgayDangKy = new DateTimePicker();
            label7 = new Label();
            dtpNgayHetHan = new DateTimePicker();
            label8 = new Label();
            cboTrangThai = new ComboBox();
            dgvReaders = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            tblForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReaders).BeginInit();
            SuspendLayout();
            // 
            // pnlSpacerRight (khe hở giữa bảng và form)
            // 
            pnlSpacerRight.Dock = DockStyle.Right;
            pnlSpacerRight.Name = "pnlSpacerRight";
            pnlSpacerRight.Size = new Size(10, 100);
            // 
            // pnlSpacerTop (khe hở giữa thanh nút và nội dung)
            // 
            pnlSpacerTop.Dock = DockStyle.Top;
            pnlSpacerTop.Name = "pnlSpacerTop";
            pnlSpacerTop.Size = new Size(100, 10);
            // 
            // panel1 (thanh nút Thêm / Sửa / Xóa)
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Top;
            panel1.Name = "panel1";
            panel1.Size = new Size(789, 64);
            panel1.TabIndex = 3;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(37, 99, 235);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI Semibold", 10F);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(10, 13);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(100, 38);
            btnThem.TabIndex = 2;
            btnThem.Text = "＋ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(14, 165, 233);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI Semibold", 10F);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(120, 13);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(100, 38);
            btnSua.TabIndex = 1;
            btnSua.Text = "✎ Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(239, 68, 68);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI Semibold", 10F);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(230, 13);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 38);
            btnXoa.TabIndex = 0;
            btnXoa.Text = "✖ Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // panel2 (ô tìm kiếm)
            // 
            panel2.Controls.Add(txtTimKiem);
            panel2.Controls.Add(btnTimKiem);
            panel2.Dock = DockStyle.Right;
            panel2.Name = "panel2";
            panel2.Size = new Size(340, 64);
            panel2.TabIndex = 2;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(10, 19);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tên hoặc SĐT...";
            txtTimKiem.Size = new Size(215, 25);
            txtTimKiem.TabIndex = 0;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(59, 130, 246);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI Semibold", 10F);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(235, 14);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(95, 38);
            btnTimKiem.TabIndex = 1;
            btnTimKiem.Text = "🔍 Tìm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // panel3 (form nhập độc giả bên phải)
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(tblForm);
            panel3.Controls.Add(lblFormTitle);
            panel3.Dock = DockStyle.Right;
            panel3.Name = "panel3";
            panel3.Padding = new Padding(14);
            panel3.Size = new Size(340, 400);
            panel3.TabIndex = 1;
            // 
            // lblFormTitle
            // 
            lblFormTitle.Dock = DockStyle.Top;
            lblFormTitle.Font = new Font("Segoe UI Semibold", 12F);
            lblFormTitle.ForeColor = Color.FromArgb(30, 58, 138);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(312, 36);
            lblFormTitle.Text = "Thông tin độc giả";
            // 
            // tblForm
            // 
            tblForm.ColumnCount = 2;
            tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
            tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblForm.Controls.Add(label1, 0, 0);
            tblForm.Controls.Add(txtHoTen, 1, 0);
            tblForm.Controls.Add(label2, 0, 1);
            tblForm.Controls.Add(dtpNgaySinh, 1, 1);
            tblForm.Controls.Add(label3, 0, 2);
            tblForm.Controls.Add(cboGioiTinh, 1, 2);
            tblForm.Controls.Add(label4, 0, 3);
            tblForm.Controls.Add(txtDiaChi, 1, 3);
            tblForm.Controls.Add(label5, 0, 4);
            tblForm.Controls.Add(txtSDT, 1, 4);
            tblForm.Controls.Add(label6, 0, 5);
            tblForm.Controls.Add(dtpNgayDangKy, 1, 5);
            tblForm.Controls.Add(label7, 0, 6);
            tblForm.Controls.Add(dtpNgayHetHan, 1, 6);
            tblForm.Controls.Add(label8, 0, 7);
            tblForm.Controls.Add(cboTrangThai, 1, 7);
            tblForm.Dock = DockStyle.Fill;
            tblForm.Name = "tblForm";
            tblForm.RowCount = 9;
            for (int i = 0; i < 8; i++)
                tblForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tblForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // 
            // labels
            // 
            label1.Anchor = AnchorStyles.Left; label1.AutoSize = true; label1.ForeColor = Color.FromArgb(100, 116, 139); label1.Name = "label1"; label1.Text = "Họ tên";
            label2.Anchor = AnchorStyles.Left; label2.AutoSize = true; label2.ForeColor = Color.FromArgb(100, 116, 139); label2.Name = "label2"; label2.Text = "Ngày sinh";
            label3.Anchor = AnchorStyles.Left; label3.AutoSize = true; label3.ForeColor = Color.FromArgb(100, 116, 139); label3.Name = "label3"; label3.Text = "Giới tính";
            label4.Anchor = AnchorStyles.Left; label4.AutoSize = true; label4.ForeColor = Color.FromArgb(100, 116, 139); label4.Name = "label4"; label4.Text = "Địa chỉ";
            label5.Anchor = AnchorStyles.Left; label5.AutoSize = true; label5.ForeColor = Color.FromArgb(100, 116, 139); label5.Name = "label5"; label5.Text = "Số điện thoại";
            label6.Anchor = AnchorStyles.Left; label6.AutoSize = true; label6.ForeColor = Color.FromArgb(100, 116, 139); label6.Name = "label6"; label6.Text = "Ngày đăng ký";
            label7.Anchor = AnchorStyles.Left; label7.AutoSize = true; label7.ForeColor = Color.FromArgb(100, 116, 139); label7.Name = "label7"; label7.Text = "Ngày hết hạn";
            label8.Anchor = AnchorStyles.Left; label8.AutoSize = true; label8.ForeColor = Color.FromArgb(100, 116, 139); label8.Name = "label8"; label8.Text = "Trạng thái";
            // 
            // inputs
            // 
            txtHoTen.Anchor = AnchorStyles.Left | AnchorStyles.Right; txtHoTen.Margin = new Padding(3, 8, 3, 3); txtHoTen.Name = "txtHoTen"; txtHoTen.TabIndex = 0;
            dtpNgaySinh.Anchor = AnchorStyles.Left | AnchorStyles.Right; dtpNgaySinh.CustomFormat = "dd/MM/yyyy"; dtpNgaySinh.Format = DateTimePickerFormat.Custom; dtpNgaySinh.Margin = new Padding(3, 8, 3, 3); dtpNgaySinh.Name = "dtpNgaySinh"; dtpNgaySinh.TabIndex = 1;
            cboGioiTinh.Anchor = AnchorStyles.Left | AnchorStyles.Right; cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList; cboGioiTinh.FormattingEnabled = true; cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" }); cboGioiTinh.Margin = new Padding(3, 8, 3, 3); cboGioiTinh.Name = "cboGioiTinh"; cboGioiTinh.TabIndex = 2;
            txtDiaChi.Anchor = AnchorStyles.Left | AnchorStyles.Right; txtDiaChi.Margin = new Padding(3, 8, 3, 3); txtDiaChi.Name = "txtDiaChi"; txtDiaChi.TabIndex = 3;
            txtSDT.Anchor = AnchorStyles.Left | AnchorStyles.Right; txtSDT.Margin = new Padding(3, 8, 3, 3); txtSDT.Name = "txtSDT"; txtSDT.TabIndex = 4;
            dtpNgayDangKy.Anchor = AnchorStyles.Left | AnchorStyles.Right; dtpNgayDangKy.CustomFormat = "dd/MM/yyyy"; dtpNgayDangKy.Format = DateTimePickerFormat.Custom; dtpNgayDangKy.Margin = new Padding(3, 8, 3, 3); dtpNgayDangKy.Name = "dtpNgayDangKy"; dtpNgayDangKy.TabIndex = 5;
            dtpNgayHetHan.Anchor = AnchorStyles.Left | AnchorStyles.Right; dtpNgayHetHan.CustomFormat = "dd/MM/yyyy"; dtpNgayHetHan.Format = DateTimePickerFormat.Custom; dtpNgayHetHan.Margin = new Padding(3, 8, 3, 3); dtpNgayHetHan.Name = "dtpNgayHetHan"; dtpNgayHetHan.TabIndex = 6;
            cboTrangThai.Anchor = AnchorStyles.Left | AnchorStyles.Right; cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList; cboTrangThai.FormattingEnabled = true; cboTrangThai.Items.AddRange(new object[] { "Hoạt động", "Bị khóa" }); cboTrangThai.Margin = new Padding(3, 8, 3, 3); cboTrangThai.Name = "cboTrangThai"; cboTrangThai.TabIndex = 7;
            // 
            // dgvReaders
            // 
            dgvReaders.Dock = DockStyle.Fill;
            dgvReaders.Name = "dgvReaders";
            dgvReaders.TabIndex = 0;
            // 
            // ReaderControl  (thứ tự Add: Fill trước, các cạnh sau)
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(239, 246, 255);
            Controls.Add(dgvReaders);
            Controls.Add(pnlSpacerRight);
            Controls.Add(panel3);
            Controls.Add(pnlSpacerTop);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F);
            Name = "ReaderControl";
            Size = new Size(789, 418);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            tblForm.ResumeLayout(false);
            tblForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReaders).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlSpacerRight, pnlSpacerTop;
        private Panel panel1, panel2, panel3;
        private Label lblFormTitle;
        private TableLayoutPanel tblForm;
        private Button btnThem, btnSua, btnXoa, btnTimKiem;
        private TextBox txtTimKiem, txtHoTen, txtDiaChi, txtSDT;
        private DateTimePicker dtpNgaySinh, dtpNgayDangKy, dtpNgayHetHan;
        private ComboBox cboGioiTinh, cboTrangThai;
        private Label label1, label2, label3, label4, label5, label6, label7, label8;
        private DataGridView dgvReaders;
    }
}
