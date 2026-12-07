using Baibaocao.net.Controller;
using Baibaocao.net.Enums;
using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.Entity;
using Baibaocao.net.Model.SearchBuilder;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace Baibaocao.net
{
    public class EmployeeControl : UserControl
    {
        private readonly EmployeeController controller = new EmployeeController();
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!, txtCode = null!, txtName = null!, txtAddress = null!,
                        txtPhone = null!, txtEmail = null!, txtPassword = null!;
        private DateTimePicker dtpBirth = null!, dtpHire = null!;
        private ComboBox cboGender = null!, cboRole = null!, cboStatus = null!;
        private Button btnAdd = null!, btnEdit = null!, btnDelete = null!, btnClear = null!, btnSearch = null!;

        private int _selectedId = 0;

        public EmployeeControl()
        {
            BuildUi();
            Load += (s, e) =>
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
                LoadRoles();
                ReloadData();
            };
        }
        public void ReloadData()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            LoadData(txtSearch.Text.Trim());
            ClearForm();
        }
        private void BuildUi()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.Background;
            Font = new Font("Segoe UI", 10F);
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.White };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 470,
                Padding = new Padding(10, 12, 0, 0),
                WrapContents = false
            };
            btnAdd = MakeButton("＋ Thêm", UiTheme.Success, 100);
            btnEdit = MakeButton("✎ Sửa", UiTheme.Warning, 100);
            btnDelete = MakeButton("✖ Xóa", UiTheme.Danger, 100);
            btnClear = MakeButton("⟳ Làm mới", UiTheme.Gray, 110);
            flow.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnClear });

            var pnlSearch = new Panel { Dock = DockStyle.Right, Width = 340 };
            txtSearch = new TextBox { Location = new Point(10, 19), Width = 215, PlaceholderText = "Tên, mã NV hoặc SĐT..." };
            btnSearch = MakeButton("🔍 Tìm", UiTheme.Accent, 95);
            btnSearch.Location = new Point(235, 14);
            pnlSearch.Controls.AddRange(new Control[] { txtSearch, btnSearch });

            pnlTop.Controls.Add(flow);
            pnlTop.Controls.Add(pnlSearch);
            var pnlForm = new Panel { Dock = DockStyle.Right, Width = 340, BackColor = Color.White, Padding = new Padding(14) };
            var lblTitle = new Label
            {
                Text = "Thông tin nhân viên",
                Dock = DockStyle.Top,
                Height = 36,
                Font = new Font("Segoe UI Semibold", 12F),
                ForeColor = UiTheme.Sidebar
            };
            var tbl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtCode = new TextBox { PlaceholderText = "Để trống = tự sinh" };
            txtName = new TextBox();
            dtpBirth = MakeDate();
            txtAddress = new TextBox();
            txtPhone = new TextBox { MaxLength = 11 };
            txtEmail = new TextBox();
            txtPassword = new TextBox { UseSystemPasswordChar = true, PlaceholderText = "Để trống = giữ nguyên" };
            cboRole = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            dtpHire = MakeDate();
            cboGender = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true };
            cboGender.Format += (s, e) => e.Value = e.ListItem?.ToString();
            cboGender.DataSource = Enum.GetValues(typeof(Gender));

            cboStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true };
            cboStatus.Format += (s, e) =>
            {
                if (e.ListItem is EmployeeStatus st) e.Value = StatusText(st);
            };
            cboStatus.DataSource = Enum.GetValues(typeof(EmployeeStatus));
            AddRow(tbl, "Mã NV", txtCode);
            AddRow(tbl, "Họ tên", txtName);
            AddRow(tbl, "Ngày sinh", dtpBirth);
            AddRow(tbl, "Giới tính", cboGender);
            AddRow(tbl, "Địa chỉ", txtAddress);
            AddRow(tbl, "Điện thoại", txtPhone);
            AddRow(tbl, "Email", txtEmail);
            AddRow(tbl, "Mật khẩu", txtPassword);
            AddRow(tbl, "Vai trò", cboRole);
            AddRow(tbl, "Ngày vào làm", dtpHire);
            AddRow(tbl, "Trạng thái", cboStatus);
            pnlForm.Controls.Add(tbl);
            pnlForm.Controls.Add(lblTitle);
            dgv = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(dgv);
            Controls.Add(dgv);
            Controls.Add(new Panel { Dock = DockStyle.Right, Width = 10 });
            Controls.Add(pnlForm);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            Controls.Add(pnlTop);
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => { txtSearch.Clear(); ReloadData(); };
            btnSearch.Click += (s, e) => { LoadData(txtSearch.Text.Trim()); ClearForm(); };
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch.PerformClick(); }
            };
            dgv.SelectionChanged += (s, e) => FillFormFromGrid();
            dgv.CellFormatting += Dgv_CellFormatting;
        }
        private static Button MakeButton(string text, Color color, int width)
        {
            var b = new Button { Text = text, Width = width, Height = 38 };
            UiTheme.StyleButton(b, color);
            return b;
        }

        private static DateTimePicker MakeDate() => new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy"
        };
        private static void AddRow(TableLayoutPanel tbl, string label, Control input)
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

        private static string StatusText(EmployeeStatus st) => st switch
        {
            EmployeeStatus.DangLamViec => "Đang làm việc",
            _ => st.ToString()
        };
        private void LoadRoles()
        {
            try
            {
                cboRole.DisplayMember = "RoleName";
                cboRole.ValueMember = "Id";
                cboRole.DataSource = controller.GetRoles();
            }
            catch (Exception ex)
            {
                ShowError("Không tải được danh sách vai trò", ex);
            }
        }

        private void LoadData(string keyword)
        {
            try
            {
                dgv.DataSource = Search(keyword);
                SetupGrid();
            }
            catch (Exception ex)
            {
                ShowError("Không tải được dữ liệu nhân viên", ex);
            }
        }
        private List<EmployeeDTO> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return controller.findAll(new EmployeeSearchBuilder());

            var result = new Dictionary<int, EmployeeDTO>();
            var builders = new[]
            {
                new EmployeeSearchBuilder { Fullname = keyword },
                new EmployeeSearchBuilder { Employeecode = keyword },
                new EmployeeSearchBuilder { Phone = keyword }
            };
            foreach (var b in builders)
                foreach (var emp in controller.findAll(b))
                    result[emp.Ma] = emp;

            return result.Values.OrderBy(x => x.Ma).ToList();
        }
        private void SetupGrid()
        {
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            foreach (var name in new[] { "Password", "RoleId" })
                if (dgv.Columns[name] != null) dgv.Columns[name]!.Visible = false;

            SetHeader("Ma", "Mã");
            SetHeader("Employeecode", "Mã NV");
            SetHeader("Fullname", "Họ tên");
            SetHeader("Dateofbirth", "Ngày sinh");
            SetHeader("Gender", "Giới tính");
            SetHeader("Address", "Địa chỉ");
            SetHeader("Phone", "Điện thoại");
            SetHeader("Email", "Email");
            SetHeader("RoleName", "Vai trò");
            SetHeader("HireDate", "Ngày vào làm");
            SetHeader("Status", "Trạng thái");

            if (dgv.Columns["Dateofbirth"] != null) dgv.Columns["Dateofbirth"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgv.Columns["HireDate"] != null) dgv.Columns["HireDate"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgv.Columns["Ma"] != null) dgv.Columns["Ma"]!.FillWeight = 30;
        }
        private void SetHeader(string col, string text)
        {
            var c = dgv.Columns[col];
            if (c != null) c.HeaderText = text;
        }
        private void Dgv_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value is EmployeeStatus st && dgv.Columns[e.ColumnIndex].Name == "Status")
            {
                e.Value = StatusText(st);
                e.FormattingApplied = true;
            }
        }
        private void FillFormFromGrid()
        {
            if (dgv.SelectedRows.Count == 0) return;
            if (dgv.SelectedRows[0].DataBoundItem is not EmployeeDTO emp) return;

            _selectedId = emp.Ma;
            txtCode.Text = emp.Employeecode;
            txtCode.ReadOnly = true;                     
            txtName.Text = emp.Fullname;
            dtpBirth.Value = emp.Dateofbirth ?? DateTime.Today.AddYears(-20);
            cboGender.SelectedItem = emp.Gender;
            txtAddress.Text = emp.Address;
            txtPhone.Text = emp.Phone;
            txtEmail.Text = emp.Email;
            txtPassword.Clear();
            cboRole.SelectedValue = emp.RoleId;
            dtpHire.Value = emp.HireDate ?? DateTime.Today;
            cboStatus.SelectedItem = emp.Status;
        }

        private void ClearForm()
        {
            dgv.ClearSelection();
            _selectedId = 0;
            txtCode.ReadOnly = false;
            txtCode.Clear();
            txtName.Clear();
            dtpBirth.Value = DateTime.Today.AddYears(-20);
            cboGender.SelectedIndex = 0;
            txtAddress.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            if (cboRole.Items.Count > 0) cboRole.SelectedIndex = 0;
            dtpHire.Value = DateTime.Today;
            cboStatus.SelectedItem = EmployeeStatus.DangLamViec;
            txtName.Focus();
        }

        private EmployeeDTO ReadForm()
        {
            string code = txtCode.Text.Trim();
            if (code == "") code = "NV" + new Random().Next(100000, 999999);

            var name = txtName.Text.Trim();
            var phone = txtPhone.Text.Trim();
            var email = txtEmail.Text.Trim();

            if (name.Length == 0)
            {
                txtName.Focus();
                throw new Exception("Vui lòng nhập tên nhân viên.");
            }
            if (!Regex.IsMatch(phone, @"^\d{10}$"))
            {
                txtPhone.Focus();
                throw new Exception("Số điện thoại phải gồm đúng 10 chữ số.");
            }
            if (email.Length > 0 && !Regex.IsMatch(email, @"^[\w.+-]+@[\w-]+(\.[\w-]+)+$"))
            {
                txtEmail.Focus();
                throw new Exception("Email không hợp lệ.");
            }

            return new EmployeeDTO
            {
                Employeecode = code,
                Fullname = name,
                Dateofbirth = dtpBirth.Value.Date,
                Gender = cboGender.SelectedItem is Gender g ? g : Gender.Nam,
                Address = txtAddress.Text.Trim(),
                Phone = phone,
                Email = email,
                Password = txtPassword.Text,
                RoleId = cboRole.SelectedValue is int r ? r : 0,
                HireDate = dtpHire.Value.Date,
                Status = cboStatus.SelectedItem is EmployeeStatus s ? s : EmployeeStatus.DangLamViec
            };
        }
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                var dto = ReadForm();
                dto.Ma = 0;
                controller.Add(dto);
                Info("Thêm nhân viên thành công!");
                ReloadData();
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi thêm", ex);
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                Info("Hãy chọn một nhân viên trong danh sách để sửa.");
                return;
            }
            try
            {
                var dto = ReadForm();
                dto.Ma = _selectedId;
                controller.Update(dto);
                Info("Cập nhật thành công!");
                ReloadData();
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi sửa", ex);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                Info("Hãy chọn một nhân viên trong danh sách để xóa.");
                return;
            }
            var ask = MessageBox.Show($"Bạn có chắc muốn xóa nhân viên \"{txtName.Text}\"?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ask != DialogResult.Yes) return;

            try
            {
                controller.Delete(_selectedId);
                Info("Đã xóa nhân viên.");
                ReloadData();
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.Message ?? ex.Message;
                if (msg.Contains("foreign key", StringComparison.OrdinalIgnoreCase)
                    || msg.Contains("parent row", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Không thể xóa vì nhân viên này đã có dữ liệu liên quan (ví dụ phiếu mượn).\n" +
                                    "Bạn có thể đặt trạng thái \"Ngừng làm việc\" thay vì xóa.",
                                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    ShowError("Lỗi khi xóa", ex);
                }
            }
        }
        private static void Info(string msg) =>
            MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void ShowError(string title, Exception ex) =>
            MessageBox.Show(title + ":\n" + (ex.InnerException?.Message ?? ex.Message), "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}