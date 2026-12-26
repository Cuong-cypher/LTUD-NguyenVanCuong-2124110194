using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private readonly HttpClient _httpClient;
        private const string BaseApiUrl = "https://localhost:7088/api";

        public FormProductManagement()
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
            pnlFormCard.Paint += Card_Paint;
            pnlTableCard.Paint += Card_Paint;

            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 118, 110);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvProducts.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgvProducts.DefaultCellStyle.BackColor = Color.White;
            dgvProducts.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvProducts.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241);
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvProducts.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private static void Card_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }

        private async void FormProductManagement_Load(object sender, EventArgs e)
        {
            ApplyRolePermissions();
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            bool isCashier = string.Equals(SessionManager.CurrentRole, "Cashier", StringComparison.OrdinalIgnoreCase);

            if (isCashier)
            {
                btnAdd.Visible = false;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;

                txtBarcode.ReadOnly = true;
                txtProductName.ReadOnly = true;
                txtPrice.ReadOnly = true;
                txtStockQuantity.ReadOnly = true;
                cboCategory.Enabled = false;

                lblRoleInfo.Text = "Quyền: Chỉ xem";
                lblRoleInfo.BackColor = Color.FromArgb(241, 245, 249);
                lblRoleInfo.ForeColor = Color.FromArgb(71, 85, 105);
            }
            else if (!isAdmin)
            {
                btnDelete.Enabled = false;
                btnDelete.BackColor = Color.FromArgb(148, 163, 184);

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
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseApiUrl}/categories");
                if (response.IsSuccessStatusCode)
                {
                    var categories = await response.Content.ReadFromJsonAsync<List<CategoryItemDto>>() ?? new();
                    cboCategory.DataSource = categories;
                    cboCategory.DisplayMember = "CategoryName";
                    cboCategory.ValueMember = "CategoryId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseApiUrl}/products");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Lỗi tải danh sách sản phẩm ({(int)response.StatusCode})", "Thông báo");
                    return;
                }

                var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>() ?? new();
                BindGrid(products, $"Tổng cộng: {products.Count} sản phẩm");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindGrid(List<ProductDto> products, string countText)
        {
            dgvProducts.DataSource = products.Select(p => new
            {
                p.ProductId,
                p.Barcode,
                p.ProductName,
                p.Price,
                p.StockQuantity,
                p.CategoryId,
                CategoryName = p.Category?.CategoryName ?? ""
            }).ToList();

            if (dgvProducts.Columns["ProductId"] != null)
            {
                dgvProducts.Columns["ProductId"]!.HeaderText = "Mã SP";
                dgvProducts.Columns["ProductId"]!.FillWeight = 10;
            }
            if (dgvProducts.Columns["Barcode"] != null)
            {
                dgvProducts.Columns["Barcode"]!.HeaderText = "Mã vạch";
                dgvProducts.Columns["Barcode"]!.FillWeight = 18;
            }
            if (dgvProducts.Columns["ProductName"] != null)
            {
                dgvProducts.Columns["ProductName"]!.HeaderText = "Tên sản phẩm";
                dgvProducts.Columns["ProductName"]!.FillWeight = 30;
            }
            if (dgvProducts.Columns["Price"] != null)
            {
                dgvProducts.Columns["Price"]!.HeaderText = "Giá bán";
                dgvProducts.Columns["Price"]!.DefaultCellStyle.Format = "N0";
                dgvProducts.Columns["Price"]!.FillWeight = 14;
            }
            if (dgvProducts.Columns["StockQuantity"] != null)
            {
                dgvProducts.Columns["StockQuantity"]!.HeaderText = "Tồn kho";
                dgvProducts.Columns["StockQuantity"]!.FillWeight = 10;
            }
            if (dgvProducts.Columns["CategoryId"] != null)
            {
                dgvProducts.Columns["CategoryId"]!.Visible = false;
            }
            if (dgvProducts.Columns["CategoryName"] != null)
            {
                dgvProducts.Columns["CategoryName"]!.HeaderText = "Danh mục";
                dgvProducts.Columns["CategoryName"]!.FillWeight = 18;
            }

            lblCount.Text = countText;
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["ProductId"].Value?.ToString() ?? "";
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? "";
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
            txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";
            txtStockQuantity.Text = row.Cells["StockQuantity"].Value?.ToString() ?? "";

            if (row.Cells["CategoryId"].Value != null)
            {
                cboCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryId"].Value);
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            ClearInputs();
            await LoadProductsAsync();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryBuildProductPayload(out var payload)) return;

            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{BaseApiUrl}/products", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    await LoadProductsAsync();
                }
                else
                {
                    var msg = await ExtractErrorMessageAsync(response);
                    MessageBox.Show(msg, "Không thể thêm sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Thông báo");
                return;
            }

            if (!TryBuildProductPayload(out var payload)) return;
            payload.ProductId = id;

            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{BaseApiUrl}/products/{id}", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    await LoadProductsAsync();
                }
                else
                {
                    var msg = await ExtractErrorMessageAsync(response);
                    MessageBox.Show(msg, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var response = await _httpClient.DeleteAsync($"{BaseApiUrl}/products/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    await LoadProductsAsync();
                }
                else
                {
                    var msg = await ExtractErrorMessageAsync(response);
                    MessageBox.Show(msg, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            var keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadProductsAsync();
                return;
            }

            try
            {
                var response = await _httpClient.GetAsync($"{BaseApiUrl}/products/search?keyword={Uri.EscapeDataString(keyword)}");
                if (response.IsSuccessStatusCode)
                {
                    var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>() ?? new();
                    BindGrid(products, $"Tìm thấy: {products.Count} sản phẩm");
                }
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

        private bool TryBuildProductPayload(out ProductDto payload)
        {
            payload = new ProductDto();

            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mã vạch và tên sản phẩm!", "Thiếu thông tin");
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Giá bán không hợp lệ!", "Sai định dạng");
                return false;
            }

            if (!int.TryParse(txtStockQuantity.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Số lượng tồn kho không hợp lệ!", "Sai định dạng");
                return false;
            }

            if (cboCategory.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục sản phẩm!", "Thiếu thông tin");
                return false;
            }

            payload = new ProductDto
            {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = price,
                StockQuantity = stock,
                CategoryId = Convert.ToInt32(cboCategory.SelectedValue)
            };
            return true;
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            txtPrice.Clear();
            txtStockQuantity.Clear();
            txtKeyword.Clear();
        }

        private static async Task<string> ExtractErrorMessageAsync(HttpResponseMessage response)
        {
            var raw = await response.Content.ReadAsStringAsync();
            try
            {
                using var doc = JsonDocument.Parse(raw);
                if (doc.RootElement.TryGetProperty("message", out var msgProp))
                {
                    return msgProp.GetString() ?? "Thao tác thất bại!";
                }
            }
            catch { }
            return $"Thao tác thất bại (HTTP {(int)response.StatusCode})!";
        }

        private class ProductDto
        {
            public int ProductId { get; set; }
            public string Barcode { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int StockQuantity { get; set; }
            public int CategoryId { get; set; }
            public CategoryItemDto? Category { get; set; }
        }

        private class CategoryItemDto
        {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = string.Empty;
        }
    }
}
