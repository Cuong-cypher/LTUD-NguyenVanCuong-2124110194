using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        private readonly HttpClient _httpClient;
        private const string BaseApiUrl = "https://localhost:7088/api";
        private int _currentPage = 1;
        private int _totalPages = 1;
        private const int PageSize = 10;
        private int _selectedUserId = 0;

        public FormUserManagement()
        {
            InitializeComponent();
            ApplyThemeStyling();

            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnSearch_Click(s!, EventArgs.Empty);
                }
            };

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };
            _httpClient = new HttpClient(handler);

            if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
        }

        private void ApplyThemeStyling()
        {
            pnlSearchCard.Paint += Card_Paint;
            pnlTableCard.Paint += Card_Paint;
            grpDetail.Paint += Card_Paint;

            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 118, 110);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvUsers.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgvUsers.DefaultCellStyle.BackColor = Color.White;
            dgvUsers.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241);
            dgvUsers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvUsers.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private static void Card_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }

        private async void FormUserManagement_Load(object sender, EventArgs e)
        {
            cboFilterRole.Items.AddRange(new object[] { "Tất cả", "Admin", "Cashier", "Warehouse" });
            cboFilterRole.SelectedIndex = 0;

            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;

            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                string keyword = Uri.EscapeDataString(txtSearch.Text.Trim());
                string role = cboFilterRole.SelectedIndex > 0 ? cboFilterRole.SelectedItem?.ToString() ?? "" : "";
                string url = $"{BaseApiUrl}/users?keyword={keyword}&role={role}&page={_currentPage}&pageSize={PageSize}";

                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    var err = await ReadErrorAsync(response);
                    MessageBox.Show($"Không tải được danh sách tài khoản: {err}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var paged = await response.Content.ReadFromJsonAsync<PagedResultClientDto<UserClientDto>>();
                if (paged == null) return;

                _totalPages = Math.Max(1, paged.TotalPages);
                lblPageInfo.Text = $"Trang {paged.Page} / {_totalPages} (Tổng: {paged.TotalCount} tài khoản)";
                btnPrevPage.Enabled = _currentPage > 1;
                btnNextPage.Enabled = _currentPage < _totalPages;

                dgvUsers.DataSource = paged.Items.Select(u => new
                {
                    u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    Status = u.IsActive ? "Hoạt động" : "Đã khóa",
                    u.IsActive,
                    CreatedAt = u.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm")
                }).ToList();

                if (dgvUsers.Columns["UserId"] != null) dgvUsers.Columns["UserId"]!.HeaderText = "Mã";
                if (dgvUsers.Columns["Username"] != null) dgvUsers.Columns["Username"]!.HeaderText = "Tài khoản";
                if (dgvUsers.Columns["FullName"] != null) dgvUsers.Columns["FullName"]!.HeaderText = "Họ tên";
                if (dgvUsers.Columns["Role"] != null) dgvUsers.Columns["Role"]!.HeaderText = "Vai trò";
                if (dgvUsers.Columns["Status"] != null) dgvUsers.Columns["Status"]!.HeaderText = "Trạng thái";
                if (dgvUsers.Columns["IsActive"] != null) dgvUsers.Columns["IsActive"]!.Visible = false;
                if (dgvUsers.Columns["CreatedAt"] != null) dgvUsers.Columns["CreatedAt"]!.HeaderText = "Ngày tạo";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            var row = dgvUsers.CurrentRow;
            if (row.Cells["UserId"].Value == null) return;

            _selectedUserId = Convert.ToInt32(row.Cells["UserId"].Value);
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
            txtUsername.ReadOnly = true;
            txtPassword.Clear();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            string role = row.Cells["Role"].Value?.ToString() ?? "Cashier";
            cboRole.SelectedItem = role;
            bool isActive = Convert.ToBoolean(row.Cells["IsActive"].Value);
            chkIsActive.Checked = isActive;
            btnToggleStatus.Text = isActive ? "Khóa tài khoản" : "Mở khóa";
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập, Mật khẩu và Họ tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var payload = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier",
                IsActive = chkIsActive.Checked
            };

            var response = await _httpClient.PostAsJsonAsync($"{BaseApiUrl}/users", payload);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await LoadUsersAsync();
            }
            else
            {
                MessageBox.Show(await ReadErrorAsync(response), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var payload = new
            {
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier",
                IsActive = chkIsActive.Checked,
                NewPassword = string.IsNullOrWhiteSpace(txtPassword.Text) ? null : txtPassword.Text
            };

            var response = await _httpClient.PutAsJsonAsync($"{BaseApiUrl}/users/{_selectedUserId}", payload);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
            }
            else
            {
                MessageBox.Show(await ReadErrorAsync(response), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnToggleStatus_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool targetActive = !chkIsActive.Checked;
            string actionName = targetActive ? "mở khóa" : "khóa";
            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn {actionName} tài khoản '{txtUsername.Text}' không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var response = await _httpClient.PatchAsJsonAsync($"{BaseApiUrl}/users/{_selectedUserId}/status", new { IsActive = targetActive });
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show($"Đã {actionName} tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
            }
            else
            {
                MessageBox.Show(await ReadErrorAsync(response), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e) => ClearForm();

        private void ClearForm()
        {
            _selectedUserId = 0;
            txtUsername.Clear();
            txtUsername.ReadOnly = false;
            txtPassword.Clear();
            txtFullName.Clear();
            cboRole.SelectedIndex = 1;
            chkIsActive.Checked = true;
            btnToggleStatus.Text = "Khóa / Mở khóa";
            txtUsername.Focus();
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            _currentPage = 1;
            await LoadUsersAsync();
        }

        private async void btnResetFilter_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cboFilterRole.SelectedIndex = 0;
            _currentPage = 1;
            await LoadUsersAsync();
        }

        private async void btnPrevPage_Click(object? sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                await LoadUsersAsync();
            }
        }

        private async void btnNextPage_Click(object? sender, EventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                await LoadUsersAsync();
            }
        }

        private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
        {
            var body = await response.Content.ReadAsStringAsync();
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("message", out var msg))
                {
                    return msg.GetString() ?? body;
                }
            }
            catch { }
            return string.IsNullOrWhiteSpace(body) ? $"HTTP {(int)response.StatusCode}" : body;
        }

        private sealed class PagedResultClientDto<T>
        {
            public List<T> Items { get; set; } = new();
            public int TotalCount { get; set; }
            public int Page { get; set; }
            public int PageSize { get; set; }
            public int TotalPages { get; set; }
        }

        private sealed class UserClientDto
        {
            public int UserId { get; set; }
            public string Username { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public bool IsActive { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }
}
