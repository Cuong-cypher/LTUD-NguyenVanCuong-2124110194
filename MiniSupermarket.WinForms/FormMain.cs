using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        // Biến lưu trữ Form con đang được kích hoạt hiển thị
        private Form? _activeForm = null;

        private readonly Color _navNormal = Color.FromArgb(15, 118, 110);
        private readonly Color _navActive = Color.FromArgb(17, 94, 89);

        public FormMain()
        {
            InitializeComponent();
            ApplyThemeDetails();
        }

        private void ApplyThemeDetails()
        {
            pnlLogoIcon.Region = CreateRoundedRegion(pnlLogoIcon.ClientRectangle, 10);
            btnLogout.Region = CreateRoundedRegion(btnLogout.ClientRectangle, 6);
            lblRoleBadge.Region = CreateRoundedRegion(lblRoleBadge.ClientRectangle, 12);
        }

        private static Region CreateRoundedRegion(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return new Region(path);
        }

        private void FormMain_Load(object? sender, EventArgs e)
        {
            string username = string.IsNullOrWhiteSpace(SessionManager.CurrentUsername)
                ? "Người dùng"
                : SessionManager.CurrentUsername;
            string role = string.IsNullOrWhiteSpace(SessionManager.CurrentRole)
                ? ""
                : SessionManager.CurrentRole;

            // 1. Hiển thị thông tin phiên người dùng đăng nhập
            lblUserGreeting.Text = $"Xin chào, {username}";
            lblRoleBadge.Text = string.IsNullOrEmpty(role) ? "N/A" : role;
            lblFooterUser.Text = username;
            lblFooterRole.Text = $"Vai trò: [{role}]";

            // 2. Kích hoạt phân quyền giao diện theo vai trò (Role-Based Access)
            ApplyRolePermissions(role);

            // 3. Mở màn hình mặc định tương ứng với vai trò
            OpenDefaultScreenByRole(role);
        }

        /// <summary>
        /// Phân định quyền truy cập hiển thị theo vai trò người dùng
        /// </summary>
        private void ApplyRolePermissions(string role)
        {
            bool isAdmin = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
            lblRoleBadge.BackColor = isAdmin
                ? Color.FromArgb(204, 251, 241)
                : Color.FromArgb(254, 243, 199);
            lblRoleBadge.ForeColor = isAdmin
                ? Color.FromArgb(15, 118, 110)
                : Color.FromArgb(180, 83, 9);

            switch (role.ToUpper())
            {
                case "ADMIN":
                    // Quản trị viên: Có toàn quyền sử dụng tất cả các nút
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    break;

                case "CASHIER":
                    // Thu ngân: Chỉ truy cập màn hình Bán hàng (POS) và Khách hàng
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;

                case "WAREHOUSE":
                    // Thủ kho: Chỉ quản lý Danh mục nhóm hàng và Sản phẩm tồn kho
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;

                default:
                    // Vai trò không xác định: Khóa toàn bộ
                    MessageBox.Show(
                        "Tài khoản chưa được cấp quyền hạn hợp lệ!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    this.Close();
                    return;
            }

            RearrangeSidebarButtons();
        }

        /// <summary>
        /// Tự dồn các nút đang hiển thị lên gọn gàng ở phía trên Sidebar
        /// </summary>
        private void RearrangeSidebarButtons()
        {
            int y = 20;
            Button[] navOrder = { btnPOS, btnCategory, btnProduct, btnCustomer, btnReports, btnUserManage };

            foreach (var btn in navOrder)
            {
                if (btn.Visible)
                {
                    btn.Location = new Point(0, y);
                    y += btn.Height + 4;
                }
            }
        }

        /// <summary>
        /// Điều hướng ngay vào màn hình đúng chuyên môn của từng vai trò
        /// </summary>
        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.ToUpper())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                    break;
                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                    break;
                case "CASHIER":
                    OpenChildForm(new FormOrderManagement(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                    break;
            }
        }

        /// <summary>
        /// Hàm nhúng động một Form con vào vùng panelMainContent
        /// </summary>
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            // Đóng form con cũ nếu đang mở để giải phóng bộ nhớ
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
            }

            HighlightActiveButton(senderButton);
            _activeForm = childForm;
            childForm.TopLevel = false;                       // Bỏ thuộc tính cửa sổ độc lập cấp cao nhất
            childForm.FormBorderStyle = FormBorderStyle.None; // Bỏ viền và thanh điều khiển Windows
            childForm.Dock = DockStyle.Fill;                  // Tràn toàn bộ vùng panelMainContent

            panelMainContent.Controls.Clear();                // Dọn dẹp màn hình cũ
            panelMainContent.Controls.Add(childForm);         // Thêm form mới vào vùng chứa
            panelMainContent.Tag = childForm;

            lblBreadcrumb.Text = screenTitle;                 // Đồng bộ tên màn hình trên Header
            childForm.BringToFront();
            childForm.Show();
        }

        /// <summary>
        /// Làm nổi bật nút menu bên Sidebar đang được chọn
        /// </summary>
        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelNav.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = _navNormal; // Màu gốc
                }
            }

            activeButton.BackColor = _navActive; // Màu xanh active
            pnlActiveIndicator.Top = activeButton.Top;
            pnlActiveIndicator.Height = activeButton.Height;
            pnlActiveIndicator.Visible = true;
            pnlActiveIndicator.BringToFront();
        }

        private void btnPOS_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormOrderManagement(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        private void btnCategory_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        }

        private void btnProduct_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
        }

        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG THÂN THIẾT", btnCustomer);
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Bạn không có quyền xem dữ liệu tài chính của siêu thị!",
                    "Từ chối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT", btnReports);
        }



        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormUserManagement(), "QUẢN LÝ TÀI KHOẢN NHÂN VIÊN", btnUserManage);
        }

        // Sự kiện Đăng xuất phiên làm việc
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất phiên làm việc?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (_activeForm != null)
                {
                    _activeForm.Close();
                    _activeForm.Dispose();
                    _activeForm = null;
                }

                SessionManager.JwtToken = string.Empty;
                SessionManager.CurrentUsername = string.Empty;
                SessionManager.CurrentRole = string.Empty;
                this.Hide();
                new FormLogin().ShowDialog();
                this.Close();
            }
        }
    }
}
