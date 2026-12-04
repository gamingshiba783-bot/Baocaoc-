using System;
using System.Drawing;
using System.Windows.Forms;
using Baibaocao.net.Controller;
using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.SearchBuilder;

namespace Baibaocao.net.view
{
    public class CategoryControl : UserControl
    {
        private readonly CategoryController controller = new CategoryController();
        private int selectedId = 0;

        private DataGridView dgv = null!;
        private TextBox txtTimKiem = null!, txtTen = null!;
        private Button btnThem = null!, btnSua = null!, btnXoa = null!, btnLamMoi = null!, btnTimKiem = null!;

        public CategoryControl()
        {
            BuildUi();
            Load += (s, e) => { if (!DesignMode) RefreshData(); };
        }

        private void BuildUi()
        {
            btnThem = CatalogUi.MakeButton("＋ Thêm", UiTheme.Success, 95);
            btnSua = CatalogUi.MakeButton("✎ Sửa", UiTheme.Warning, 90);
            btnXoa = CatalogUi.MakeButton("✖ Xóa", UiTheme.Danger, 90);
            btnLamMoi = CatalogUi.MakeButton("⟳ Làm mới", UiTheme.Gray, 110);
            txtTimKiem = new TextBox { PlaceholderText = "Tìm danh mục..." };
            btnTimKiem = CatalogUi.MakeButton("🔍 Tìm", UiTheme.Accent, 90);

            var pnlTop = CatalogUi.MakeTopBar(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi }.OfType<Button>().ToArray(),
                                              txtTimKiem, btnTimKiem);

            var pnlForm = CatalogUi.MakeFormPanel("Thông tin thể loại", out var tbl);
            txtTen = new TextBox { MaxLength = 100 };
            CatalogUi.AddRow(tbl, "Tên thể loại", txtTen);

            dgv = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(dgv);

            CatalogUi.Assemble(this, pnlTop, pnlForm, dgv);

            dgv.CellClick += Dgv_CellClick;
            btnTimKiem.Click += (s, e) => RefreshData();
            btnThem.Click += (s, e) => Run(() => controller.Add(new CategoryDTO { TenDanhMuc = txtTen.Text.Trim() }));
            btnSua.Click += (s, e) => Run(() => controller.Update(new CategoryDTO { Ma = selectedId, TenDanhMuc = txtTen.Text.Trim() }));
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => { txtTimKiem.Clear(); ClearForm(); RefreshData(); };
            txtTimKiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; RefreshData(); }
            };
        }

        public void RefreshData()
        {
            try
            {
                dgv.DataSource = controller.findAll(new CategorySearchBuilder { TenDanhMuc = txtTimKiem.Text.Trim() });
                CatalogUi.SetupGridBase(dgv);
                CatalogUi.SetHeader(dgv, "Ma", "Mã", 25);
                CatalogUi.SetHeader(dgv, "TenDanhMuc", "Tên thể loại", 100);
                CatalogUi.SetHeader(dgv, "SoSach", "Số sách", 30);
            }
            catch (Exception ex) { MessageBox.Show(ex.InnerException?.Message ?? ex.Message); }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgv.Rows[e.RowIndex].DataBoundItem is not CategoryDTO dto) return;
            selectedId = dto.Ma;
            txtTen.Text = dto.TenDanhMuc;
        }
        private void Run(Action action)
        {
            try
            {
                action();
                ClearForm();
                RefreshData();
            }
            catch (Exception ex) { MessageBox.Show(ex.InnerException?.Message ?? ex.Message); }
        }
        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("Hãy chọn thể loại cần xóa"); return; }
            if (MessageBox.Show("Xóa thể loại này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Run(() => controller.Delete(selectedId));
        }
        private void ClearForm()
        {
            selectedId = 0;
            txtTen.Clear();
            dgv.ClearSelection();
        }
    }
}