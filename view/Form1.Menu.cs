namespace Baibaocao.net
{
    // File partial riêng: không đụng tới Form1.cs hiện có của bạn
    public partial class Form1
    {
        private DashboardControl dashboardControl1 = null!;

        private void Form1_StyleLoad(object? sender, EventArgs e)
        {
            // tạo trang Tổng quan, đặt cùng khung chứa với các trang khác
            dashboardControl1 = new DashboardControl { Visible = false };
            pnlContent.Controls.Add(dashboardControl1);
            dashboardControl1.ViewMoreClicked += (s, ev) =>
                MessageBox.Show("Chưa có trang Mượn trả.");   // sau này đổi thành ShowPage(...)

            // style các nút menu bên trái
            foreach (var b in new[] { btnMenuDashboard, btnMenuBooks, btnMenuReaders, btnMenuEmployees, btnExit })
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

        private void ShowPage(Control page, Button activeButton, string title)
        {
            dashboardControl1.Visible = false;
            pnlBooks.Visible = false;
            readerControl1.Visible = false;
            employeeControl1.Visible = false;
            page.Visible = true;
            page.BringToFront();

            foreach (var b in new[] { btnMenuDashboard, btnMenuBooks, btnMenuReaders, btnMenuEmployees })
                b.BackColor = UiTheme.Sidebar;
            activeButton.BackColor = UiTheme.Accent;

            lblTitle.Text = title;
        }

        private void btnMenuDashboard_Click(object? sender, EventArgs e)
            => ShowPage(dashboardControl1, btnMenuDashboard, "Tổng quan");

        private void btnMenuBooks_Click(object? sender, EventArgs e)
            => ShowPage(pnlBooks, btnMenuBooks, "Quản lý sách");

        private void btnMenuReaders_Click(object? sender, EventArgs e)
            => ShowPage(readerControl1, btnMenuReaders, "Quản lý độc giả");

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