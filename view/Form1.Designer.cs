namespace Baibaocao.net
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnExit = new Button();
            btnMenuEmployees = new Button();
            btnMenuReaders = new Button();
            btnMenuBooks = new Button();
            btnMenuDashboard = new Button();
            btnMenuLoans = new Button();
            btnMenuCatalog = new Button();
            btnMenuBookStatus = new Button();
            lblLogo = new Label();
            pnlMain = new Panel();
            pnlContent = new Panel();
            pnlBooks = new Panel();
            dgvBooks = new DataGridView();
            panel3 = new Panel();
            tblBook = new TableLayoutPanel();
            label1 = new Label();
            txtTenSach = new TextBox();
            label2 = new Label();
            txtNamSX = new TextBox();
            label3 = new Label();
            cboNXB = new ComboBox();
            label4 = new Label();
            cboTheLoai = new ComboBox();
            label5 = new Label();
            cboTacGia = new ComboBox();
            label6 = new Label();
            txtGhiChu = new TextBox();
            lblBookForm = new Label();
            panel1 = new Panel();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            panel2 = new Panel();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            readerControl1 = new ReaderControl();
            employeeControl1 = new EmployeeControl();
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            panel3.SuspendLayout();
            tblBook.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(31, 41, 55);
            pnlSidebar.Controls.Add(btnExit);
            pnlSidebar.Controls.Add(btnMenuEmployees);
            pnlSidebar.Controls.Add(btnMenuBookStatus);
            pnlSidebar.Controls.Add(btnMenuCatalog);
            pnlSidebar.Controls.Add(btnMenuLoans);
            pnlSidebar.Controls.Add(btnMenuReaders);
            pnlSidebar.Controls.Add(btnMenuBooks);
            pnlSidebar.Controls.Add(btnMenuDashboard);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(210, 600);
            pnlSidebar.TabIndex = 1;
            // 
            // btnExit
            // 
            btnExit.Dock = DockStyle.Bottom;
            btnExit.ForeColor = SystemColors.ButtonHighlight;
            btnExit.Location = new Point(0, 546);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(210, 54);
            btnExit.TabIndex = 3;
            btnExit.Text = "\u23fb   Thoát";
            btnExit.Click += btnExit_Click;
            // 
            // btnMenuEmployees
            // 
            btnMenuEmployees.Dock = DockStyle.Top;
            btnMenuEmployees.ForeColor = SystemColors.ButtonHighlight;
            btnMenuEmployees.Location = new Point(0, 188);
            btnMenuEmployees.Name = "btnMenuEmployees";
            btnMenuEmployees.Size = new Size(210, 54);
            btnMenuEmployees.TabIndex = 2;
            btnMenuEmployees.Text = "\U0001f9d1‍💼   Quản lý nhân viên";
            btnMenuEmployees.Click += btnMenuEmployees_Click;
            // 
            // btnMenuReaders
            // 
            btnMenuReaders.Dock = DockStyle.Top;
            btnMenuReaders.ForeColor = SystemColors.ButtonHighlight;
            btnMenuReaders.Location = new Point(0, 134);
            btnMenuReaders.Name = "btnMenuReaders";
            btnMenuReaders.Size = new Size(210, 54);
            btnMenuReaders.TabIndex = 1;
            btnMenuReaders.Text = "👥   Quản lý độc giả";
            btnMenuReaders.Click += btnMenuReaders_Click;
            // 
            // btnMenuBooks
            // 
            btnMenuBooks.Dock = DockStyle.Top;
            btnMenuBooks.ForeColor = SystemColors.ButtonHighlight;
            btnMenuBooks.Location = new Point(0, 80);
            btnMenuBooks.Name = "btnMenuBooks";
            btnMenuBooks.Size = new Size(210, 54);
            btnMenuBooks.TabIndex = 0;
            btnMenuBooks.Text = "📖   Quản lý sách";
            btnMenuBooks.Click += btnMenuBooks_Click;
            // 
            // btnMenuDashboard
            // 
            btnMenuDashboard.Dock = DockStyle.Top;
            btnMenuDashboard.ForeColor = SystemColors.ButtonHighlight;
            btnMenuDashboard.Location = new Point(0, 80);
            btnMenuDashboard.Name = "btnMenuDashboard";
            btnMenuDashboard.Size = new Size(210, 54);
            btnMenuDashboard.TabIndex = 5;
            btnMenuDashboard.Text = "🏠   Tổng quan";
            btnMenuDashboard.Click += btnMenuDashboard_Click;
            // 
            // btnMenuLoans
            // 
            btnMenuLoans.Dock = DockStyle.Top;
            btnMenuLoans.ForeColor = SystemColors.ButtonHighlight;
            btnMenuLoans.Name = "btnMenuLoans";
            btnMenuLoans.Size = new Size(210, 54);
            btnMenuLoans.TabIndex = 6;
            btnMenuLoans.Text = "📋   Mượn trả";
            btnMenuLoans.Click += btnMenuLoans_Click;
            // 
            // btnMenuCatalog
            // 
            btnMenuCatalog.Dock = DockStyle.Top;
            btnMenuCatalog.ForeColor = SystemColors.ButtonHighlight;
            btnMenuCatalog.Name = "btnMenuCatalog";
            btnMenuCatalog.Size = new Size(210, 54);
            btnMenuCatalog.TabIndex = 7;
            btnMenuCatalog.Text = "🗂   Danh mục";
            btnMenuCatalog.Click += btnMenuCatalog_Click;
            // 
            // btnMenuBookStatus
            // 
            btnMenuBookStatus.Dock = DockStyle.Top;
            btnMenuBookStatus.ForeColor = SystemColors.ButtonHighlight;
            btnMenuBookStatus.Name = "btnMenuBookStatus";
            btnMenuBookStatus.Size = new Size(210, 54);
            btnMenuBookStatus.TabIndex = 8;
            btnMenuBookStatus.Text = "📊   Tình trạng sách";
            btnMenuBookStatus.Click += btnMenuBookStatus_Click;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(210, 80);
            lblLogo.TabIndex = 4;
            lblLogo.Text = "📚 THƯ VIỆN";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(pnlContent);
            pnlMain.Controls.Add(pnlHeader);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(210, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(790, 600);
            pnlMain.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(243, 244, 246);
            pnlContent.Controls.Add(pnlBooks);
            pnlContent.Controls.Add(employeeControl1);
            pnlContent.Controls.Add(readerControl1);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 60);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(14);
            pnlContent.Size = new Size(790, 540);
            pnlContent.TabIndex = 0;
            // 
            // pnlBooks
            // 
            pnlBooks.Controls.Add(dgvBooks);
            pnlBooks.Controls.Add(panel3);
            pnlBooks.Controls.Add(panel1);
            pnlBooks.Dock = DockStyle.Fill;
            pnlBooks.Location = new Point(14, 14);
            pnlBooks.Name = "pnlBooks";
            pnlBooks.Size = new Size(762, 512);
            pnlBooks.TabIndex = 0;
            // 
            // dgvBooks
            // 
            dgvBooks.Dock = DockStyle.Fill;
            dgvBooks.Location = new Point(0, 64);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.Size = new Size(462, 448);
            dgvBooks.TabIndex = 4;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(tblBook);
            panel3.Controls.Add(lblBookForm);
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(462, 64);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(12);
            panel3.Size = new Size(300, 448);
            panel3.TabIndex = 5;
            // 
            // tblBook
            // 
            tblBook.ColumnCount = 2;
            tblBook.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
            tblBook.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblBook.Controls.Add(label1, 0, 0);
            tblBook.Controls.Add(txtTenSach, 1, 0);
            tblBook.Controls.Add(label2, 0, 1);
            tblBook.Controls.Add(txtNamSX, 1, 1);
            tblBook.Controls.Add(label3, 0, 2);
            tblBook.Controls.Add(cboNXB, 1, 2);
            tblBook.Controls.Add(label4, 0, 3);
            tblBook.Controls.Add(cboTheLoai, 1, 3);
            tblBook.Controls.Add(label5, 0, 4);
            tblBook.Controls.Add(cboTacGia, 1, 4);
            tblBook.Controls.Add(label6, 0, 5);
            tblBook.Controls.Add(txtGhiChu, 1, 5);
            tblBook.Dock = DockStyle.Fill;
            tblBook.Location = new Point(12, 48);
            tblBook.Name = "tblBook";
            tblBook.RowCount = 7;
            tblBook.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tblBook.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tblBook.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tblBook.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tblBook.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tblBook.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tblBook.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBook.Size = new Size(276, 388);
            tblBook.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(107, 114, 128);
            label1.Location = new Point(3, 11);
            label1.Name = "label1";
            label1.Size = new Size(61, 19);
            label1.TabIndex = 0;
            label1.Text = "Tên sách";
            // 
            // readerControl1
            // 
            readerControl1.Dock = DockStyle.Fill;
            readerControl1.Name = "readerControl1";
            readerControl1.TabIndex = 0;
            readerControl1.Visible = false;
            readerControl1.Load += readerControl1_Load;
            // 
            // employeeControl1
            // 
            employeeControl1.Dock = DockStyle.Fill;
            employeeControl1.Name = "employeeControl1";
            employeeControl1.TabIndex = 1;
            employeeControl1.Visible = false;
            // 
            // txtTenSach
            // 
            txtTenSach.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTenSach.Location = new Point(108, 8);
            txtTenSach.Name = "txtTenSach";
            txtTenSach.Size = new Size(165, 25);
            txtTenSach.TabIndex = 0;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(107, 114, 128);
            label2.Location = new Point(3, 53);
            label2.Name = "label2";
            label2.Size = new Size(93, 19);
            label2.TabIndex = 1;
            label2.Text = "Năm sản xuất";
            // 
            // txtNamSX
            // 
            txtNamSX.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNamSX.Location = new Point(108, 50);
            txtNamSX.Name = "txtNamSX";
            txtNamSX.Size = new Size(165, 25);
            txtNamSX.TabIndex = 1;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(107, 114, 128);
            label3.Location = new Point(3, 95);
            label3.Name = "label3";
            label3.Size = new Size(91, 19);
            label3.TabIndex = 2;
            label3.Text = "Nhà xuất bản";
            // 
            // cboNXB
            // 
            cboNXB.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboNXB.FormattingEnabled = true;
            cboNXB.Location = new Point(108, 93);
            cboNXB.Name = "cboNXB";
            cboNXB.Size = new Size(165, 25);
            cboNXB.TabIndex = 2;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(107, 114, 128);
            label4.Location = new Point(3, 137);
            label4.Name = "label4";
            label4.Size = new Size(56, 19);
            label4.TabIndex = 3;
            label4.Text = "Thể loại";
            // 
            // cboTheLoai
            // 
            cboTheLoai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboTheLoai.FormattingEnabled = true;
            cboTheLoai.Location = new Point(108, 135);
            cboTheLoai.Name = "cboTheLoai";
            cboTheLoai.Size = new Size(165, 25);
            cboTheLoai.TabIndex = 3;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left;
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(107, 114, 128);
            label5.Location = new Point(3, 179);
            label5.Name = "label5";
            label5.Size = new Size(49, 19);
            label5.TabIndex = 4;
            label5.Text = "Tác giả";
            // 
            // cboTacGia
            // 
            cboTacGia.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboTacGia.FormattingEnabled = true;
            cboTacGia.Location = new Point(108, 177);
            cboTacGia.Name = "cboTacGia";
            cboTacGia.Size = new Size(165, 25);
            cboTacGia.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(107, 114, 128);
            label6.Location = new Point(3, 221);
            label6.Margin = new Padding(3, 11, 3, 0);
            label6.Name = "label6";
            label6.Size = new Size(56, 19);
            label6.TabIndex = 5;
            label6.Text = "Ghi chú";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Dock = DockStyle.Fill;
            txtGhiChu.Location = new Point(108, 213);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(165, 84);
            txtGhiChu.TabIndex = 5;
            // 
            // lblBookForm
            // 
            lblBookForm.Dock = DockStyle.Top;
            lblBookForm.Font = new Font("Segoe UI Semibold", 12F);
            lblBookForm.ForeColor = Color.FromArgb(31, 41, 55);
            lblBookForm.Location = new Point(12, 12);
            lblBookForm.Name = "lblBookForm";
            lblBookForm.Size = new Size(276, 36);
            lblBookForm.TabIndex = 1;
            lblBookForm.Text = "Thông tin sách";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(762, 64);
            panel1.TabIndex = 7;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(10, 13);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(100, 38);
            btnThem.TabIndex = 2;
            btnThem.Text = "＋ Thêm";
            // 
            // btnSua
            // 
            btnSua.Location = new Point(120, 13);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(100, 38);
            btnSua.TabIndex = 1;
            btnSua.Text = "✎ Sửa";
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(230, 13);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 38);
            btnXoa.TabIndex = 0;
            btnXoa.Text = "✖ Xóa";
            // 
            // panel2
            // 
            panel2.Controls.Add(txtTimKiem);
            panel2.Controls.Add(btnTimKiem);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(462, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(300, 64);
            panel2.TabIndex = 6;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(10, 19);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tìm theo tên sách...";
            txtTimKiem.Size = new Size(170, 25);
            txtTimKiem.TabIndex = 0;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(190, 13);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(95, 38);
            btnTimKiem.TabIndex = 1;
            btnTimKiem.Text = "🔍 Tìm";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(790, 60);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI Semibold", 15F);
            lblTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(20, 0, 0, 0);
            lblTitle.Size = new Size(790, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Quản lý sách";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 600);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1016, 639);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thư viện";
            Load += Form1_StyleLoad;
            pnlSidebar.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlBooks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            panel3.ResumeLayout(false);
            tblBook.ResumeLayout(false);
            tblBook.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }
        private Button btnMenuDashboard;
        private Panel pnlSidebar;
        private Label lblLogo;
        private Button btnMenuBooks;
        private Button btnMenuReaders;
        private Button btnMenuEmployees;
        private Button btnExit;
        private Panel pnlMain;
        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlContent;
        private Panel pnlBooks;
        private DataGridView dgvBooks;
        private Panel panel3;
        private TableLayoutPanel tblBook;
        private Label lblBookForm;
        private Label label1, label2, label3, label4, label5, label6;
        private TextBox txtTenSach;
        private TextBox txtNamSX;
        private ComboBox cboNXB;
        private ComboBox cboTheLoai;
        private ComboBox cboTacGia;
        private TextBox txtGhiChu;
        private Panel panel1;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Panel panel2;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private ReaderControl readerControl1;
        private EmployeeControl employeeControl1;
        private Button btnMenuLoans;
        private Button btnMenuCatalog;
        private Button btnMenuBookStatus;
    }
}
