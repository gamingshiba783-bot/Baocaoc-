using Baibaocao.net.Controller;
using Baibaocao.net.Util;
using System.Windows.Forms;

namespace Baibaocao.net
{
    public partial class LoginForm : Form
    {
        private readonly EmployeeController employeeController = new EmployeeController();
        public LoginForm()
        {
            InitializeComponent();
            btnDangNhap.Click += btnDangNhap_Click;
            chkHienMatKhau.CheckedChanged += (s, e) => txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }
        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            try
            {
                var user = employeeController.Login(txtTenDangNhap.Text, txtMatKhau.Text);
                Session.CurrentUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }
    }
}
