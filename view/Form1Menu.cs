using Baibaocao.net.view;
using Baibaocao.net.Util;
namespace Baibaocao.net
{
    public partial class Form1
    {
        private DashboardControl dashboardControl1 = null!;
        private LoanControl loanControl1 = null!;
        private CatalogControl catalogControl1 = null!;
        private BookStatusControl bookStatusControl1 = null!;
        private Button[] menuButtons = Array.Empty<Button>();
        private Label lblUser = null!;
        private Button btnLogout = null!;

        private void Form1_StyleLoad(object? sender, EventArgs e)
        {
            dashboardControl1 = AddPage(new DashboardControl());
            loanControl1 = AddPage(new LoanControl());
            catalogControl1 = AddPage(new CatalogControl());
            bookStatusControl1 = AddPage(new BookStatusControl());

            dashboardControl1.ViewMoreClicked += (s, ev) => btnMenuLoans_Click(s, ev);

            menuButtons = new[]
            {
                btnMenuDashboard, btnMenuBooks, btnMenuReaders,
                btnMenuLoans, btnMenuCatalog, btnMenuBookStatus, btnMenuEmployees
            };
            BuildUserBar();
            // style các nút menu bên trái
            foreach (var b in menuButtons.Append(btnExit))
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;
                b.FlatAppearance.MouseDownBackColor = UiTheme.SidebarHover;
                b.BackColor = UiTheme.Sidebar;
                b.ForeColor = Color.White;
                b.Font = new Font("Segoe UI", 11F);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(20, 0, 0, 0);
                b.Cursor = Cursors.Hand;
                b.TabStop = false;
            }

            // style trang sách
            UiTheme.StyleGrid(dgvBooks);
            UiTheme.StyleButton(btnThem, UiTheme.Success);
            UiTheme.StyleButton(btnSua, UiTheme.Warning);
            UiTheme.StyleButton(btnXoa, UiTheme.Danger);
            UiTheme.StyleButton(btnTimKiem, UiTheme.Accent);

            ShowPage(dashboardControl1, btnMenuDashboard, "Tổng quan");
        }

        private T AddPage<T>(T page) where T : Control
        {
            page.Dock = DockStyle.Fill;
            page.Visible = false;
            pnlContent.Controls.Add(page);
            return page;
        }
        private void BuildUserBar()
        {
            var pnlUser = new Panel
            {
                Dock = DockStyle.Right,
                Width = 340,
                Padding = new Padding(0, 12, 16, 12)
            };

            btnLogout = new Button { Text = "⏻ Đăng xuất", Dock = DockStyle.Right, Width = 120 };
            UiTheme.StyleButton(btnLogout, UiTheme.Danger);
            btnLogout.Click += (s, e) => Logout();

            lblUser = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI Semibold", 10.5F),
                ForeColor = Color.FromArgb(31, 41, 55),
                Padding = new Padding(0, 0, 12, 0)
            };

            pnlUser.Controls.Add(lblUser);
            pnlUser.Controls.Add(btnLogout);
            pnlHeader.Controls.Add(pnlUser);

            UpdateUserLabel();
        }

        private void UpdateUserLabel()
        {
            var name = Session.CurrentUser?.Fullname;
            lblUser.Text = string.IsNullOrWhiteSpace(name) ? "" : "👤 " + name;
        }

        private void Logout()
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Session.CurrentUser = null;
            Hide();

            using var login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK)
            {
                UpdateUserLabel();
                ShowPage(dashboardControl1, btnMenuDashboard, "Tổng quan");
                Show();
            }
            else
            {
                Close();
            }
        }
        private void ShowPage(Control page, Button activeButton, string title)
        {
            foreach (Control c in pnlContent.Controls) c.Visible = false;   // ẩn mọi trang
            page.Visible = true;
            page.BringToFront();

            foreach (var b in menuButtons) b.BackColor = UiTheme.Sidebar;
            activeButton.BackColor = UiTheme.Accent;

            lblTitle.Text = title;
        }

        private void btnMenuDashboard_Click(object? sender, EventArgs e)
            => ShowPage(dashboardControl1, btnMenuDashboard, "Tổng quan");

        private void btnMenuBooks_Click(object? sender, EventArgs e)
            => ShowPage(pnlBooks, btnMenuBooks, "Quản lý sách");

        private void btnMenuReaders_Click(object? sender, EventArgs e)
            => ShowPage(readerControl1, btnMenuReaders, "Quản lý độc giả");

        private void btnMenuLoans_Click(object? sender, EventArgs e)
        {
            ShowPage(loanControl1, btnMenuLoans, "Mượn trả");
            loanControl1.RefreshData();
        }

        private void btnMenuCatalog_Click(object? sender, EventArgs e)
        {
            ShowPage(catalogControl1, btnMenuCatalog, "Danh mục");
            catalogControl1.RefreshData();
        }

        private void btnMenuBookStatus_Click(object? sender, EventArgs e)
        {
            ShowPage(bookStatusControl1, btnMenuBookStatus, "Tình trạng sách");
            bookStatusControl1.RefreshData();
        }

        private void btnMenuEmployees_Click(object? sender, EventArgs e)
        {
            ShowPage(employeeControl1, btnMenuEmployees, "Quản lý nhân viên");
            employeeControl1.ReloadData();
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Close();
        }
    }
}