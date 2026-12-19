using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7088/api/")
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        public FormCustomerManagement()
        {
            InitializeComponent();
            ApplyThemeStyling();
            txtKeyword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnSearch_Click(s!, EventArgs.Empty);
                }
            };
        }

        private void ApplyThemeStyling()
        {
            pnlSearchCard.Paint += Card_Paint;
            pnlFormCard.Paint += Card_Paint;
            pnlTableCard.Paint += Card_Paint;

            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 118, 110);
            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvCustomers.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgvCustomers.DefaultCellStyle.BackColor = Color.White;
            dgvCustomers.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvCustomers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvCustomers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241);
            dgvCustomers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvCustomers.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private static void Card_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }

        private void FormatGridColumns()
        {
            if (dgvCustomers.Columns["CustomerId"] != null)
            {
                dgvCustomers.Columns["CustomerId"].HeaderText = "Mã KH";
                dgvCustomers.Columns["CustomerId"].FillWeight = 10;
            }
            if (dgvCustomers.Columns["CustomerName"] != null)
            {
                dgvCustomers.Columns["CustomerName"].HeaderText = "Tên khách hàng";
                dgvCustomers.Columns["CustomerName"].FillWeight = 24;
            }
            if (dgvCustomers.Columns["PhoneNumber"] != null)
            {
                dgvCustomers.Columns["PhoneNumber"].HeaderText = "Số điện thoại";
                dgvCustomers.Columns["PhoneNumber"].FillWeight = 16;
            }
            if (dgvCustomers.Columns["Address"] != null)
            {
                dgvCustomers.Columns["Address"].HeaderText = "Địa chỉ";
                dgvCustomers.Columns["Address"].FillWeight = 26;
            }
            if (dgvCustomers.Columns["RewardPoints"] != null)
            {
                dgvCustomers.Columns["RewardPoints"].HeaderText = "Điểm";
                dgvCustomers.Columns["RewardPoints"].FillWeight = 10;
            }
            if (dgvCustomers.Columns["MembershipRank"] != null)
            {
                dgvCustomers.Columns["MembershipRank"].HeaderText = "Hạng TV";
                dgvCustomers.Columns["MembershipRank"].FillWeight = 14;
            }
        }

        // 1. Khi Form mở lên: Phân quyền, chọn mặc định hạng "Chuẩn" và tải dữ liệu
        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            bool isAdmin = string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            if (!isAdmin)
            {
                btnDelete.Enabled = false;
                btnDelete.BackColor = Color.FromArgb(148, 163, 184);
                btnDelete.Text = "Xóa";

                lblRoleInfo.Text = "Xóa: Chỉ Admin";
                lblRoleInfo.BackColor = Color.FromArgb(254, 243, 199);
                lblRoleInfo.ForeColor = Color.FromArgb(180, 83, 9);
            }
            else
            {
                lblRoleInfo.Text = "Quyền: Admin";
                lblRoleInfo.BackColor = Color.FromArgb(204, 251, 241);
                lblRoleInfo.ForeColor = Color.FromArgb(15, 118, 110);
            }

            if (cboMembershipRank.Items.Count > 0)
                cboMembershipRank.SelectedIndex = 0;

            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            await LoadCustomersAsync();
        }

        // Hàm dùng chung: Gọi API lấy danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers") ?? new List<CustomerDto>();
                dgvCustomers.DataSource = null;
                dgvCustomers.DataSource = customers;
                FormatGridColumns();
                lblCount.Text = $"Tổng cộng: {customers.Count} khách hàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Tải lại
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            txtKeyword.Text = string.Empty;
            await LoadCustomersAsync();
            ClearInputs();
        }

        // 2. Click vào một dòng trên bảng: Đổ dữ liệu lên các ô nhập liệu
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? "";
                txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? "";
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
                txtRewardPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";

                string rank = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
                cboMembershipRank.SelectedItem = rank;
            }
        }

        private bool ValidateCustomerInput(string name, string phone, string pointsText, out int points)
        {
            points = 0;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng và số điện thoại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (phone.Length > 10)
            {
                MessageBox.Show("Số điện thoại quá 10 số!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!phone.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa chữ số!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(pointsText, out points) || points < 0)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên không âm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private static string FormatSimpleError(string errorDetail)
        {
            if (string.IsNullOrWhiteSpace(errorDetail))
                return "Thao tác không thành công!";

            if (errorDetail.Contains("PhoneNumber", StringComparison.OrdinalIgnoreCase)
                || errorDetail.Contains("10", StringComparison.OrdinalIgnoreCase)
                || errorDetail.Contains("phone", StringComparison.OrdinalIgnoreCase))
            {
                return "Số điện thoại không hợp lệ hoặc quá 10 số!";
            }

            if (errorDetail.Contains("trùng", StringComparison.OrdinalIgnoreCase)
                || errorDetail.Contains("exist", StringComparison.OrdinalIgnoreCase)
                || errorDetail.Contains("duplicate", StringComparison.OrdinalIgnoreCase))
            {
                return "Thông tin khách hàng bị trùng!";
            }

            return "Dữ liệu không hợp lệ hoặc bị từ chối!";
        }

        // 3. Nút THÊM MỚI
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtCustomerName.Text.Trim();
            string phone = txtPhoneNumber.Text.Trim();

            if (!ValidateCustomerInput(name, phone, txtRewardPoints.Text, out int points))
                return;

            var newCustomer = new
            {
                CustomerName = name,
                PhoneNumber = phone,
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("customers", newCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string errorDetail = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(FormatSimpleError(errorDetail), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. Nút CẬP NHẬT
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtCustomerName.Text.Trim();
            string phone = txtPhoneNumber.Text.Trim();

            if (!ValidateCustomerInput(name, phone, txtRewardPoints.Text, out int points))
                return;

            int id = int.Parse(txtCustomerId.Text);
            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = name,
                PhoneNumber = phone,
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string errorDetail = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(FormatSimpleError(errorDetail), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5. Nút XÓA
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"customers/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadCustomersAsync();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 6. Nút TÌM KIẾM
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                string encodedKeyword = Uri.EscapeDataString(keyword);
                var result = await client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={encodedKeyword}") ?? new List<CustomerDto>();

                dgvCustomers.DataSource = null;
                dgvCustomers.DataSource = result;
                FormatGridColumns();
                lblCount.Text = $"Tìm thấy: {result.Count} khách hàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearInputs()
        {
            txtCustomerId.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
            txtRewardPoints.Text = "0";
            if (cboMembershipRank.Items.Count > 0)
                cboMembershipRank.SelectedIndex = 0;
        }
    }

    // DTO hứng dữ liệu JSON từ Server
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
