namespace Baibaocao.net
{
    /// <summary>Màu sắc + hàm style dùng chung cho toàn bộ ứng dụng (tông xanh dương).</summary>
    internal static class UiTheme
    {
        public static readonly Color Sidebar = ColorTranslator.FromHtml("#1E3A8A");
        public static readonly Color SidebarHover = ColorTranslator.FromHtml("#2A4BB5");
        public static readonly Color Accent = ColorTranslator.FromHtml("#3B82F6");
        public static readonly Color Success = ColorTranslator.FromHtml("#2563EB");
        public static readonly Color Warning = ColorTranslator.FromHtml("#0EA5E9");
        public static readonly Color Danger = ColorTranslator.FromHtml("#EF4444");
        public static readonly Color Gray = ColorTranslator.FromHtml("#64748B");
        public static readonly Color Background = ColorTranslator.FromHtml("#EFF6FF");
        public static readonly Color Border = ColorTranslator.FromHtml("#DBEAFE");

        public static void StyleButton(Button b, Color back)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI Semibold", 10F);
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.GridColor = Border;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersDefaultCellStyle.BackColor = Sidebar;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Sidebar;

            g.RowTemplate.Height = 32;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            g.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#BFDBFE");
            g.DefaultCellStyle.SelectionForeColor = Color.Black;
            g.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F5F9FF");
        }
    }
}