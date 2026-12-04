using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using Baibaocao.net.Controller;
using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.SearchBuilder;

namespace Baibaocao.net.view
{
    public class BookStatusControl : UserControl
    {
        private readonly BookStatusController controller =
            new BookStatusController();

        private int selectedId = 0;

        private sealed class StateItem
        {
            public string Text { get; set; } = "";
            public int? Value { get; set; }

            public override string ToString() => Text;
        }

        private DataGridView dgv = null!;

        private TextBox txtTimKiem = null!;

        private ComboBox cboLocTrangThai = null!;
        private ComboBox cboLocTinhTrang = null!;
        private ComboBox cboTinhTrang = null!;

        private NumericUpDown nudTienPhat = null!;

        private Label lblChon = null!;

        private Button btnTimKiem = null!;
        private Button btnLuu = null!;
        private Button btnLamMoi = null!;

        public BookStatusControl()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.Background;
            Font = new Font("Segoe UI", 10F);

            BuildUi();

            Load += (s, e) =>
            {
                if (LicenseManager.UsageMode ==
                    LicenseUsageMode.Designtime) return;

                RefreshData();
            };
        }

        // =====================================================
        // GIAO DIỆN
        // =====================================================

        private void BuildUi()
        {
            // ================= THANH TÌM KIẾM =================

            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.White
            };

