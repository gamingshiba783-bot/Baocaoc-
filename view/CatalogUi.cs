using System.Drawing;
using System.Windows.Forms;

namespace Baibaocao.net.view
{
    internal static class CatalogUi
    {
        public static Button MakeButton(string text, Color color, int width)
        {
            var b = new Button { Text = text, Width = width, Height = 38 };
            UiTheme.StyleButton(b, color);
            return b;
        }

        public static void AddRow(TableLayoutPanel tbl, string label, Control input)
        {
            int row = tbl.RowCount++;
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            var lbl = new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = UiTheme.Gray };
            input.Dock = DockStyle.None;
            input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            input.Margin = new Padding(3, 8, 3, 3);
            tbl.Controls.Add(lbl, 0, row);
            tbl.Controls.Add(input, 1, row);
        }
        public static Panel MakeTopBar(Button[] buttons, TextBox txtSearch, Button btnSearch)
        {
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.White };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 12, 0, 0),
                WrapContents = false
            };
            flow.Controls.AddRange(buttons);

            var pnlSearch = new Panel { Dock = DockStyle.Right, Width = 330 };
            txtSearch.Location = new Point(10, 19);
            txtSearch.Width = 210;
            btnSearch.Location = new Point(230, 14);
            pnlSearch.Controls.AddRange(new Control[] { txtSearch, btnSearch });

            pnlTop.Controls.Add(flow);
            pnlTop.Controls.Add(pnlSearch);
            return pnlTop;
        }
        public static Panel MakeFormPanel(string title, out TableLayoutPanel tbl)
        {
            var pnl = new Panel { Dock = DockStyle.Right, Width = 330, BackColor = Color.White, Padding = new Padding(14) };
            var lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 36,
                Font = new Font("Segoe UI Semibold", 12F),
                ForeColor = UiTheme.Sidebar
            };
            tbl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            pnl.Controls.Add(tbl);
            pnl.Controls.Add(lblTitle);
            return pnl;
        }
        public static void Assemble(UserControl host, Panel pnlTop, Panel pnlForm, DataGridView dgv)
        {
            host.Dock = DockStyle.Fill;
            host.BackColor = UiTheme.Background;
            host.Font = new Font("Segoe UI", 10F);

            host.Controls.Add(dgv);
            host.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 10 });
            host.Controls.Add(pnlForm);
            host.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            host.Controls.Add(pnlTop);
        }

        public static void SetupGridBase(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        public static void SetHeader(DataGridView dgv, string col, string text, float weight)
        {
            var c = dgv.Columns[col];
            if (c == null) return;
            c.HeaderText = text;
            c.FillWeight = weight;
        }
    }
}