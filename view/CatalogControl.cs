using System.Drawing;
using System.Windows.Forms;

namespace Baibaocao.net.view
{
    public class CatalogControl : UserControl
    {
        private readonly CategoryControl categoryControl = new CategoryControl();
        private readonly AuthorControl authorControl = new AuthorControl();
        private readonly PublisherControl publisherControl = new PublisherControl();
        private Button[] tabButtons = null!;
        private Control[] pages = null!;
        private int current = 0;
        public CatalogControl()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.Background;
            Font = new Font("Segoe UI", 10F);
            pages = new Control[] { categoryControl, authorControl, publisherControl };
            var pnlTabs = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 9, 0, 0),
                WrapContents = false
            };
            tabButtons = new[]
            {
                MakeTab("Thể loại", 0),
                MakeTab("Tác giả", 1),
                MakeTab("Nhà xuất bản", 2)
            };
            flow.Controls.AddRange(tabButtons);
            pnlTabs.Controls.Add(flow);
            var pnlContent = new Panel { Dock = DockStyle.Fill };
            foreach (var p in pages)
            {
                p.Dock = DockStyle.Fill;
                p.Visible = false;
                pnlContent.Controls.Add(p);
            }
            Controls.Add(pnlContent);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            Controls.Add(pnlTabs);

            ShowTab(0);
        }
        private Button MakeTab(string text, int index)
        {
            var b = new Button { Text = text, Width = 140, Height = 38 };
            UiTheme.StyleButton(b, UiTheme.Gray);
            b.Click += (s, e) => ShowTab(index);
            return b;
        }
        private void ShowTab(int index)
        {
            current = index;
            for (int i = 0; i < pages.Length; i++)
            {
                pages[i].Visible = i == index;
                UiTheme.StyleButton(tabButtons[i], i == index ? UiTheme.Accent : UiTheme.Gray);
            }
            pages[index].BringToFront();
            RefreshData();
        }
        public void RefreshData()
        {
            if (DesignMode) return;
            switch (current)
            {
                case 0: categoryControl.RefreshData(); break;
                case 1: authorControl.RefreshData(); break;
                case 2: publisherControl.RefreshData(); break;
            }
        }

    }
}