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

        private async void FormProductManagement_Load(object sender, EventArgs e)
        {
            ApplyRolePermissions();
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            if (!isAdmin)
            {
                btnDelete.Enabled = false;
                btnDelete.BackColor = Color.DimGray;
                btnDelete.ForeColor = Color.LightGray;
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
                BindGrid(products);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindGrid(List<ProductDto> products)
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

            if (dgvProducts.Columns["ProductId"] != null) dgvProducts.Columns["ProductId"]!.HeaderText = "Mã SP";
            if (dgvProducts.Columns["Barcode"] != null) dgvProducts.Columns["Barcode"]!.HeaderText = "Mã vạch";
            if (dgvProducts.Columns["ProductName"] != null) dgvProducts.Columns["ProductName"]!.HeaderText = "Tên sản phẩm";
            if (dgvProducts.Columns["Price"] != null) dgvProducts.Columns["Price"]!.HeaderText = "Giá bán";
            if (dgvProducts.Columns["StockQuantity"] != null) dgvProducts.Columns["StockQuantity"]!.HeaderText = "Tồn kho";
            if (dgvProducts.Columns["CategoryId"] != null) dgvProducts.Columns["CategoryId"]!.Visible = false;
            if (dgvProducts.Columns["CategoryName"] != null) dgvProducts.Columns["CategoryName"]!.HeaderText = "Danh mục";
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
                    BindGrid(products);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Quay lại FormMain (đóng form hiện tại)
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