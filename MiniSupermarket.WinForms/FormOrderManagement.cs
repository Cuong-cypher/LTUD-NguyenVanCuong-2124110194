using System.Drawing.Printing;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderManagement : Form
    {
        private readonly HttpClient _httpClient;
        private const string BaseApiUrl = "https://localhost:7088/api";

        private List<ProductItemDto> _products = new();
        private List<CustomerItemDto> _customers = new();
        private readonly List<CartItemDto> _cart = new();
        private OrderClientDto? _currentOrderForPrint;

        public FormOrderManagement()
        {
            InitializeComponent();
            ApplyThemeStyling();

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
            // Viền mảnh cho tất cả card trắng
            pnlPosInputCard.Paint += Card_Paint;
            pnlCartCard.Paint += Card_Paint;
            grpCheckout.Paint += Card_Paint;
            pnlFilterCard.Paint += Card_Paint;
            pnlOrdersCard.Paint += Card_Paint;
            pnlDetailCard.Paint += Card_Paint;

            // Đồng bộ style DataGridView cho cả 3 bảng
            StyleDataGridView(dgvCart);
            StyleDataGridView(dgvOrders);
            StyleDataGridView(dgvOrderDetails);
        }

        private static void Card_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }

        private static void StyleDataGridView(DataGridView dgv)
        {
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 118, 110);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private async void FormOrderManagement_Load(object? sender, EventArgs e)
        {
            lblCashier.Text = $"Thu ngân: {SessionManager.CurrentUsername} ({SessionManager.CurrentRole})";
            dtpFrom.Value = new DateTime(2026, 12, 1);
            dtpTo.Value = DateTime.Today.AddDays(1);

            await LoadProductsAsync();
            await LoadCustomersAsync();
            await LoadOrdersAsync();
            RefreshCartGrid();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseApiUrl}/products");
                if (!response.IsSuccessStatusCode) return;

                _products = await response.Content.ReadFromJsonAsync<List<ProductItemDto>>() ?? new();
                cboProduct.DataSource = _products.Select(p => new
                {
                    p.ProductId,
                    Display = $"{p.ProductName} ({p.Price:N0}đ | Tồn: {p.StockQuantity})"
                }).ToList();
                cboProduct.DisplayMember = "Display";
                cboProduct.ValueMember = "ProductId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadCustomersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseApiUrl}/customers");
                if (!response.IsSuccessStatusCode) return;

                _customers = await response.Content.ReadFromJsonAsync<List<CustomerItemDto>>() ?? new();
                var posList = _customers.Select(c => new
                {
                    c.CustomerId,
                    Display = $"{c.CustomerName} - {c.PhoneNumber} ({c.MembershipRank})"
                }).ToList();

                cboCustomer.DataSource = posList;
                cboCustomer.DisplayMember = "Display";
                cboCustomer.ValueMember = "CustomerId";

                // Mặc định chọn Khách lẻ nếu có
                var walkIn = _customers.FirstOrDefault(c => c.CustomerName.Contains("Khách lẻ", StringComparison.OrdinalIgnoreCase) || c.PhoneNumber == "0000000000");
                if (walkIn != null)
                {
                    cboCustomer.SelectedValue = walkIn.CustomerId;
                }

                var filterList = new List<object> { new { CustomerId = 0, Display = "Tất cả khách hàng" } };
                filterList.AddRange(posList);
                cboFilterCustomer.DataSource = filterList;
                cboFilterCustomer.DisplayMember = "Display";
                cboFilterCustomer.ValueMember = "CustomerId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AddProductByBarcode();
            }
        }

        private void btnAddByBarcode_Click(object? sender, EventArgs e) => AddProductByBarcode();

        private void AddProductByBarcode()
        {
            string barcode = txtBarcode.Text.Trim();
            if (string.IsNullOrWhiteSpace(barcode))
            {
                MessageBox.Show("Vui lòng nhập hoặc quét mã vạch!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var product = _products.FirstOrDefault(p => p.Barcode.Equals(barcode, StringComparison.OrdinalIgnoreCase));
            if (product == null)
            {
                MessageBox.Show($"Không tìm thấy sản phẩm có mã vạch '{barcode}'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddToCart(product, (int)numQuantity.Value);
            txtBarcode.Clear();
            txtBarcode.Focus();
        }

        private void btnAddToCart_Click(object? sender, EventArgs e)
        {
            if (cboProduct.SelectedValue == null) return;
            int productId = Convert.ToInt32(cboProduct.SelectedValue);
            var product = _products.FirstOrDefault(p => p.ProductId == productId);
            if (product == null) return;

            AddToCart(product, (int)numQuantity.Value);
        }

        private void AddToCart(ProductItemDto product, int quantity)
        {
            if (quantity <= 0) return;

            var existing = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
            int newQty = (existing?.Quantity ?? 0) + quantity;
            if (newQty > product.StockQuantity)
            {
                MessageBox.Show($"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!", "Không đủ hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
            {
                existing.Quantity = newQty;
            }
            else
            {
                _cart.Add(new CartItemDto
                {
                    ProductId = product.ProductId,
                    Barcode = product.Barcode,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    Quantity = quantity
                });
            }

            RefreshCartGrid();
        }

        private void RefreshCartGrid()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.Select(c => new
            {
                c.ProductId,
                c.Barcode,
                c.ProductName,
                UnitPrice = c.UnitPrice.ToString("N0"),
                c.Quantity,
                LineTotal = c.LineTotal.ToString("N0")
            }).ToList();

            if (dgvCart.Columns["ProductId"] != null) dgvCart.Columns["ProductId"]!.Visible = false;
            if (dgvCart.Columns["Barcode"] != null) dgvCart.Columns["Barcode"]!.HeaderText = "Mã vạch";
            if (dgvCart.Columns["ProductName"] != null) dgvCart.Columns["ProductName"]!.HeaderText = "Tên sản phẩm";
            if (dgvCart.Columns["UnitPrice"] != null) dgvCart.Columns["UnitPrice"]!.HeaderText = "Đơn giá";
            if (dgvCart.Columns["Quantity"] != null) dgvCart.Columns["Quantity"]!.HeaderText = "SL";
            if (dgvCart.Columns["LineTotal"] != null) dgvCart.Columns["LineTotal"]!.HeaderText = "Thành tiền";

            int totalItems = _cart.Sum(c => c.Quantity);
            decimal finalAmount = _cart.Sum(c => c.LineTotal);
            lblTotalItems.Text = $"Tổng số lượng: {totalItems}";
            lblFinalAmount.Text = $"{finalAmount:N0} đ";
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null) return;
            int productId = Convert.ToInt32(dgvCart.CurrentRow.Cells["ProductId"].Value);
            var item = _cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                _cart.Remove(item);
                RefreshCartGrid();
            }
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            _cart.Clear();
            RefreshCartGrid();
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboCustomer.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerId = Convert.ToInt32(cboCustomer.SelectedValue);
            var payload = new
            {
                CustomerId = customerId,
                Items = _cart.Select(c => new { c.ProductId, c.Quantity }).ToList()
            };

            try
            {
                btnCheckout.Enabled = false;
                var response = await _httpClient.PostAsJsonAsync($"{BaseApiUrl}/orders", payload);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ReadErrorAsync(response), "Thanh toán thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var createdOrder = await response.Content.ReadFromJsonAsync<OrderClientDto>();
                _cart.Clear();
                RefreshCartGrid();
                await LoadProductsAsync();
                await LoadCustomersAsync();
                await LoadOrdersAsync();

                if (createdOrder != null)
                {
                    MessageBox.Show(
                        $"Thanh toán thành công!\nMã hóa đơn: {createdOrder.OrderCode}\nTổng tiền: {createdOrder.FinalAmount:N0} đ\nĐiểm tích lũy cộng thêm: +{createdOrder.EarnedPoints} điểm",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ShowInvoicePrintPreview(createdOrder);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckout.Enabled = true;
            }
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                string from = dtpFrom.Value.ToString("yyyy-MM-dd");
                string to = dtpTo.Value.ToString("yyyy-MM-dd");
                string cashier = Uri.EscapeDataString(txtFilterCashier.Text.Trim());
                int customerId = cboFilterCustomer.SelectedValue != null ? Convert.ToInt32(cboFilterCustomer.SelectedValue) : 0;

                string url = $"{BaseApiUrl}/orders?fromDate={from}&toDate={to}&cashierUsername={cashier}&customerId={customerId}&page=1&pageSize=50";
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode) return;

                var paged = await response.Content.ReadFromJsonAsync<PagedOrderResultDto>();
                if (paged == null) return;

                dgvOrders.DataSource = paged.Items.Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    OrderDate = o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                    o.CashierUsername,
                    o.CustomerName,
                    o.TotalItems,
                    FinalAmount = o.FinalAmount.ToString("N0") + " đ"
                }).ToList();

                if (dgvOrders.Columns["OrderId"] != null) dgvOrders.Columns["OrderId"]!.Visible = false;
                if (dgvOrders.Columns["OrderCode"] != null) dgvOrders.Columns["OrderCode"]!.HeaderText = "Mã hóa đơn";
                if (dgvOrders.Columns["OrderDate"] != null) dgvOrders.Columns["OrderDate"]!.HeaderText = "Ngày lập";
                if (dgvOrders.Columns["CashierUsername"] != null) dgvOrders.Columns["CashierUsername"]!.HeaderText = "Thu ngân";
                if (dgvOrders.Columns["CustomerName"] != null) dgvOrders.Columns["CustomerName"]!.HeaderText = "Khách hàng";
                if (dgvOrders.Columns["TotalItems"] != null) dgvOrders.Columns["TotalItems"]!.HeaderText = "Tổng SL";
                if (dgvOrders.Columns["FinalAmount"] != null) dgvOrders.Columns["FinalAmount"]!.HeaderText = "Thành tiền";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnFilterOrders_Click(object? sender, EventArgs e) => await LoadOrdersAsync();

        private async void dgvOrders_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null || dgvOrders.CurrentRow.Cells["OrderId"].Value == null) return;
            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value);

            var order = await FetchOrderDetailAsync(orderId);
            if (order == null) return;

            lblDetailHeader.Text = $"Chi tiết hóa đơn {order.OrderCode}  •  Khách: {order.CustomerName}  •  Thu ngân: {order.CashierUsername}";
            dgvOrderDetails.DataSource = order.Details.Select(d => new
            {
                d.Barcode,
                d.ProductName,
                d.Quantity,
                UnitPrice = d.UnitPrice.ToString("N0"),
                LineTotal = d.LineTotal.ToString("N0")
            }).ToList();

            if (dgvOrderDetails.Columns["Barcode"] != null) dgvOrderDetails.Columns["Barcode"]!.HeaderText = "Mã vạch";
            if (dgvOrderDetails.Columns["ProductName"] != null) dgvOrderDetails.Columns["ProductName"]!.HeaderText = "Tên sản phẩm";
            if (dgvOrderDetails.Columns["Quantity"] != null) dgvOrderDetails.Columns["Quantity"]!.HeaderText = "SL";
            if (dgvOrderDetails.Columns["UnitPrice"] != null) dgvOrderDetails.Columns["UnitPrice"]!.HeaderText = "Đơn giá";
            if (dgvOrderDetails.Columns["LineTotal"] != null) dgvOrderDetails.Columns["LineTotal"]!.HeaderText = "Thành tiền";
        }

        private async void btnPrintSelected_Click(object? sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null || dgvOrders.CurrentRow.Cells["OrderId"].Value == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xem/in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value);
            var order = await FetchOrderDetailAsync(orderId);
            if (order != null)
            {
                ShowInvoicePrintPreview(order);
            }
        }

        private async Task<OrderClientDto?> FetchOrderDetailAsync(int orderId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BaseApiUrl}/orders/{orderId}");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<OrderClientDto>();
            }
            catch
            {
                return null;
            }
        }

        private void ShowInvoicePrintPreview(OrderClientDto order)
        {
            _currentOrderForPrint = order;
            using var printDoc = new PrintDocument();
            printDoc.PrintPage += PrintDoc_PrintPage;
            using var preview = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 800,
                Height = 600,
                Text = $"Xem & In hóa đơn - {order.OrderCode}"
            };
            preview.ShowDialog(this);
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (_currentOrderForPrint == null || e.Graphics == null) return;
            var g = e.Graphics;
            using var titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
            using var boldFont = new Font("Segoe UI", 10, FontStyle.Bold);
            using var bodyFont = new Font("Segoe UI", 10);

            float y = 30;
            g.DrawString("TẠP HÓA TIỆN LỢI MINH KHANG", titleFont, Brushes.Black, 40, y);
            y += 32;
            g.DrawString($"HÓA ĐƠN BÁN HÀNG: {_currentOrderForPrint.OrderCode}", boldFont, Brushes.Black, 40, y);
            y += 24;
            g.DrawString($"Ngày lập: {_currentOrderForPrint.OrderDate:dd/MM/yyyy HH:mm:ss}", bodyFont, Brushes.Black, 40, y);
            y += 22;
            g.DrawString($"Thu ngân: {_currentOrderForPrint.CashierUsername}", bodyFont, Brushes.Black, 40, y);
            y += 22;
            g.DrawString($"Khách hàng: {_currentOrderForPrint.CustomerName} ({_currentOrderForPrint.CustomerPhone})", bodyFont, Brushes.Black, 40, y);
            y += 30;

            g.DrawLine(Pens.Black, 40, y, 760, y);
            y += 8;
            g.DrawString("Sản phẩm", boldFont, Brushes.Black, 40, y);
            g.DrawString("SL", boldFont, Brushes.Black, 420, y);
            g.DrawString("Đơn giá", boldFont, Brushes.Black, 490, y);
            g.DrawString("Thành tiền", boldFont, Brushes.Black, 620, y);
            y += 24;
            g.DrawLine(Pens.Black, 40, y, 760, y);
            y += 8;

            foreach (var item in _currentOrderForPrint.Details)
            {
                g.DrawString(item.ProductName, bodyFont, Brushes.Black, 40, y);
                g.DrawString(item.Quantity.ToString(), bodyFont, Brushes.Black, 420, y);
                g.DrawString($"{item.UnitPrice:N0}", bodyFont, Brushes.Black, 490, y);
                g.DrawString($"{item.LineTotal:N0}", bodyFont, Brushes.Black, 620, y);
                y += 22;
            }

            y += 8;
            g.DrawLine(Pens.Black, 40, y, 760, y);
            y += 12;
            g.DrawString($"Tổng số lượng: {_currentOrderForPrint.TotalItems}", boldFont, Brushes.Black, 420, y);
            y += 24;
            g.DrawString($"TỔNG THANH TOÁN: {_currentOrderForPrint.FinalAmount:N0} VNĐ", titleFont, Brushes.Black, 420, y);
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

        private sealed class ProductItemDto
        {
            public int ProductId { get; set; }
            public string Barcode { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int StockQuantity { get; set; }
        }

        private sealed class CustomerItemDto
        {
            public int CustomerId { get; set; }
            public string CustomerName { get; set; } = string.Empty;
            public string PhoneNumber { get; set; } = string.Empty;
            public string MembershipRank { get; set; } = string.Empty;
        }

        private sealed class CartItemDto
        {
            public int ProductId { get; set; }
            public string Barcode { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
            public decimal LineTotal => UnitPrice * Quantity;
        }

        private sealed class PagedOrderResultDto
        {
            public List<OrderClientDto> Items { get; set; } = new();
        }

        private sealed class OrderClientDto
        {
            public int OrderId { get; set; }
            public string OrderCode { get; set; } = string.Empty;
            public DateTime OrderDate { get; set; }
            public int TotalItems { get; set; }
            public decimal FinalAmount { get; set; }
            public string CashierUsername { get; set; } = string.Empty;
            public int CustomerId { get; set; }
            public string CustomerName { get; set; } = string.Empty;
            public string CustomerPhone { get; set; } = string.Empty;
            public int EarnedPoints { get; set; }
            public List<OrderDetailClientDto> Details { get; set; } = new();
        }

        private sealed class OrderDetailClientDto
        {
            public int OrderDetailId { get; set; }
            public int ProductId { get; set; }
            public string Barcode { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal { get; set; }
        }
    }
}
