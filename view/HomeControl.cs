using Baibaocao.net.Controller;
using System.ComponentModel;
using System.Data;

namespace Baibaocao.net
{
    public class DashboardControl : UserControl
    {
        private Label lblBooks = null!, lblReaders = null!, lblBorrowing = null!,
                      lblOverdue = null!, lblFine = null!;
        private DataGridView dgv = null!;
        private Button btnMore = null!;
        public event EventHandler? ViewMoreClicked;

        private readonly BookController bookController = new BookController();
        private readonly ReaderController readerController = new ReaderController();
        private readonly LoanController loanController = new LoanController();

        public DashboardControl()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.Background;
            Font = new Font("Segoe UI", 10F);

            BuildUi();

            Load += (s, e) =>
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
                RefreshData();
            };
        }
        public void RefreshData()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            LoadStats();
            LoadRecentLoans();
        }

        private void LoadStats()
        {
            try
            {
                lblBooks.Text = bookController.Count().ToString();
                lblReaders.Text = readerController.Count().ToString();
                lblBorrowing.Text = loanController.CountBorrowing().ToString();
                lblOverdue.Text = loanController.CountOverdue().ToString();
                lblFine.Text = loanController.SumFine().ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecentLoans()
        {
            try
            {
                var list = loanController.GetRecent(5);

                var dt = new DataTable();
                dt.Columns.Add("MaPhieu", typeof(int));
                dt.Columns.Add("DocGia", typeof(string));
                dt.Columns.Add("NgayMuon", typeof(string));
                dt.Columns.Add("HanTra", typeof(string));
                dt.Columns.Add("TrangThai", typeof(string));

                foreach (var l in list)
                    dt.Rows.Add(l.Ma, l.DocGia,
                        l.NgayMuon.ToString("yyyy-MM-dd"),
                        l.HanTra.ToString("yyyy-MM-dd"),
                        l.TrangThai);

                SetRecentLoans(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void SetStats(int books, int readers, int borrowing, int overdue, decimal fine)
        {
            lblBooks.Text = books.ToString();
            lblReaders.Text = readers.ToString();
            lblBorrowing.Text = borrowing.ToString();
            lblOverdue.Text = overdue.ToString();
            lblFine.Text = fine.ToString("N0");
        }

        public void SetRecentLoans(DataTable table)
        {
            dgv.DataSource = table;
            SetupGrid();
        }

        private void BuildUi()
        {
            Padding = new Padding(10);

            var tblCards = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 150,
                ColumnCount = 5,
                RowCount = 1
            };
            for (int i = 0; i < 5; i++)
                tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

            tblCards.Controls.Add(MakeCard("Đầu Sách", "Trong Kho", Color.FromArgb(219, 232, 253), out lblBooks), 0, 0);
            tblCards.Controls.Add(MakeCard("Độc Giả", "Đã đăng ký", Color.FromArgb(237, 231, 250), out lblReaders), 1, 0);
            tblCards.Controls.Add(MakeCard("Đang Mượn", "Phiếu chưa trả", Color.FromArgb(220, 250, 230), out lblBorrowing), 2, 0);
            tblCards.Controls.Add(MakeCard("Quá Hạn", "Cần nhắc trả", Color.FromArgb(253, 224, 224), out lblOverdue), 3, 0);
            tblCards.Controls.Add(MakeCard("Tiền Phạt", "VNĐ đã thu", Color.FromArgb(253, 240, 196), out lblFine), 4, 0);

            var pnlRecent = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };

            var pnlHead = new Panel { Dock = DockStyle.Top, Height = 48 };
            var lblTitle = new Label
            {
                Text = "Phiếu mượn gần nhất",
                AutoSize = true,
                Location = new Point(0, 10),
                Font = new Font("Segoe UI Semibold", 12F),
                ForeColor = UiTheme.Sidebar
            };
            btnMore = new Button { Text = "Xem thêm", Width = 110, Height = 36, Dock = DockStyle.Right };
            UiTheme.StyleButton(btnMore, UiTheme.Accent);
            btnMore.Click += (s, e) => ViewMoreClicked?.Invoke(this, EventArgs.Empty);
            pnlHead.Controls.Add(lblTitle);
            pnlHead.Controls.Add(btnMore);

            dgv = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(dgv);
            dgv.CellFormatting += Dgv_CellFormatting;

            pnlRecent.Controls.Add(dgv);
            pnlRecent.Controls.Add(pnlHead);
            Controls.Add(pnlRecent);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 16 });
            Controls.Add(tblCards);
        }

        private static Panel MakeCard(string title, string sub, Color color, out Label number)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = color,
                Margin = new Padding(0, 0, 14, 0),
                Padding = new Padding(20, 14, 10, 10)
            };
            number = new Label
            {
                Text = "0",
                Dock = DockStyle.Top,
                Height = 52,
                Font = new Font("Segoe UI", 26F, FontStyle.Bold),
                ForeColor = UiTheme.Sidebar
            };
            var lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 34,
                Font = new Font("Segoe UI Semibold", 14F),
                ForeColor = Color.Black
            };
            var lblSub = new Label
            {
                Text = sub,
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 9F),
                ForeColor = UiTheme.Gray
            };
            card.Controls.Add(lblSub);
            card.Controls.Add(lblTitle);
            card.Controls.Add(number);
            return card;
        }

        private void SetupGrid()
        {
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            SetHeader("MaPhieu", "Mã Phiếu");
            SetHeader("DocGia", "Độc Giả");
            SetHeader("NgayMuon", "Ngày Mượn");
            SetHeader("HanTra", "Hạn Trả");
            SetHeader("TrangThai", "Trạng Thái");
        }

        private void SetHeader(string col, string text)
        {
            var c = dgv.Columns[col];
            if (c != null) c.HeaderText = text;
        }

        private void Dgv_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].Name != "TrangThai") return;
            if (e.Value?.ToString() == "Quá hạn")
                e.CellStyle!.ForeColor = Color.FromArgb(220, 38, 38);
        }
    }
}
