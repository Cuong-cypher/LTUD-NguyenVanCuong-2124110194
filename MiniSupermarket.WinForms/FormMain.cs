namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        // Bấm nút 1 -> Mở Form Nhóm hàng
        private void btnForm1_Click(object sender, EventArgs e)
        {
            FormCategoryManagement f1 = new FormCategoryManagement();
            f1.ShowDialog();
        }

        // Bấm nút 2 -> Mở Form Khách hàng
        private void btnForm2_Click(object sender, EventArgs e)
        {
            FormCustomerManagement f2 = new FormCustomerManagement();
            f2.ShowDialog();
        }

        // Bấm nút Đăng xuất -> Xóa phiên đăng nhập và quay về FormLogin
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            SessionManager.JwtToken = string.Empty;
            SessionManager.CurrentRole = string.Empty;

            FormLogin loginForm = new FormLogin();
            this.Hide();
            loginForm.ShowDialog();
            this.Close();
        }
    }
}