            var pnlSearch = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 450,
                Padding = new Padding(0, 5, 0, 0),
                WrapContents = false
            };

            txtTimKiem = new TextBox
            {
                Width = 220,
                Height = 30,
                Margin = new Padding(3, 5, 8, 0),
                PlaceholderText = "Tìm sách / độc giả..."
            };

            btnTimKiem = MakeButton(
                "⌕ Tìm kiếm", UiTheme.Accent, 100);

            btnTimKiem.Margin = new Padding(3, 2, 8, 0);

            btnLamMoi = MakeButton(
                "⟳ Làm mới", UiTheme.Gray, 100);

            btnLamMoi.Margin = new Padding(3, 2, 8, 0);

            flow.Controls.AddRange(new Control[]
            {
                txtTimKiem,
                btnTimKiem,
                btnLamMoi
            });

            pnlSearch.Controls.Add(flow);
            pnlTop.Controls.Add(pnlSearch);

            // ================= FORM BÊN PHẢI =================

            var pnlForm = new Panel
            {
                Dock = DockStyle.Right,
                Width = 340,
                BackColor = Color.White,
                Padding = new Padding(14)
            };

            var lblTitle = new Label
            {
                Text = "Thông tin sách trả",
                Dock = DockStyle.Top,
                Height = 42,
                Font = new Font("Segoe UI Semibold", 12F),
                ForeColor = UiTheme.Sidebar
            };

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 0,
                AutoScroll = true
            };

            tbl.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110));

            tbl.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            // Lọc trạng thái
            cboLocTrangThai = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cboLocTrangThai.Items.AddRange(new object[]
            {
                new StateItem
                {
                    Text = "Tất cả trạng thái",
                    Value = null
                },
                new StateItem
                {
                    Text = "Chưa trả",
                    Value = 1
                },
                new StateItem
                {
                    Text = "Quá hạn",
                    Value = 2
                },
                new StateItem
                {
                    Text = "Đã trả",
                    Value = 3
                }
            });

            cboLocTrangThai.SelectedIndex = 0;

            // Lọc tình trạng
            cboLocTinhTrang = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cboLocTinhTrang.Items.AddRange(new object[]
            {
                "Tất cả tình trạng",
                "Tốt",
                "Hư hỏng",
                "Mất"
            });

            cboLocTinhTrang.SelectedIndex = 0;

            // Thông tin sách được chọn
            lblChon = new Label
            {
                Text = "Chưa chọn chi tiết sách",
                Dock = DockStyle.Fill,
                ForeColor = UiTheme.Gray,
                AutoSize = false
            };

            // Tình trạng sách
            cboTinhTrang = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cboTinhTrang.Items.AddRange(new object[]
            {
                "Tốt",
                "Hư hỏng",
                "Mất"
            });

            cboTinhTrang.SelectedIndex = 0;

            // Tiền phạt
            nudTienPhat = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 100000000,
                Increment = 1000,
                ThousandsSeparator = true,
                Dock = DockStyle.Fill
            };

            // Ghi chú
            var lblNote = new Label
            {
                Text = "Nhập số tiền phạt nếu sách bị hư hỏng hoặc mất.",
                Dock = DockStyle.Fill,
                ForeColor = UiTheme.Gray,
                Font = new Font("Segoe UI", 8.5F),
                AutoSize = false
            };

            // Thêm các dòng vào form
            AddRow(tbl, "Lọc trạng thái", cboLocTrangThai);
            AddRow(tbl, "Lọc tình trạng", cboLocTinhTrang);
            AddRow(tbl, "Chi tiết sách", lblChon, 65);
            AddRow(tbl, "Tình trạng sách", cboTinhTrang);
            AddRow(tbl, "Tiền phạt (VNĐ)", nudTienPhat);
            AddRow(tbl, "Ghi chú", lblNote, 65);

            // Nút lưu
            btnLuu = MakeButton(
                "✓ Lưu cập nhật", UiTheme.Success, 250);

            btnLuu.Dock = DockStyle.Bottom;
            btnLuu.Height = 42;

            // Add vào form
            pnlForm.Controls.Add(tbl);
            pnlForm.Controls.Add(btnLuu);
            pnlForm.Controls.Add(lblTitle);

            // ================= BẢNG DỮ LIỆU =================

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill
            };

            UiTheme.StyleGrid(dgv);

            // ================= ADD CONTROL =================

            Controls.Add(dgv);

            Controls.Add(new Panel
            {
                Dock = DockStyle.Right,
                Width = 10,
                BackColor = UiTheme.Background
            });

            Controls.Add(pnlForm);

            Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 10,
                BackColor = UiTheme.Background
            });

            Controls.Add(pnlTop);

            // ================= SỰ KIỆN =================

            btnTimKiem.Click += (s, e) => LoadData();

            btnLamMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();

                cboLocTrangThai.SelectedIndex = 0;
                cboLocTinhTrang.SelectedIndex = 0;

                RefreshData();
            };

            txtTimKiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadData();
                }
            };

            // Khi thay đổi bộ lọc thì tự động tìm kiếm
            cboLocTrangThai.SelectedIndexChanged += (s, e) =>
            {
                if (IsHandleCreated)
                    LoadData();
            };

            cboLocTinhTrang.SelectedIndexChanged += (s, e) =>
            {
                if (IsHandleCreated)
                    LoadData();
            };

            dgv.CellClick += Dgv_CellClick;

            btnLuu.Click += btnLuu_Click;
        }

        // =====================================================
        // THÊM DÒNG FORM
        // =====================================================

        private static void AddRow(
            TableLayoutPanel tbl,
            string label,
            Control input,
            int height = 48)
        {
            int row = tbl.RowCount++;

            tbl.RowStyles.Add(
                new RowStyle(SizeType.Absolute, height));

            var lbl = new Label
            {
                Text = label,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                ForeColor = UiTheme.Gray
            };

            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(3, 8, 3, 8);

            tbl.Controls.Add(lbl, 0, row);
            tbl.Controls.Add(input, 1, row);
        }

        // =====================================================
        // TẠO BUTTON
        // =====================================================

        private static Button MakeButton(
            string text,
            Color color,
            int width)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = 38
            };

            UiTheme.StyleButton(btn, color);

            return btn;
        }

        // =====================================================
        // LOAD DATA
        // =====================================================

        public void RefreshData()
        {
            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime) return;

            LoadData();
            ClearForm();
        }

        private void LoadData()
        {
            try
            {
                var condition =
                    cboLocTinhTrang.SelectedIndex > 0
                    ? cboLocTinhTrang.Text
                    : null;

                dgv.DataSource = controller.findAll(
                    new BookStatusSearchBuilder
                    {
                        Keyword = txtTimKiem.Text.Trim(),

                        State = (cboLocTrangThai.SelectedItem
                            as StateItem)?.Value,

                        Condition = condition
                    });

                SetupGrid();

                selectedId = 0;

                lblChon.Text = "Chưa chọn chi tiết sách";

                nudTienPhat.Value = 0;

                if (cboTinhTrang.Items.Count > 0)
                    cboTinhTrang.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // CẤU HÌNH BẢNG
        // =====================================================

        private void SetupGrid()
        {
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.MultiSelect = false;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.BackgroundColor = Color.White;

            SetHeader("Ma", "Mã", 35);
            SetHeader("TenSach", "Tên sách", 140);
            SetHeader("DocGia", "Độc giả", 100);

            SetHeader("NgayMuon", "Ngày mượn", 75, "dd/MM/yyyy");
            SetHeader("HanTra", "Hạn trả", 75, "dd/MM/yyyy");
            SetHeader("NgayTra", "Ngày trả", 75, "dd/MM/yyyy");

            SetHeader("TinhTrang", "Tình trạng", 70);
            SetHeader("TienPhat", "Tiền phạt", 65, "N0");

            SetHeader("NhanVienNhan", "NV nhận", 85);
            SetHeader("TrangThai", "Trạng thái", 70);

            if (dgv.Columns["LoanId"] != null)
                dgv.Columns["LoanId"]!.Visible = false;
        }

        private void SetHeader(
            string col,
            string text,
            float weight,
            string? format = null)
        {
            var c = dgv.Columns[col];

            if (c == null) return;

            c.HeaderText = text;
            c.FillWeight = weight;

            if (!string.IsNullOrEmpty(format))
                c.DefaultCellStyle.Format = format;
        }

        // =====================================================
        // CHỌN DÒNG
        // =====================================================

        private void Dgv_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgv.Rows[e.RowIndex].DataBoundItem
                is not BookStatusDTO dto)
                return;

            selectedId = dto.Ma;

            lblChon.Text =
                $"Mã: {dto.Ma}\n{dto.TenSach} - {dto.DocGia}";

            cboTinhTrang.Text = dto.TinhTrang;

            nudTienPhat.Value = Math.Min(
                nudTienPhat.Maximum,
                Math.Max(0, dto.TienPhat));
        }

        // =====================================================
        // LƯU CẬP NHẬT
        // =====================================================

        private void btnLuu_Click(
            object? sender,
            EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn sách cần cập nhật!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                controller.UpdateCondition(
                    selectedId,
                    cboTinhTrang.Text,
                    (int)nudTienPhat.Value);

                MessageBox.Show(
                    "Cập nhật thông tin sách trả thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // LÀM MỚI FORM
        // =====================================================

        private void ClearForm()
        {
            selectedId = 0;

            lblChon.Text = "Chưa chọn chi tiết sách";

            nudTienPhat.Value = 0;

            if (cboTinhTrang.Items.Count > 0)
                cboTinhTrang.SelectedIndex = 0;

            dgv.ClearSelection();
        }
    }
}