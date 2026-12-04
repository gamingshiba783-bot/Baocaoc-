
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Baibaocao.net.Controller;
using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.SearchBuilder;

namespace Baibaocao.net.view
{
    public class LoanControl : UserControl
    {
        private readonly LoanController loanController = new LoanController();

        private int selectedId = 0;
        private string selectedCondition = "";

        private sealed class StatusItem
        {
            public string Text { get; set; } = "";
            public int? Value { get; set; }

            public override string ToString() => Text;
        }

        // Controls
        private DataGridView dgvLoans = null!;

        private TextBox txtTimKiem = null!;
        private TextBox txtFine = null!;

        private ComboBox cboLocTrangThai = null!;
        private ComboBox cboDocGia = null!;
        private ComboBox cboSach = null!;
        private ComboBox cboNhanVien = null!;
        private ComboBox cboTrangThai = null!;

        private DateTimePicker dtpNgayMuon = null!;
        private DateTimePicker dtpHanTra = null!;
        private DateTimePicker dtpNgayTra = null!;

        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnTraSach = null!;
        private Button btnLamMoi = null!;
        private Button btnTimKiem = null!;

        public LoanControl()
        {
            BuildUi();
            Load += LoanControl_Load;
        }

        private void LoanControl_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            InitStaticComboBoxes();
            RefreshData();
        }

        // =====================================================
        // GIAO DIỆN
        // =====================================================

        private void BuildUi()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.Background;
            Font = new Font("Segoe UI", 10F);

