using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        private readonly HttpClient _httpClient;
        private const string BaseApiUrl = "https://localhost:7088/api";

        public FormQuickReport()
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
            pnlFilterCard.Paint += Card_Paint;
            pnlOrdersCard.Paint += Card_Paint;

            dgvDayOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 118, 110);
            dgvDayOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDayOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvDayOrders.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgvDayOrders.DefaultCellStyle.BackColor = Color.White;
            dgvDayOrders.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvDayOrders.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvDayOrders.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241);
            dgvDayOrders.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvDayOrders.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgvDayOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private static void Card_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            // Bảo vệ lớp thứ 3 ngay bên trong Form
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            dtpReportDate.Value = DateTime.Today;
            await LoadDailyReportAsync();
        }

        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            await LoadDailyReportAsync();
        }

        private async Task LoadDailyReportAsync()
        {
            try
            {
                btnRunReport.Enabled = false;
                lblStatus.Text = "Đang tải báo cáo...";

                string dateStr = dtpReportDate.Value.ToString("yyyy-MM-dd");
                string url = $"{BaseApiUrl}/orders?fromDate={dateStr}&toDate={dateStr}&cashierUsername=&customerId=0&page=1&pageSize=1000";

                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    lblStatus.Text = $"Lỗi HTTP {(int)response.StatusCode}";
                    MessageBox.Show($"Không tải được báo cáo (HTTP {(int)response.StatusCode}).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var paged = await response.Content.ReadFromJsonAsync<PagedOrderResultDto>();
                var orders = paged?.Items ?? new List<OrderReportDto>();

                // KPI 1 & 2
                lblTotalOrders.Text = $"{orders.Count:N0}";
                lblTotalRevenue.Text = $"{orders.Sum(o => o.FinalAmount):N0} đ";

                // Đổ bảng danh sách hóa đơn trong ngày
                dgvDayOrders.DataSource = orders.Select(o => new
                {
                    o.OrderCode,
                    OrderTime = o.OrderDate.ToString("HH:mm:ss"),
                    o.CashierUsername,
                    o.CustomerName,
                    o.TotalItems,
                    o.FinalAmount
                }).ToList();

                if (dgvDayOrders.Columns["OrderCode"] != null) dgvDayOrders.Columns["OrderCode"]!.HeaderText = "Mã hóa đơn";
                if (dgvDayOrders.Columns["OrderTime"] != null) dgvDayOrders.Columns["OrderTime"]!.HeaderText = "Giờ lập";
                if (dgvDayOrders.Columns["CashierUsername"] != null) dgvDayOrders.Columns["CashierUsername"]!.HeaderText = "Thu ngân";
                if (dgvDayOrders.Columns["CustomerName"] != null) dgvDayOrders.Columns["CustomerName"]!.HeaderText = "Khách hàng";
                if (dgvDayOrders.Columns["TotalItems"] != null) dgvDayOrders.Columns["TotalItems"]!.HeaderText = "Tổng SL";
                if (dgvDayOrders.Columns["FinalAmount"] != null)
                {
                    dgvDayOrders.Columns["FinalAmount"]!.HeaderText = "Thành tiền";
                    dgvDayOrders.Columns["FinalAmount"]!.DefaultCellStyle.Format = "N0";
                }

                // KPI 3: Mặt hàng bán chạy nhất (lấy từ Details, nếu list API chưa trả Details thì gọi chi tiết từng đơn)
                var productQuantities = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (var order in orders)
                {
                    var details = order.Details;
                    if (details == null || details.Count == 0)
                    {
                        var detailResp = await _httpClient.GetAsync($"{BaseApiUrl}/orders/{order.OrderId}");
                        if (detailResp.IsSuccessStatusCode)
                        {
                            var fullOrder = await detailResp.Content.ReadFromJsonAsync<OrderReportDto>();
                            details = fullOrder?.Details;
                        }
                    }

                    if (details == null) continue;
                    foreach (var d in details)
                    {
                        string name = string.IsNullOrWhiteSpace(d.ProductName) ? $"SP #{d.ProductId}" : d.ProductName;
                        productQuantities[name] = productQuantities.GetValueOrDefault(name) + d.Quantity;
                    }
                }

                if (productQuantities.Count > 0)
                {
                    var top = productQuantities.OrderByDescending(kv => kv.Value).First();
                    lblBestSeller.Text = $"{top.Key}\n({top.Value} sản phẩm)";
                }
                else
                {
                    lblBestSeller.Text = "Chưa có dữ liệu";
                }

                lblStatus.Text = $"Ngày {dtpReportDate.Value:dd/MM/yyyy} • Cập nhật lúc {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Lỗi kết nối máy chủ";
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRunReport.Enabled = true;
            }
        }

        private sealed class PagedOrderResultDto
        {
            public List<OrderReportDto> Items { get; set; } = new();
        }

        private sealed class OrderReportDto
        {
            public int OrderId { get; set; }
            public string OrderCode { get; set; } = string.Empty;
            public DateTime OrderDate { get; set; }
            public int TotalItems { get; set; }
            public decimal FinalAmount { get; set; }
            public string CashierUsername { get; set; } = string.Empty;
            public string CustomerName { get; set; } = string.Empty;
            public List<OrderDetailReportDto>? Details { get; set; }
        }

        private sealed class OrderDetailReportDto
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public int Quantity { get; set; }
        }
    }
}
