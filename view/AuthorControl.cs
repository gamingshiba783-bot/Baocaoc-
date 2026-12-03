using System;
using System.Drawing;
using System.Windows.Forms;
using Baibaocao.net.Controller;
using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.SearchBuilder;

namespace Baibaocao.net.view
{
    public class AuthorControl : UserControl
    {
        private readonly AuthorController controller = new AuthorController();
        private int selectedId = 0;

        private DataGridView dgv = null!;
        private TextBox txtTimKiem = null!, txtTen = null!, txtDiaChi = null!, txtNamSinh = null!;
        private Button btnThem = null!, btnSua = null!, btnXoa = null!, btnLamMoi = null!, btnTimKiem = null!;

        public AuthorControl()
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
            txtTimKiem = new TextBox { PlaceholderText = "Tìm tác giả..." };
            btnTimKiem = CatalogUi.MakeButton("🔍 Tìm", UiTheme.Accent, 90);

            var pnlTop = CatalogUi.MakeTopBar(new[] { btnThem, btnSua, btnXoa, btnLamMoi }, txtTimKiem, btnTimKiem);

            var pnlForm = CatalogUi.MakeFormPanel("Thông tin tác giả", out var tbl);
            txtTen = new TextBox { MaxLength = 150 };
            txtDiaChi = new TextBox { MaxLength = 255 };
            txtNamSinh = new TextBox { MaxLength = 4 };
            CatalogUi.AddRow(tbl, "Tên tác giả", txtTen);
            CatalogUi.AddRow(tbl, "Địa chỉ", txtDiaChi);
            CatalogUi.AddRow(tbl, "Năm sinh", txtNamSinh);

            dgv = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(dgv);

            CatalogUi.Assemble(this, pnlTop, pnlForm, dgv);

            dgv.CellClick += Dgv_CellClick;
            btnTimKiem.Click += (s, e) => RefreshData();
            btnThem.Click += (s, e) => Run(() => controller.Add(ReadForm()));
            btnSua.Click += (s, e) => Run(() => { var d = ReadForm(); d.Ma = selectedId; controller.Update(d); });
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
                dgv.DataSource = controller.findAll(new AuthorSearchBuilder { Keyword = txtTimKiem.Text.Trim() });
                CatalogUi.SetupGridBase(dgv);
                CatalogUi.SetHeader(dgv, "Ma", "Mã", 25);
                CatalogUi.SetHeader(dgv, "TenTacGia", "Tên tác giả", 100);
                CatalogUi.SetHeader(dgv, "DiaChi", "Địa chỉ", 70);
                CatalogUi.SetHeader(dgv, "NamSinh", "Năm sinh", 40);
                CatalogUi.SetHeader(dgv, "SoSach", "Số sách", 35);
            }
            catch (Exception ex) { MessageBox.Show(ex.InnerException?.Message ?? ex.Message); }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgv.Rows[e.RowIndex].DataBoundItem is not AuthorDTO dto) return;
            selectedId = dto.Ma;
            txtTen.Text = dto.TenTacGia;
            txtDiaChi.Text = dto.DiaChi;
            txtNamSinh.Text = dto.NamSinh?.ToString() ?? "";
        }

        private AuthorDTO ReadForm()
        {
            int? year = null;
            var text = txtNamSinh.Text.Trim();
            if (text.Length > 0)
            {
                if (!int.TryParse(text, out int y)) throw new Exception("Năm sinh phải là số");
                year = y;
            }
            return new AuthorDTO { TenTacGia = txtTen.Text.Trim(), DiaChi = txtDiaChi.Text.Trim(), NamSinh = year };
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
            if (selectedId == 0) { MessageBox.Show("Hãy chọn tác giả cần xóa"); return; }
            if (MessageBox.Show("Xóa tác giả này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Run(() => controller.Delete(selectedId));
        }

        private void ClearForm()
        {
            selectedId = 0;
            txtTen.Clear();
            txtDiaChi.Clear();
            txtNamSinh.Clear();
            dgv.ClearSelection();
        }
    }
}