            // Thanh chức năng
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.White
            };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 12, 0, 0),
                WrapContents = false
            };

            btnThem = MakeButton("＋ Thêm", UiTheme.Success, 95);
            btnSua = MakeButton("✎ Sửa", UiTheme.Warning, 90);
            btnXoa = MakeButton("✖ Xóa", UiTheme.Danger, 90);
            btnTraSach = MakeButton("↩ Trả sách", UiTheme.Accent, 115);
            btnLamMoi = MakeButton("⟳ Làm mới", UiTheme.Gray, 110);

            flow.Controls.AddRange(new Control[]
            {
                btnThem, btnSua, btnXoa, btnTraSach, btnLamMoi
            });

            pnlTop.Controls.Add(flow);

            // Thanh tìm kiếm
            var pnlFilter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.White
            };

            txtTimKiem = new TextBox
            {
                Location = new Point(10, 14),
                Width = 230,
                PlaceholderText = "Tìm độc giả, sách..."
            };

            cboLocTrangThai = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(250, 14),
                Width = 160
            };

            btnTimKiem = MakeButton("🔍 Tìm", UiTheme.Accent, 95);
            btnTimKiem.Location = new Point(420, 7);

            pnlFilter.Controls.AddRange(new Control[]
            {
                txtTimKiem, cboLocTrangThai, btnTimKiem
            });

            // Form thông tin phiếu mượn
            var pnlForm = new Panel
            {
                Dock = DockStyle.Right,
                Width = 340,
                BackColor = Color.White,
                Padding = new Padding(14)
            };

            var lblTitle = new Label
            {
                Text = "Thông tin phiếu mượn",
                Dock = DockStyle.Top,
                Height = 36,
                Font = new Font("Segoe UI Semibold", 12F),
                ForeColor = UiTheme.Sidebar
            };

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                AutoScroll = true
            };

            tbl.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 105));

            tbl.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            // Khởi tạo controls
            cboDocGia = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cboSach = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cboNhanVien = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            dtpNgayMuon = MakeDate(false);
            dtpHanTra = MakeDate(false);
            dtpNgayTra = MakeDate(true);

            txtFine = new TextBox
            {
                PlaceholderText = "Nhập tiền phạt...",
                Width = 180
            };

            cboTrangThai = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Chỉ cho nhập số nguyên và phím điều khiển
            txtFine.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) &&
                    !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            // Thêm các dòng
            AddRow(tbl, "Độc giả", cboDocGia);
            AddRow(tbl, "Sách", cboSach);
            AddRow(tbl, "Nhân viên", cboNhanVien);
            AddRow(tbl, "Ngày mượn", dtpNgayMuon);
            AddRow(tbl, "Hạn trả", dtpHanTra);
            AddRow(tbl, "Ngày trả", dtpNgayTra);
            AddRow(tbl, "Tiền phạt", txtFine);
            AddRow(tbl, "Trạng thái", cboTrangThai);

            pnlForm.Controls.Add(tbl);
            pnlForm.Controls.Add(lblTitle);

            // DataGridView
            dgvLoans = new DataGridView
            {
                Dock = DockStyle.Fill
            };

            UiTheme.StyleGrid(dgvLoans);

            // Thứ tự Dock
            Controls.Add(dgvLoans);
            Controls.Add(new Panel
            {
                Dock = DockStyle.Right,
                Width = 10
            });

            Controls.Add(pnlForm);
            Controls.Add(pnlFilter);

            Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 10
            });

            Controls.Add(pnlTop);

            // Sự kiện
            dgvLoans.CellClick += dgvLoans_CellClick;
            dgvLoans.CellFormatting += dgvLoans_CellFormatting;

            btnTimKiem.Click += btnTimKiem_Click;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnTraSach.Click += btnTraSach_Click;

            btnLamMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                cboLocTrangThai.SelectedIndex = 0;
                RefreshData();
            };

            txtTimKiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnTimKiem.PerformClick();
                }
            };
        }


        private static Button MakeButton(
            string text, Color color, int width)
        {
            var b = new Button
            {
                Text = text,
                Width = width,
                Height = 38
            };

            UiTheme.StyleButton(b, color);
            return b;
        }

        private static DateTimePicker MakeDate(bool optional)
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                ShowCheckBox = optional,
                Checked = !optional
            };
        }

        private static void AddRow(
            TableLayoutPanel tbl,
            string label,
            Control input)
        {
            int row = tbl.RowCount++;

            tbl.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 42));

            var lbl = new Label
            {
                Text = label,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                ForeColor = UiTheme.Gray
            };

            input.Dock = DockStyle.None;
            input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            input.Margin = new Padding(3, 8, 3, 3);

            tbl.Controls.Add(lbl, 0, row);
            tbl.Controls.Add(input, 1, row);
        }

        private void InitStaticComboBoxes()
        {
            cboLocTrangThai.Items.Clear();

            cboLocTrangThai.Items.Add(
                new StatusItem
                {
                    Text = "Tất cả trạng thái",
                    Value = null
                });

            cboLocTrangThai.Items.Add(
                new StatusItem
                {
                    Text = "Đang mượn",
                    Value = 1
                });

            cboLocTrangThai.Items.Add(
                new StatusItem
                {
                    Text = "Quá hạn",
                    Value = 2
                });

            cboLocTrangThai.Items.Add(
                new StatusItem
                {
                    Text = "Đã trả",
                    Value = 0
                });

            cboLocTrangThai.SelectedIndex = 0;

            cboTrangThai.Items.Clear();

            cboTrangThai.Items.Add(
                new StatusItem
                {
                    Text = "Đang mượn",
                    Value = 1
                });

            cboTrangThai.Items.Add(
                new StatusItem
                {
                    Text = "Quá hạn",
                    Value = 2
                });

            cboTrangThai.Items.Add(
                new StatusItem
                {
                    Text = "Đã trả",
                    Value = 0
                });

            cboTrangThai.SelectedIndex = 0;
        }

        private void LoadComboBoxes()
        {
            cboNhanVien.DisplayMember = "Fullname";
            cboNhanVien.ValueMember = "Id";
            cboNhanVien.DataSource = loanController.GetEmployees();

            cboDocGia.DisplayMember = "FullName";
            cboDocGia.ValueMember = "Id";
            cboDocGia.DataSource = loanController.GetReaders();

            cboSach.DisplayMember = "BookTitle";
            cboSach.ValueMember = "Id";
            cboSach.DataSource = loanController.GetBooks();
        }

        public void RefreshData()
        {
            try
            {
                LoadComboBoxes();
                LoadLoans();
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

        private void LoadLoans(LoanSearchBuilder? builder = null)
        {
            dgvLoans.DataSource = loanController.findAll(
                builder ?? new LoanSearchBuilder());

            SetupGrid();
        }
        private void SetupGrid()
        {
            dgvLoans.AllowUserToAddRows = false;
            dgvLoans.ReadOnly = true;
            dgvLoans.RowHeadersVisible = false;

            dgvLoans.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvLoans.MultiSelect = false;

            dgvLoans.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            SetHeader("Ma", "Mã", 35);
            SetHeader("DocGia", "Độc giả", 110);
            SetHeader("NhanVien", "Nhân viên", 90);
            SetHeader("TienPhat", "Tiền phạt", 60);
            SetHeader("TenSach", "Sách mượn", 130);

            SetHeader("NgayMuon", "Ngày mượn", 80, "dd/MM/yyyy");
            SetHeader("HanTra", "Hạn trả", 80, "dd/MM/yyyy");
            SetHeader("NgayTraThucTe", "Ngày trả", 80, "dd/MM/yyyy");

            SetHeader("TrangThai", "Trạng thái", 80);

            foreach (var name in new[]
            {
                "ReaderId",
                "BookId",
                "Status",
                "Details",
                "EmployeeId",
                "TinhTrangTra"
            })
            {
                if (dgvLoans.Columns[name] != null)
                    dgvLoans.Columns[name]!.Visible = false;
            }
        }

        private void SetHeader(
            string col,
            string text,
            float weight = 100,
            string? format = null)
        {
            var c = dgvLoans.Columns[col];

            if (c == null) return;

            c.HeaderText = text;
            c.FillWeight = weight;

            if (!string.IsNullOrEmpty(format))
                c.DefaultCellStyle.Format = format;
        }

        private void dgvLoans_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvLoans.Columns[e.ColumnIndex].Name != "TrangThai")
                return;

            if (e.CellStyle == null) return;

            if (e.Value?.ToString() == "Quá hạn")
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(220, 38, 38);
            }
        }


        private void dgvLoans_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvLoans.Rows[e.RowIndex].DataBoundItem
                is not LoanDTO dto)
                return;

            selectedId = dto.Ma;

            cboDocGia.SelectedValue = dto.ReaderId;

            if (dto.BookId > 0)
                cboSach.SelectedValue = dto.BookId;

            dtpNgayMuon.Value = dto.NgayMuon;
            dtpHanTra.Value = dto.HanTra;

            if (dto.NgayTraThucTe.HasValue)
            {
                dtpNgayTra.Checked = true;
                dtpNgayTra.Value = dto.NgayTraThucTe.Value;
            }
            else
            {
                dtpNgayTra.Checked = false;
            }

            txtFine.Text = dto.TienPhat.ToString();

            selectedCondition = dto.TinhTrangTra;

            cboTrangThai.SelectedIndex =
                dto.Status == 2 ? 1 :
                dto.Status == 0 ? 2 : 0;

            if (dto.EmployeeId > 0)
                cboNhanVien.SelectedValue = dto.EmployeeId;
        }


        private void btnTimKiem_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                var filterStatus =
                    (cboLocTrangThai.SelectedItem as StatusItem)?.Value;

                LoadLoans(new LoanSearchBuilder
                {
                    Keyword = txtTimKiem.Text.Trim(),
                    Status = filterStatus
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message);
            }
        }

        private void btnThem_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                var dto = ReadForm();

                dto.Ma = 0;

                loanController.Add(dto);

                MessageBox.Show(
                    "Thêm phiếu mượn thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadLoans();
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

        private void btnSua_Click(
            object? sender,
            EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("Hãy chọn phiếu mượn cần sửa");
                return;
            }

            try
            {
                var dto = ReadForm();

                dto.Ma = selectedId;

                loanController.Update(dto);

                MessageBox.Show(
                    "Cập nhật phiếu mượn thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadLoans();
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

        private void btnXoa_Click(
            object? sender,
            EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("Hãy chọn phiếu mượn cần xóa");
                return;
            }

            if (MessageBox.Show(
                "Bạn có chắc chắn muốn xóa phiếu mượn này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                loanController.Delete(selectedId);

                MessageBox.Show("Xóa phiếu mượn thành công!");

                LoadLoans();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message);
            }
        }

        private void btnTraSach_Click(
            object? sender,
            EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("Hãy chọn phiếu mượn cần trả sách");
                return;
            }

            try
            {
                int employeeId =
                    cboNhanVien.SelectedValue is int emp ? emp : 0;

                if (employeeId <= 0)
                {
                    MessageBox.Show("Hãy chọn nhân viên nhận sách trả");
                    return;
                }

                DateTime returnDate = dtpNgayTra.Checked
                    ? dtpNgayTra.Value.Date
                    : DateTime.Today;

                string condition = "Tốt";

                loanController.ReturnBook(
                    selectedId,
                    null,
                    returnDate,
                    condition,
                    employeeId);

                MessageBox.Show(
                    "Trả sách thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadLoans();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message);
            }
        }

        private LoanDTO ReadForm()
        {
            int fine = 0;

            if (!string.IsNullOrWhiteSpace(txtFine.Text))
            {
                if (!int.TryParse(txtFine.Text.Trim(), out fine))
                {
                    throw new Exception(
                        "Tiền phạt phải là số nguyên hợp lệ!");
                }
            }

            if (fine < 0)
            {
                throw new Exception(
                    "Tiền phạt không được nhỏ hơn 0!");
            }

            if (cboDocGia.SelectedValue == null)
                throw new Exception("Hãy chọn độc giả!");

            if (cboSach.SelectedValue == null)
                throw new Exception("Hãy chọn sách!");

            if (cboNhanVien.SelectedValue == null)
                throw new Exception("Hãy chọn nhân viên!");

            if (dtpHanTra.Value.Date < dtpNgayMuon.Value.Date)
                throw new Exception(
                    "Hạn trả phải lớn hơn hoặc bằng ngày mượn!");

            if (dtpNgayTra.Checked &&
                dtpNgayTra.Value.Date < dtpNgayMuon.Value.Date)
            {
                throw new Exception(
                    "Ngày trả thực tế không thể nhỏ hơn ngày mượn!");
            }

            var status =
                (cboTrangThai.SelectedItem as StatusItem)?.Value ?? 1;

            return new LoanDTO
            {
                ReaderId = cboDocGia.SelectedValue is int r ? r : 0,

                EmployeeId = cboNhanVien.SelectedValue is int em
                    ? em : 0,

                BookId = cboSach.SelectedValue is int b ? b : 0,

                NgayMuon = dtpNgayMuon.Value.Date,

                HanTra = dtpHanTra.Value.Date,

                NgayTraThucTe = dtpNgayTra.Checked
                    ? dtpNgayTra.Value.Date
                    : null,

                TienPhat = fine,

                TinhTrangTra = selectedCondition,

                Status = status
            };
        }
        private void ClearForm()
        {
            selectedId = 0;
            selectedCondition = "";

            dgvLoans.ClearSelection();

            dtpNgayMuon.Value = DateTime.Today;

            dtpHanTra.Value = DateTime.Today.AddDays(14);

            dtpNgayTra.Checked = false;

            txtFine.Clear();

            if (cboDocGia.Items.Count > 0)
                cboDocGia.SelectedIndex = 0;
            if (cboSach.Items.Count > 0)
                cboSach.SelectedIndex = 0;
            if (cboNhanVien.Items.Count > 0)
                cboNhanVien.SelectedIndex = 0;
            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;
        }
    }
}