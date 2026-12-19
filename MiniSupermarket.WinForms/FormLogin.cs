using System.Drawing.Drawing2D;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        // Khởi tạo HttpClient trỏ đến địa chỉ của Web API Backend
        private static readonly HttpClient _client = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        })
        {
            BaseAddress = new Uri("https://localhost:7088/api/")
        };

        // Màu viền ô nhập liệu
        private readonly Color _borderNormal = Color.FromArgb(203, 213, 225);
        private readonly Color _borderFocus = Color.FromArgb(15, 118, 110);
        private Panel? _focusedBox;

        // Hỗ trợ kéo thả cửa sổ không viền
        private bool _isDragging;
        private Point _dragStart;

        public FormLogin()
        {
            InitializeComponent();
            ApplyCustomStyling();
            WireUiEvents();
        }

        private void ApplyCustomStyling()
        {
            // Bo góc logo MK
            pnlLogoBadge.Region = CreateRoundedRegion(pnlLogoBadge.ClientRectangle, 22);

            // Bo góc nhẹ cho toàn form
            this.Region = CreateRoundedRegion(this.ClientRectangle, 12);

            // Bo góc nút Đăng nhập
            btnLogin.Region = CreateRoundedRegion(btnLogin.ClientRectangle, 8);
        }

        private void WireUiEvents()
        {
            // Vẽ viền mềm cho 2 ô nhập tài khoản / mật khẩu
            pnlUserBox.Paint += InputBox_Paint;
            pnlPassBox.Paint += InputBox_Paint;

            txtUser.Enter += (s, e) => SetFocusBox(pnlUserBox);
            txtUser.Leave += (s, e) => SetFocusBox(null);
            txtPass.Enter += (s, e) => SetFocusBox(pnlPassBox);
            txtPass.Leave += (s, e) => SetFocusBox(null);

            // Bấm vào vùng padding vẫn focus vào TextBox
            pnlUserBox.Click += (s, e) => txtUser.Focus();
            pnlPassBox.Click += (s, e) => txtPass.Focus();

            // Tự xóa thông báo lỗi khi người dùng gõ lại
            txtUser.TextChanged += (s, e) => lblError.Text = string.Empty;
            txtPass.TextChanged += (s, e) => lblError.Text = string.Empty;

            // Kéo thả cửa sổ khi giữ chuột ở panel trái hoặc vùng trống panel phải
            pnlBrand.MouseDown += Drag_MouseDown;
            pnlBrand.MouseMove += Drag_MouseMove;
            pnlBrand.MouseUp += Drag_MouseUp;
            pnlForm.MouseDown += Drag_MouseDown;
            pnlForm.MouseMove += Drag_MouseMove;
            pnlForm.MouseUp += Drag_MouseUp;

            // Đổi màu chữ nút đóng khi hover
            btnClose.MouseEnter += (s, e) => btnClose.ForeColor = Color.FromArgb(220, 38, 38);
            btnClose.MouseLeave += (s, e) => btnClose.ForeColor = Color.FromArgb(100, 116, 139);
        }

        private void SetFocusBox(Panel? box)
        {
            _focusedBox = box;
            pnlUserBox.Invalidate();
            pnlPassBox.Invalidate();
        }

        private void InputBox_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;
            Color borderColor = (panel == _focusedBox) ? _borderFocus : _borderNormal;
            int thickness = (panel == _focusedBox) ? 2 : 1;

            using var pen = new Pen(borderColor, thickness);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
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

        private void Drag_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _isDragging = true;
            _dragStart = new Point(e.X, e.Y);
        }

        private void Drag_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!_isDragging) return;
            Point currentScreenPos = PointToScreen(e.Location);
            if (sender == pnlForm)
                currentScreenPos.X -= pnlBrand.Width;
            this.Location = new Point(currentScreenPos.X - _dragStart.X, currentScreenPos.Y - _dragStart.Y);
        }

        private void Drag_MouseUp(object? sender, MouseEventArgs e)
        {
            _isDragging = false;
        }

        private void chkShowPass_CheckedChanged(object? sender, EventArgs e)
        {
            txtPass.PasswordChar = chkShowPass.Checked ? '\0' : '●';
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void SetLoadingState(bool isLoading)
        {
            btnLogin.Enabled = !isLoading;
            btnLogin.Text = isLoading ? "ĐANG XÁC THỰC..." : "ĐĂNG NHẬP";
            txtUser.Enabled = !isLoading;
            txtPass.Enabled = !isLoading;
            Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Vui lòng nhập đầy đủ tài khoản và mật khẩu.";
                if (string.IsNullOrEmpty(username)) txtUser.Focus();
                else txtPass.Focus();
                return;
            }

            lblError.Text = string.Empty;
            SetLoadingState(true);

            try
            {
                // Đóng gói dữ liệu gửi lên endpoint POST /api/auth/login
                var loginData = new { Username = username, Password = password };
                var response = await _client.PostAsJsonAsync("auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);

                    SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                    SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                    SessionManager.CurrentUsername = doc.RootElement.TryGetProperty("username", out var uname)
                        ? (uname.GetString() ?? username)
                        : username;

                    FormMain mainForm = new FormMain();
                    this.Hide();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    lblError.Text = "Sai tài khoản hoặc mật khẩu. Vui lòng thử lại.";
                    txtPass.SelectAll();
                    txtPass.Focus();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Không thể kết nối đến máy chủ.";
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                    SetLoadingState(false);
            }
        }
    }
}
