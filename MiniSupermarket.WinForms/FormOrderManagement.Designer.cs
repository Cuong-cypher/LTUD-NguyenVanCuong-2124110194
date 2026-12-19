namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl = new TabControl();
            tabPos = new TabPage();
            tabHistory = new TabPage();

            // POS controls
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            btnAddByBarcode = new Button();
            lblProduct = new Label();
            cboProduct = new ComboBox();
            lblQty = new Label();
            numQuantity = new NumericUpDown();
            btnAddToCart = new Button();
            dgvCart = new DataGridView();
            btnRemoveItem = new Button();
            btnClearCart = new Button();
            grpCheckout = new GroupBox();
            lblCustomer = new Label();
            cboCustomer = new ComboBox();
            lblCashier = new Label();
            lblTotalItems = new Label();
            lblFinalAmount = new Label();
            btnCheckout = new Button();

            // History controls
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            lblFilterCashier = new Label();
            txtFilterCashier = new TextBox();
            lblFilterCustomer = new Label();
            cboFilterCustomer = new ComboBox();
            btnFilterOrders = new Button();
            btnPrintSelected = new Button();
            dgvOrders = new DataGridView();
            lblDetailHeader = new Label();
            dgvOrderDetails = new DataGridView();

            tabControl.SuspendLayout();
            tabPos.SuspendLayout();
            tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            grpCheckout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();

            // tabControl
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 10F);
            tabControl.Controls.Add(tabPos);
            tabControl.Controls.Add(tabHistory);

            // tabPos
            tabPos.BackColor = Color.White;
            tabPos.Text = "Bán hàng tại quầy (POS)";
            tabPos.Padding = new Padding(10);

            lblBarcode.Location = new Point(15, 16);
            lblBarcode.Size = new Size(135, 22);
            lblBarcode.Text = "Quét / Nhập Barcode:";

            txtBarcode.Location = new Point(155, 13);
            txtBarcode.PlaceholderText = "Nhập mã vạch rồi nhấn Enter...";
            txtBarcode.Size = new Size(260, 27);
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            btnAddByBarcode.BackColor = Color.FromArgb(0, 128, 128);
            btnAddByBarcode.FlatAppearance.BorderSize = 0;
            btnAddByBarcode.FlatStyle = FlatStyle.Flat;
            btnAddByBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddByBarcode.ForeColor = Color.White;
            btnAddByBarcode.Location = new Point(425, 12);
            btnAddByBarcode.Size = new Size(110, 29);
            btnAddByBarcode.Text = "Tìm & Thêm";
            btnAddByBarcode.Click += btnAddByBarcode_Click;

            lblProduct.Location = new Point(15, 53);
            lblProduct.Size = new Size(135, 22);
            lblProduct.Text = "Hoặc chọn sản phẩm:";

            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduct.Location = new Point(155, 50);
            cboProduct.Size = new Size(260, 25);

            lblQty.Location = new Point(425, 53);
            lblQty.Size = new Size(30, 22);
            lblQty.Text = "SL:";

            numQuantity.Location = new Point(458, 50);
            numQuantity.Maximum = 1000;
            numQuantity.Minimum = 1;
            numQuantity.Size = new Size(65, 27);
            numQuantity.Value = 1;

            btnAddToCart.BackColor = Color.FromArgb(0, 110, 190);
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.FlatStyle = FlatStyle.Flat;
            btnAddToCart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Location = new Point(532, 49);
            btnAddToCart.Size = new Size(125, 29);
            btnAddToCart.Text = "+ Thêm vào giỏ";
            btnAddToCart.Click += btnAddToCart_Click;

            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.Location = new Point(15, 92);
            dgvCart.MultiSelect = false;
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(642, 390);

            btnRemoveItem.BackColor = Color.FromArgb(200, 70, 50);
            btnRemoveItem.FlatAppearance.BorderSize = 0;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.Location = new Point(15, 492);
            btnRemoveItem.Size = new Size(140, 34);
            btnRemoveItem.Text = "Xóa dòng chọn";
            btnRemoveItem.Click += btnRemoveItem_Click;

            btnClearCart.BackColor = Color.DimGray;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(165, 492);
            btnClearCart.Size = new Size(130, 34);
            btnClearCart.Text = "Xóa toàn giỏ";
            btnClearCart.Click += btnClearCart_Click;

            grpCheckout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpCheckout.Location = new Point(675, 12);
            grpCheckout.Size = new Size(340, 514);
            grpCheckout.Text = "Thanh toán hóa đơn";

            lblCustomer.Font = new Font("Segoe UI", 9.5F);
            lblCustomer.Location = new Point(15, 38);
            lblCustomer.Size = new Size(310, 22);
            lblCustomer.Text = "Khách hàng:";

            cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCustomer.Font = new Font("Segoe UI", 10F);
            cboCustomer.Location = new Point(15, 64);
            cboCustomer.Size = new Size(310, 25);

            lblCashier.Font = new Font("Segoe UI", 10F);
            lblCashier.Location = new Point(15, 115);
            lblCashier.Size = new Size(310, 25);
            lblCashier.Text = "Thu ngân: -";

            lblTotalItems.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalItems.Location = new Point(15, 155);
            lblTotalItems.Size = new Size(310, 28);
            lblTotalItems.Text = "Tổng số lượng: 0";

            lblFinalAmount.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblFinalAmount.ForeColor = Color.FromArgb(200, 50, 50);
            lblFinalAmount.Location = new Point(15, 198);
            lblFinalAmount.Size = new Size(310, 40);
            lblFinalAmount.Text = "Tổng tiền: 0 đ";

            btnCheckout.BackColor = Color.FromArgb(0, 128, 128);
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(15, 265);
            btnCheckout.Size = new Size(310, 52);
            btnCheckout.Text = "THANH TOÁN & IN HÓA ĐƠN";
            btnCheckout.Click += btnCheckout_Click;

            grpCheckout.Controls.Add(lblCustomer);
            grpCheckout.Controls.Add(cboCustomer);
            grpCheckout.Controls.Add(lblCashier);
            grpCheckout.Controls.Add(lblTotalItems);
            grpCheckout.Controls.Add(lblFinalAmount);
            grpCheckout.Controls.Add(btnCheckout);

            tabPos.Controls.Add(lblBarcode);
            tabPos.Controls.Add(txtBarcode);
            tabPos.Controls.Add(btnAddByBarcode);
            tabPos.Controls.Add(lblProduct);
            tabPos.Controls.Add(cboProduct);
            tabPos.Controls.Add(lblQty);
            tabPos.Controls.Add(numQuantity);
            tabPos.Controls.Add(btnAddToCart);
            tabPos.Controls.Add(dgvCart);
            tabPos.Controls.Add(btnRemoveItem);
            tabPos.Controls.Add(btnClearCart);
            tabPos.Controls.Add(grpCheckout);

            // tabHistory
            tabHistory.BackColor = Color.White;
            tabHistory.Text = "Danh sách & Chi tiết hóa đơn";
            tabHistory.Padding = new Padding(10);

            lblFrom.Location = new Point(15, 16);
            lblFrom.Size = new Size(65, 22);
            lblFrom.Text = "Từ ngày:";

            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(82, 13);
            dtpFrom.Size = new Size(115, 27);

            lblTo.Location = new Point(205, 16);
            lblTo.Size = new Size(70, 22);
            lblTo.Text = "Đến ngày:";

            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(278, 13);
            dtpTo.Size = new Size(115, 27);

            lblFilterCashier.Location = new Point(402, 16);
            lblFilterCashier.Size = new Size(68, 22);
            lblFilterCashier.Text = "Thu ngân:";

            txtFilterCashier.Location = new Point(472, 13);
            txtFilterCashier.PlaceholderText = "Username...";
            txtFilterCashier.Size = new Size(110, 27);

            lblFilterCustomer.Location = new Point(590, 16);
            lblFilterCustomer.Size = new Size(50, 22);
            lblFilterCustomer.Text = "Khách:";

            cboFilterCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCustomer.Location = new Point(642, 13);
            cboFilterCustomer.Size = new Size(155, 25);

            btnFilterOrders.BackColor = Color.FromArgb(0, 128, 128);
            btnFilterOrders.FlatAppearance.BorderSize = 0;
            btnFilterOrders.FlatStyle = FlatStyle.Flat;
            btnFilterOrders.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnFilterOrders.ForeColor = Color.White;
            btnFilterOrders.Location = new Point(808, 12);
            btnFilterOrders.Size = new Size(95, 29);
            btnFilterOrders.Text = "Lọc / Tải";
            btnFilterOrders.Click += btnFilterOrders_Click;

            btnPrintSelected.BackColor = Color.FromArgb(0, 110, 190);
            btnPrintSelected.FlatAppearance.BorderSize = 0;
            btnPrintSelected.FlatStyle = FlatStyle.Flat;
            btnPrintSelected.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPrintSelected.ForeColor = Color.White;
            btnPrintSelected.Location = new Point(912, 12);
            btnPrintSelected.Size = new Size(105, 29);
            btnPrintSelected.Text = "Xem / In HĐ";
            btnPrintSelected.Click += btnPrintSelected_Click;

            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.Location = new Point(15, 52);
            dgvOrders.MultiSelect = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(1002, 235);
            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;

            lblDetailHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDetailHeader.ForeColor = Color.FromArgb(0, 128, 128);
            lblDetailHeader.Location = new Point(15, 296);
            lblDetailHeader.Size = new Size(1002, 24);
            lblDetailHeader.Text = "Chi tiết sản phẩm trong hóa đơn:";

            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.AllowUserToDeleteRows = false;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.BackgroundColor = Color.White;
            dgvOrderDetails.Location = new Point(15, 324);
            dgvOrderDetails.MultiSelect = false;
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.RowHeadersVisible = false;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.Size = new Size(1002, 200);

            tabHistory.Controls.Add(lblFrom);
            tabHistory.Controls.Add(dtpFrom);
            tabHistory.Controls.Add(lblTo);
            tabHistory.Controls.Add(dtpTo);
            tabHistory.Controls.Add(lblFilterCashier);
            tabHistory.Controls.Add(txtFilterCashier);
            tabHistory.Controls.Add(lblFilterCustomer);
            tabHistory.Controls.Add(cboFilterCustomer);
            tabHistory.Controls.Add(btnFilterOrders);
            tabHistory.Controls.Add(btnPrintSelected);
            tabHistory.Controls.Add(dgvOrders);
            tabHistory.Controls.Add(lblDetailHeader);
            tabHistory.Controls.Add(dgvOrderDetails);

            // FormOrderManagement
            BackColor = Color.White;
            ClientSize = new Size(1040, 575);
            Controls.Add(tabControl);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormOrderManagement";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bán hàng & Quản lý Hóa đơn";
            Load += FormOrderManagement_Load;

            tabControl.ResumeLayout(false);
            tabPos.ResumeLayout(false);
            tabPos.PerformLayout();
            tabHistory.ResumeLayout(false);
            tabHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            grpCheckout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }

        private TabControl tabControl;
        private TabPage tabPos;
        private TabPage tabHistory;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Button btnAddByBarcode;
        private Label lblProduct;
        private ComboBox cboProduct;
        private Label lblQty;
        private NumericUpDown numQuantity;
        private Button btnAddToCart;
        private DataGridView dgvCart;
        private Button btnRemoveItem;
        private Button btnClearCart;
        private GroupBox grpCheckout;
        private Label lblCustomer;
        private ComboBox cboCustomer;
        private Label lblCashier;
        private Label lblTotalItems;
        private Label lblFinalAmount;
        private Button btnCheckout;

        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Label lblFilterCashier;
        private TextBox txtFilterCashier;
        private Label lblFilterCustomer;
        private ComboBox cboFilterCustomer;
        private Button btnFilterOrders;
        private Button btnPrintSelected;
        private DataGridView dgvOrders;
        private Label lblDetailHeader;
        private DataGridView dgvOrderDetails;
    }
}
