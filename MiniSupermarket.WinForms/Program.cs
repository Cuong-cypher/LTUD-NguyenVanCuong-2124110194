namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (FormLogin loginForm = new FormLogin())
            {
                // Nếu đăng nhập thành công thì mới mở Form Chính
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new FormMain());
                }
            }
        }
    }
}
