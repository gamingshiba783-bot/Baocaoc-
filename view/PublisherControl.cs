using Baibaocao.net.Controller;
using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.SearchBuilder;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Baibaocao.net.view
{
    public class PublisherControl : UserControl
    {
        private readonly PublisherController controller = new PublisherController();
        private int selectedId = 0;

        private DataGridView dgv = null!;
        private TextBox txtTimKiem = null!, txtTen = null!, txtDiaChi = null!, txtDienThoai = null!, txtEmail = null!;
        private Button btnThem = null!, btnSua = null!, btnXoa = null!, btnLamMoi = null!, btnTimKiem = null!;

        public PublisherControl()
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
            txtTimKiem = new TextBox { PlaceholderText = "Tìm nhà xuất bản..." };
            btnTimKiem = CatalogUi.MakeButton("🔍 Tìm", UiTheme.Accent, 90);

            var pnlTop = CatalogUi.MakeTopBar(new[] { btnThem, btnSua, btnXoa, btnLamMoi }, txtTimKiem, btnTimKiem);

            var pnlForm = CatalogUi.MakeFormPanel("Thông tin nhà xuất bản", out var tbl);
            txtTen = new TextBox { MaxLength = 150 };
            txtDiaChi = new TextBox { MaxLength = 255 };
            txtDienThoai = new TextBox { MaxLength = 20 };
            txtEmail = new TextBox { MaxLength = 100 };
            CatalogUi.AddRow(tbl, "Tên NXB", txtTen);
            CatalogUi.AddRow(tbl, "Địa chỉ", txtDiaChi);
            CatalogUi.AddRow(tbl, "Điện thoại", txtDienThoai);
            CatalogUi.AddRow(tbl, "Email", txtEmail);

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
                dgv.DataSource = controller.findAll(new PublisherSearchBuilder { Keyword = txtTimKiem.Text.Trim() });
                CatalogUi.SetupGridBase(dgv);
                CatalogUi.SetHeader(dgv, "Ma", "Mã", 25);
                CatalogUi.SetHeader(dgv, "TenNXB", "Tên NXB", 90);
                CatalogUi.SetHeader(dgv, "DiaChi", "Địa chỉ", 60);
                CatalogUi.SetHeader(dgv, "DienThoai", "Điện thoại", 60);
                CatalogUi.SetHeader(dgv, "Email", "Email", 80);
                CatalogUi.SetHeader(dgv, "SoSach", "Số sách", 35);
            }
            catch (Exception ex) { MessageBox.Show(ex.InnerException?.Message ?? ex.Message); }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgv.Rows[e.RowIndex].DataBoundItem is not PublisherDTO dto) return;
            selectedId = dto.Ma;
            txtTen.Text = dto.TenNXB;
            txtDiaChi.Text = dto.DiaChi;
            txtDienThoai.Text = dto.DienThoai;
            txtEmail.Text = dto.Email;
        }

        private PublisherDTO ReadForm()
        {
            var ten = txtTen.Text.Trim();
            var sdt = txtDienThoai.Text.Trim();
            var email = txtEmail.Text.Trim();

            if (ten.Length == 0)
            {
                txtTen.Focus();
                throw new Exception("Hãy nhập tên nhà xuất bản.");
            }
            if (!Regex.IsMatch(sdt, @"^\d{10}$"))
            {
                txtDienThoai.Focus();
                throw new Exception("Số điện thoại phải gồm đúng 10 chữ số.");
            }
            if (email.Length > 0 && !Regex.IsMatch(email, @"^[\w.+-]+@[\w-]+(\.[\w-]+)+$"))
            {
                txtEmail.Focus();
                throw new Exception("Email không hợp lệ.");
            }

            return new PublisherDTO
            {
                TenNXB = ten,
                DiaChi = txtDiaChi.Text.Trim(),
                DienThoai = sdt,
                Email = email
            };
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
            if (selectedId == 0) { MessageBox.Show("Hãy chọn nhà xuất bản cần xóa"); return; }
            if (MessageBox.Show("Xóa nhà xuất bản này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Run(() => controller.Delete(selectedId));
        }

        private void ClearForm()
        {
            selectedId = 0;
            txtTen.Clear();
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            txtEmail.Clear();
            dgv.ClearSelection();
        }
    }
}