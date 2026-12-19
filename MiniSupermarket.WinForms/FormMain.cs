namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            bool isAdmin = string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            btnForm5.Enabled = isAdmin;
            if (!isAdmin)
            {
                btnForm5.BackColor = Color.DimGray;
            }
        }

        // Bấm nút 1 -> Mở Form Nhóm hàng
        private void btnForm1_Click(object sender, EventArgs e)
        {
            using var f1 = new FormCategoryManagement();
            f1.ShowDialog();
        }

        // Bấm nút 2 -> Mở Form Khách hàng
        private void btnForm2_Click(object sender, EventArgs e)
        {
            using var f2 = new FormCustomerManagement();
            f2.ShowDialog();
        }

        // Bấm nút 3 -> Mở Form Sản phẩm
        private void btnForm3_Click(object sender, EventArgs e)
        {
            using var f3 = new FormProductManagement();
            f3.ShowDialog();
        }

        // Bấm nút 4 -> Mở Form Bán hàng & Hóa đơn
        private void btnForm4_Click(object sender, EventArgs e)
        {
            using var f4 = new FormOrderManagement();
            f4.ShowDialog();
        }

        // Bấm nút 5 -> Mở Form Quản lý tài khoản (chỉ Admin)
        private void btnForm5_Click(object sender, EventArgs e)
        {
            using var f5 = new FormUserManagement();
            f5.ShowDialog();
        }

        // Bấm nút Đăng xuất -> Xóa phiên đăng nhập và quay về FormLogin
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            SessionManager.JwtToken = string.Empty;
            SessionManager.CurrentUsername = string.Empty;
            SessionManager.CurrentRole = string.Empty;

            FormLogin loginForm = new FormLogin();
            this.Hide();
            loginForm.ShowDialog();
            this.Close();
        }
    }
}