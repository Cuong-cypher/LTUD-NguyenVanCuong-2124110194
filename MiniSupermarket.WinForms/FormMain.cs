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

        // Bấm nút 2 -> Mở Form thứ 2 của bạn
        private void btnForm2_Click(object sender, EventArgs e)
        {
            // Đổi tên FormProductManagement thành tên Form thứ 2 của bạn
            FormCustomerManagement f2 = new FormCustomerManagement();
            f2.ShowDialog();
        }
    }
}
