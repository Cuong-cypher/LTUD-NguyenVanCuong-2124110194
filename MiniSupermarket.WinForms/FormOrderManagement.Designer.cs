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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPos = new System.Windows.Forms.TabPage();
            this.pnlPosRoot = new System.Windows.Forms.Panel();
            this.pnlPosLeft = new System.Windows.Forms.Panel();
            this.pnlCartCard = new System.Windows.Forms.Panel();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.pnlCartHeader = new System.Windows.Forms.Panel();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.pnlPosSpacer = new System.Windows.Forms.Panel();
            this.pnlPosInputCard = new System.Windows.Forms.Panel();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.cboProduct = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.btnAddByBarcode = new System.Windows.Forms.Button();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.pnlPosGap = new System.Windows.Forms.Panel();
            this.grpCheckout = new System.Windows.Forms.Panel();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.pnlSummaryBox = new System.Windows.Forms.Panel();
            this.lblFinalAmount = new System.Windows.Forms.Label();
            this.lblFinalCaption = new System.Windows.Forms.Label();
            this.lblTotalItems = new System.Windows.Forms.Label();
            this.pnlCashierBox = new System.Windows.Forms.Panel();
            this.lblCashier = new System.Windows.Forms.Label();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.pnlCheckoutAccent = new System.Windows.Forms.Panel();
            this.lblCheckoutTitle = new System.Windows.Forms.Label();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.pnlHistoryRoot = new System.Windows.Forms.Panel();
            this.pnlOrdersCard = new System.Windows.Forms.Panel();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.pnlOrdersHeader = new System.Windows.Forms.Panel();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.pnlHistSpacer2 = new System.Windows.Forms.Panel();
            this.pnlDetailCard = new System.Windows.Forms.Panel();
            this.dgvOrderDetails = new System.Windows.Forms.DataGridView();
            this.pnlDetailHeader = new System.Windows.Forms.Panel();
            this.lblDetailHeader = new System.Windows.Forms.Label();
            this.pnlHistSpacer1 = new System.Windows.Forms.Panel();
            this.pnlFilterCard = new System.Windows.Forms.Panel();
            this.btnPrintSelected = new System.Windows.Forms.Button();
            this.btnFilterOrders = new System.Windows.Forms.Button();
            this.cboFilterCustomer = new System.Windows.Forms.ComboBox();
            this.lblFilterCustomer = new System.Windows.Forms.Label();
            this.txtFilterCashier = new System.Windows.Forms.TextBox();
            this.lblFilterCashier = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.tabPos.SuspendLayout();
            this.pnlPosRoot.SuspendLayout();
            this.pnlPosLeft.SuspendLayout();
            this.pnlCartCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.pnlCartHeader.SuspendLayout();
            this.pnlPosInputCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.grpCheckout.SuspendLayout();
            this.pnlSummaryBox.SuspendLayout();
            this.pnlCashierBox.SuspendLayout();
            this.tabHistory.SuspendLayout();
            this.pnlHistoryRoot.SuspendLayout();
            this.pnlOrdersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.pnlOrdersHeader.SuspendLayout();
            this.pnlDetailCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).BeginInit();
            this.pnlDetailHeader.SuspendLayout();
            this.pnlFilterCard.SuspendLayout();
            this.SuspendLayout();

            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPos);
            this.tabControl.Controls.Add(this.tabHistory);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tabControl.ItemSize = new System.Drawing.Size(220, 36);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.Padding = new System.Drawing.Point(16, 6);
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1040, 650);
            this.tabControl.TabIndex = 0;

            // 
            // tabPos (Tab 1: Bán hàng tại quầy POS)
            // 
            this.tabPos.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.tabPos.Controls.Add(this.pnlPosRoot);
            this.tabPos.Location = new System.Drawing.Point(4, 40);
            this.tabPos.Name = "tabPos";
            this.tabPos.Size = new System.Drawing.Size(1032, 606);
            this.tabPos.TabIndex = 0;
            this.tabPos.Text = "Bán hàng tại quầy (POS)";

            // 
            // pnlPosRoot
            // 
            this.pnlPosRoot.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlPosRoot.Controls.Add(this.pnlPosLeft);
            this.pnlPosRoot.Controls.Add(this.pnlPosGap);
            this.pnlPosRoot.Controls.Add(this.grpCheckout);
            this.pnlPosRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPosRoot.Location = new System.Drawing.Point(0, 0);
            this.pnlPosRoot.Name = "pnlPosRoot";
            this.pnlPosRoot.Padding = new System.Windows.Forms.Padding(16);
            this.pnlPosRoot.Size = new System.Drawing.Size(1032, 606);
            this.pnlPosRoot.TabIndex = 0;

            // 
            // pnlPosLeft
            // 
            this.pnlPosLeft.Controls.Add(this.pnlCartCard);
            this.pnlPosLeft.Controls.Add(this.pnlPosSpacer);
            this.pnlPosLeft.Controls.Add(this.pnlPosInputCard);
            this.pnlPosLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPosLeft.Location = new System.Drawing.Point(16, 16);
            this.pnlPosLeft.Name = "pnlPosLeft";
            this.pnlPosLeft.Size = new System.Drawing.Size(646, 574);
            this.pnlPosLeft.TabIndex = 0;

            // 
            // pnlPosInputCard
            // 
            this.pnlPosInputCard.BackColor = System.Drawing.Color.White;
            this.pnlPosInputCard.Controls.Add(this.btnAddToCart);
            this.pnlPosInputCard.Controls.Add(this.numQuantity);
            this.pnlPosInputCard.Controls.Add(this.lblQty);
            this.pnlPosInputCard.Controls.Add(this.cboProduct);
            this.pnlPosInputCard.Controls.Add(this.lblProduct);
            this.pnlPosInputCard.Controls.Add(this.btnAddByBarcode);
            this.pnlPosInputCard.Controls.Add(this.txtBarcode);
            this.pnlPosInputCard.Controls.Add(this.lblBarcode);
            this.pnlPosInputCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPosInputCard.Location = new System.Drawing.Point(0, 0);
            this.pnlPosInputCard.Name = "pnlPosInputCard";
            this.pnlPosInputCard.Size = new System.Drawing.Size(646, 114);
            this.pnlPosInputCard.TabIndex = 0;

            // 
            // lblBarcode
            // 
            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBarcode.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblBarcode.Location = new System.Drawing.Point(18, 22);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Size = new System.Drawing.Size(120, 17);
            this.lblBarcode.TabIndex = 0;
            this.lblBarcode.Text = "Quét mã vạch:";

            // 
            // txtBarcode
            // 
            this.txtBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBarcode.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtBarcode.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtBarcode.Location = new System.Drawing.Point(146, 18);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.PlaceholderText = "Nhập hoặc quét barcode rồi nhấn Enter...";
            this.txtBarcode.Size = new System.Drawing.Size(344, 26);
            this.txtBarcode.TabIndex = 1;
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);

            // 
            // btnAddByBarcode
            // 
            this.btnAddByBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddByBarcode.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnAddByBarcode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddByBarcode.FlatAppearance.BorderSize = 0;
            this.btnAddByBarcode.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(13, 93, 86);
            this.btnAddByBarcode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddByBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddByBarcode.ForeColor = System.Drawing.Color.White;
            this.btnAddByBarcode.Location = new System.Drawing.Point(502, 16);
            this.btnAddByBarcode.Name = "btnAddByBarcode";
            this.btnAddByBarcode.Size = new System.Drawing.Size(126, 32);
            this.btnAddByBarcode.TabIndex = 2;
            this.btnAddByBarcode.Text = "Tìm & Thêm";
            this.btnAddByBarcode.UseVisualStyleBackColor = false;
            this.btnAddByBarcode.Click += new System.EventHandler(this.btnAddByBarcode_Click);

            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblProduct.Location = new System.Drawing.Point(18, 68);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(102, 17);
            this.lblProduct.TabIndex = 3;
            this.lblProduct.Text = "Chọn sản phẩm:";

            // 
            // cboProduct
            // 
            this.cboProduct.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cboProduct.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboProduct.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cboProduct.Location = new System.Drawing.Point(146, 65);
            this.cboProduct.Name = "cboProduct";
            this.cboProduct.Size = new System.Drawing.Size(242, 25);
            this.cboProduct.TabIndex = 4;

            // 
            // lblQty
            // 
            this.lblQty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblQty.Location = new System.Drawing.Point(398, 69);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(26, 17);
            this.lblQty.TabIndex = 5;
            this.lblQty.Text = "SL:";

            // 
            // numQuantity
            // 
            this.numQuantity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numQuantity.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.numQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numQuantity.Location = new System.Drawing.Point(428, 65);
            this.numQuantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(62, 25);
            this.numQuantity.TabIndex = 6;
            this.numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // 
            // btnAddToCart
            // 
            this.btnAddToCart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnAddToCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddToCart.FlatAppearance.BorderSize = 0;
            this.btnAddToCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(502, 62);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(126, 32);
            this.btnAddToCart.TabIndex = 7;
            this.btnAddToCart.Text = "+ Thêm giỏ";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);

            // 
            // pnlPosSpacer
            // 
            this.pnlPosSpacer.BackColor = System.Drawing.Color.Transparent;
            this.pnlPosSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPosSpacer.Location = new System.Drawing.Point(0, 114);
            this.pnlPosSpacer.Name = "pnlPosSpacer";
            this.pnlPosSpacer.Size = new System.Drawing.Size(646, 14);
            this.pnlPosSpacer.TabIndex = 1;

            // 
            // pnlCartCard
            // 
            this.pnlCartCard.BackColor = System.Drawing.Color.White;
            this.pnlCartCard.Controls.Add(this.dgvCart);
            this.pnlCartCard.Controls.Add(this.pnlCartHeader);
            this.pnlCartCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCartCard.Location = new System.Drawing.Point(0, 128);
            this.pnlCartCard.Name = "pnlCartCard";
            this.pnlCartCard.Padding = new System.Windows.Forms.Padding(16, 0, 16, 16);
            this.pnlCartCard.Size = new System.Drawing.Size(646, 446);
            this.pnlCartCard.TabIndex = 2;

            // 
            // pnlCartHeader
            // 
            this.pnlCartHeader.BackColor = System.Drawing.Color.White;
            this.pnlCartHeader.Controls.Add(this.btnClearCart);
            this.pnlCartHeader.Controls.Add(this.btnRemoveItem);
            this.pnlCartHeader.Controls.Add(this.lblCartTitle);
            this.pnlCartHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCartHeader.Location = new System.Drawing.Point(16, 0);
            this.pnlCartHeader.Name = "pnlCartHeader";
            this.pnlCartHeader.Size = new System.Drawing.Size(614, 52);
            this.pnlCartHeader.TabIndex = 0;

            // 
            // lblCartTitle
            // 
            this.lblCartTitle.AutoSize = true;
            this.lblCartTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCartTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCartTitle.Location = new System.Drawing.Point(0, 15);
            this.lblCartTitle.Name = "lblCartTitle";
            this.lblCartTitle.Size = new System.Drawing.Size(142, 20);
            this.lblCartTitle.TabIndex = 0;
            this.lblCartTitle.Text = "Giỏ hàng hiện tại";

            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveItem.FlatAppearance.BorderSize = 0;
            this.btnRemoveItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.Location = new System.Drawing.Point(398, 10);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(108, 32);
            this.btnRemoveItem.TabIndex = 1;
            this.btnRemoveItem.Text = "Xóa dòng";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);

            // 
            // btnClearCart
            // 
            this.btnClearCart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnClearCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearCart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnClearCart.FlatAppearance.BorderSize = 1;
            this.btnClearCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearCart.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnClearCart.Location = new System.Drawing.Point(514, 10);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(100, 32);
            this.btnClearCart.TabIndex = 2;
            this.btnClearCart.Text = "Xóa giỏ";
            this.btnClearCart.UseVisualStyleBackColor = false;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);

            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.AllowUserToResizeRows = false;
            this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCart.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCart.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvCart.ColumnHeadersHeight = 40;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.EnableHeadersVisualStyles = false;
            this.dgvCart.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvCart.Location = new System.Drawing.Point(16, 52);
            this.dgvCart.MultiSelect = false;
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.RowTemplate.Height = 36;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(614, 378);
            this.dgvCart.TabIndex = 1;

            // 
            // pnlPosGap
            // 
            this.pnlPosGap.BackColor = System.Drawing.Color.Transparent;
            this.pnlPosGap.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlPosGap.Location = new System.Drawing.Point(662, 16);
            this.pnlPosGap.Name = "pnlPosGap";
            this.pnlPosGap.Size = new System.Drawing.Size(14, 574);
            this.pnlPosGap.TabIndex = 1;

            // 
            // grpCheckout (Cột phải - Panel thanh toán)
            // 
            this.grpCheckout.BackColor = System.Drawing.Color.White;
            this.grpCheckout.Controls.Add(this.btnCheckout);
            this.grpCheckout.Controls.Add(this.pnlSummaryBox);
            this.grpCheckout.Controls.Add(this.pnlCashierBox);
            this.grpCheckout.Controls.Add(this.cboCustomer);
            this.grpCheckout.Controls.Add(this.lblCustomer);
            this.grpCheckout.Controls.Add(this.lblCheckoutTitle);
            this.grpCheckout.Controls.Add(this.pnlCheckoutAccent);
            this.grpCheckout.Dock = System.Windows.Forms.DockStyle.Right;
            this.grpCheckout.Location = new System.Drawing.Point(676, 16);
            this.grpCheckout.Name = "grpCheckout";
            this.grpCheckout.Size = new System.Drawing.Size(340, 574);
            this.grpCheckout.TabIndex = 2;

            // 
            // pnlCheckoutAccent
            // 
            this.pnlCheckoutAccent.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.pnlCheckoutAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCheckoutAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlCheckoutAccent.Name = "pnlCheckoutAccent";
            this.pnlCheckoutAccent.Size = new System.Drawing.Size(340, 5);
            this.pnlCheckoutAccent.TabIndex = 0;

            // 
            // lblCheckoutTitle
            // 
            this.lblCheckoutTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblCheckoutTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCheckoutTitle.Location = new System.Drawing.Point(20, 22);
            this.lblCheckoutTitle.Name = "lblCheckoutTitle";
            this.lblCheckoutTitle.Size = new System.Drawing.Size(300, 30);
            this.lblCheckoutTitle.TabIndex = 1;
            this.lblCheckoutTitle.Text = "Thanh toán hóa đơn";

            // 
            // lblCustomer
            // 
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCustomer.Location = new System.Drawing.Point(20, 68);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(300, 20);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "Khách hàng";

            // 
            // cboCustomer
            // 
            this.cboCustomer.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCustomer.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cboCustomer.Location = new System.Drawing.Point(20, 92);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(300, 25);
            this.cboCustomer.TabIndex = 3;

            // 
            // pnlCashierBox
            // 
            this.pnlCashierBox.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlCashierBox.Controls.Add(this.lblCashier);
            this.pnlCashierBox.Location = new System.Drawing.Point(20, 138);
            this.pnlCashierBox.Name = "pnlCashierBox";
            this.pnlCashierBox.Size = new System.Drawing.Size(300, 44);
            this.pnlCashierBox.TabIndex = 4;

            // 
            // lblCashier
            // 
            this.lblCashier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCashier.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCashier.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCashier.Location = new System.Drawing.Point(0, 0);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblCashier.Size = new System.Drawing.Size(300, 44);
            this.lblCashier.TabIndex = 0;
            this.lblCashier.Text = "Thu ngân: -";
            this.lblCashier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlSummaryBox
            // 
            this.pnlSummaryBox.BackColor = System.Drawing.Color.FromArgb(240, 253, 250);
            this.pnlSummaryBox.Controls.Add(this.lblFinalAmount);
            this.pnlSummaryBox.Controls.Add(this.lblFinalCaption);
            this.pnlSummaryBox.Controls.Add(this.lblTotalItems);
            this.pnlSummaryBox.Location = new System.Drawing.Point(20, 202);
            this.pnlSummaryBox.Name = "pnlSummaryBox";
            this.pnlSummaryBox.Size = new System.Drawing.Size(300, 126);
            this.pnlSummaryBox.TabIndex = 5;

            // 
            // lblTotalItems
            // 
            this.lblTotalItems.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalItems.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblTotalItems.Location = new System.Drawing.Point(16, 16);
            this.lblTotalItems.Name = "lblTotalItems";
            this.lblTotalItems.Size = new System.Drawing.Size(268, 26);
            this.lblTotalItems.TabIndex = 0;
            this.lblTotalItems.Text = "Tổng số lượng: 0";

            // 
            // lblFinalCaption
            // 
            this.lblFinalCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFinalCaption.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFinalCaption.Location = new System.Drawing.Point(16, 52);
            this.lblFinalCaption.Name = "lblFinalCaption";
            this.lblFinalCaption.Size = new System.Drawing.Size(268, 20);
            this.lblFinalCaption.TabIndex = 1;
            this.lblFinalCaption.Text = "TỔNG THANH TOÁN";

            // 
            // lblFinalAmount
            // 
            this.lblFinalAmount.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblFinalAmount.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblFinalAmount.Location = new System.Drawing.Point(16, 74);
            this.lblFinalAmount.Name = "lblFinalAmount";
            this.lblFinalAmount.Size = new System.Drawing.Size(268, 38);
            this.lblFinalAmount.TabIndex = 2;
            this.lblFinalAmount.Text = "Tổng tiền: 0 đ";

            // 
            // btnCheckout
            // 
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(13, 93, 86);
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.Location = new System.Drawing.Point(20, 348);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(300, 54);
            this.btnCheckout.TabIndex = 6;
            this.btnCheckout.Text = "THANH TOÁN && IN HÓA ĐƠN";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);

            // 
            // tabHistory (Tab 2: Danh sách & Chi tiết hóa đơn)
            // 
            this.tabHistory.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.tabHistory.Controls.Add(this.pnlHistoryRoot);
            this.tabHistory.Location = new System.Drawing.Point(4, 40);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Size = new System.Drawing.Size(1032, 606);
            this.tabHistory.TabIndex = 1;
            this.tabHistory.Text = "Danh sách & Chi tiết hóa đơn";

            // 
            // pnlHistoryRoot
            // 
            this.pnlHistoryRoot.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlHistoryRoot.Controls.Add(this.pnlOrdersCard);
            this.pnlHistoryRoot.Controls.Add(this.pnlHistSpacer2);
            this.pnlHistoryRoot.Controls.Add(this.pnlDetailCard);
            this.pnlHistoryRoot.Controls.Add(this.pnlHistSpacer1);
            this.pnlHistoryRoot.Controls.Add(this.pnlFilterCard);
            this.pnlHistoryRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistoryRoot.Location = new System.Drawing.Point(0, 0);
            this.pnlHistoryRoot.Name = "pnlHistoryRoot";
            this.pnlHistoryRoot.Padding = new System.Windows.Forms.Padding(16);
            this.pnlHistoryRoot.Size = new System.Drawing.Size(1032, 606);
            this.pnlHistoryRoot.TabIndex = 0;

            // 
            // pnlFilterCard
            // 
            this.pnlFilterCard.BackColor = System.Drawing.Color.White;
            this.pnlFilterCard.Controls.Add(this.btnPrintSelected);
            this.pnlFilterCard.Controls.Add(this.btnFilterOrders);
            this.pnlFilterCard.Controls.Add(this.cboFilterCustomer);
            this.pnlFilterCard.Controls.Add(this.lblFilterCustomer);
            this.pnlFilterCard.Controls.Add(this.txtFilterCashier);
            this.pnlFilterCard.Controls.Add(this.lblFilterCashier);
            this.pnlFilterCard.Controls.Add(this.dtpTo);
            this.pnlFilterCard.Controls.Add(this.lblTo);
            this.pnlFilterCard.Controls.Add(this.dtpFrom);
            this.pnlFilterCard.Controls.Add(this.lblFrom);
            this.pnlFilterCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterCard.Location = new System.Drawing.Point(16, 16);
            this.pnlFilterCard.Name = "pnlFilterCard";
            this.pnlFilterCard.Size = new System.Drawing.Size(1000, 96);
            this.pnlFilterCard.TabIndex = 0;

            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFrom.Location = new System.Drawing.Point(18, 16);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(55, 15);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "Từ ngày";

            // 
            // dtpFrom
            // 
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(18, 38);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(130, 24);
            this.dtpFrom.TabIndex = 1;

            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTo.Location = new System.Drawing.Point(164, 16);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(62, 15);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "Đến ngày";

            // 
            // dtpTo
            // 
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(164, 38);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(130, 24);
            this.dtpTo.TabIndex = 3;

            // 
            // lblFilterCashier
            // 
            this.lblFilterCashier.AutoSize = true;
            this.lblFilterCashier.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFilterCashier.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFilterCashier.Location = new System.Drawing.Point(310, 16);
            this.lblFilterCashier.Name = "lblFilterCashier";
            this.lblFilterCashier.Size = new System.Drawing.Size(62, 15);
            this.lblFilterCashier.TabIndex = 4;
            this.lblFilterCashier.Text = "Thu ngân";

            // 
            // txtFilterCashier
            // 
            this.txtFilterCashier.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtFilterCashier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFilterCashier.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFilterCashier.Location = new System.Drawing.Point(310, 38);
            this.txtFilterCashier.Name = "txtFilterCashier";
            this.txtFilterCashier.PlaceholderText = "Tài khoản thu ngân";
            this.txtFilterCashier.Size = new System.Drawing.Size(170, 24);
            this.txtFilterCashier.TabIndex = 5;

            // 
            // lblFilterCustomer
            // 
            this.lblFilterCustomer.AutoSize = true;
            this.lblFilterCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFilterCustomer.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFilterCustomer.Location = new System.Drawing.Point(496, 16);
            this.lblFilterCustomer.Name = "lblFilterCustomer";
            this.lblFilterCustomer.Size = new System.Drawing.Size(74, 15);
            this.lblFilterCustomer.TabIndex = 6;
            this.lblFilterCustomer.Text = "Khách hàng";

            // 
            // cboFilterCustomer
            // 
            this.cboFilterCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFilterCustomer.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.cboFilterCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFilterCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboFilterCustomer.Location = new System.Drawing.Point(496, 38);
            this.cboFilterCustomer.Name = "cboFilterCustomer";
            this.cboFilterCustomer.Size = new System.Drawing.Size(228, 25);
            this.cboFilterCustomer.TabIndex = 7;

            // 
            // btnFilterOrders
            // 
            this.btnFilterOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFilterOrders.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnFilterOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilterOrders.FlatAppearance.BorderSize = 0;
            this.btnFilterOrders.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(13, 93, 86);
            this.btnFilterOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilterOrders.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFilterOrders.ForeColor = System.Drawing.Color.White;
            this.btnFilterOrders.Location = new System.Drawing.Point(738, 34);
            this.btnFilterOrders.Name = "btnFilterOrders";
            this.btnFilterOrders.Size = new System.Drawing.Size(116, 34);
            this.btnFilterOrders.TabIndex = 8;
            this.btnFilterOrders.Text = "Lọc hóa đơn";
            this.btnFilterOrders.UseVisualStyleBackColor = false;
            this.btnFilterOrders.Click += new System.EventHandler(this.btnFilterOrders_Click);

            // 
            // btnPrintSelected
            // 
            this.btnPrintSelected.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrintSelected.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnPrintSelected.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintSelected.FlatAppearance.BorderSize = 0;
            this.btnPrintSelected.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.btnPrintSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintSelected.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPrintSelected.ForeColor = System.Drawing.Color.White;
            this.btnPrintSelected.Location = new System.Drawing.Point(864, 34);
            this.btnPrintSelected.Name = "btnPrintSelected";
            this.btnPrintSelected.Size = new System.Drawing.Size(118, 34);
            this.btnPrintSelected.TabIndex = 9;
            this.btnPrintSelected.Text = "Xem & In HĐ";
            this.btnPrintSelected.UseVisualStyleBackColor = false;
            this.btnPrintSelected.Click += new System.EventHandler(this.btnPrintSelected_Click);

            // 
            // pnlHistSpacer1
            // 
            this.pnlHistSpacer1.BackColor = System.Drawing.Color.Transparent;
            this.pnlHistSpacer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHistSpacer1.Location = new System.Drawing.Point(16, 112);
            this.pnlHistSpacer1.Name = "pnlHistSpacer1";
            this.pnlHistSpacer1.Size = new System.Drawing.Size(1000, 14);
            this.pnlHistSpacer1.TabIndex = 1;

            // 
            // pnlOrdersCard
            // 
            this.pnlOrdersCard.BackColor = System.Drawing.Color.White;
            this.pnlOrdersCard.Controls.Add(this.dgvOrders);
            this.pnlOrdersCard.Controls.Add(this.pnlOrdersHeader);
            this.pnlOrdersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrdersCard.Location = new System.Drawing.Point(16, 126);
            this.pnlOrdersCard.Name = "pnlOrdersCard";
            this.pnlOrdersCard.Padding = new System.Windows.Forms.Padding(16, 0, 16, 16);
            this.pnlOrdersCard.Size = new System.Drawing.Size(1000, 224);
            this.pnlOrdersCard.TabIndex = 2;

            // 
            // pnlOrdersHeader
            // 
            this.pnlOrdersHeader.BackColor = System.Drawing.Color.White;
            this.pnlOrdersHeader.Controls.Add(this.lblOrdersTitle);
            this.pnlOrdersHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrdersHeader.Location = new System.Drawing.Point(16, 0);
            this.pnlOrdersHeader.Name = "pnlOrdersHeader";
            this.pnlOrdersHeader.Size = new System.Drawing.Size(968, 44);
            this.pnlOrdersHeader.TabIndex = 0;

            // 
            // lblOrdersTitle
            // 
            this.lblOrdersTitle.AutoSize = true;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOrdersTitle.Location = new System.Drawing.Point(0, 12);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(148, 20);
            this.lblOrdersTitle.TabIndex = 0;
            this.lblOrdersTitle.Text = "Danh sách hóa đơn";

            // 
            // dgvOrders
            // 
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.AllowUserToResizeRows = false;
            this.dgvOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOrders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvOrders.ColumnHeadersHeight = 38;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrders.EnableHeadersVisualStyles = false;
            this.dgvOrders.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvOrders.Location = new System.Drawing.Point(16, 44);
            this.dgvOrders.MultiSelect = false;
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.RowTemplate.Height = 34;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.Size = new System.Drawing.Size(968, 164);
            this.dgvOrders.TabIndex = 1;
            this.dgvOrders.SelectionChanged += new System.EventHandler(this.dgvOrders_SelectionChanged);

            // 
            // pnlHistSpacer2
            // 
            this.pnlHistSpacer2.BackColor = System.Drawing.Color.Transparent;
            this.pnlHistSpacer2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHistSpacer2.Location = new System.Drawing.Point(16, 350);
            this.pnlHistSpacer2.Name = "pnlHistSpacer2";
            this.pnlHistSpacer2.Size = new System.Drawing.Size(1000, 14);
            this.pnlHistSpacer2.TabIndex = 3;

            // 
            // pnlDetailCard
            // 
            this.pnlDetailCard.BackColor = System.Drawing.Color.White;
            this.pnlDetailCard.Controls.Add(this.dgvOrderDetails);
            this.pnlDetailCard.Controls.Add(this.pnlDetailHeader);
            this.pnlDetailCard.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDetailCard.Location = new System.Drawing.Point(16, 364);
            this.pnlDetailCard.Name = "pnlDetailCard";
            this.pnlDetailCard.Padding = new System.Windows.Forms.Padding(16, 0, 16, 16);
            this.pnlDetailCard.Size = new System.Drawing.Size(1000, 226);
            this.pnlDetailCard.TabIndex = 4;

            // 
            // pnlDetailHeader
            // 
            this.pnlDetailHeader.BackColor = System.Drawing.Color.White;
            this.pnlDetailHeader.Controls.Add(this.lblDetailHeader);
            this.pnlDetailHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDetailHeader.Location = new System.Drawing.Point(16, 0);
            this.pnlDetailHeader.Name = "pnlDetailHeader";
            this.pnlDetailHeader.Size = new System.Drawing.Size(968, 44);
            this.pnlDetailHeader.TabIndex = 0;

            // 
            // lblDetailHeader
            // 
            this.lblDetailHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetailHeader.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDetailHeader.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblDetailHeader.Location = new System.Drawing.Point(0, 0);
            this.lblDetailHeader.Name = "lblDetailHeader";
            this.lblDetailHeader.Size = new System.Drawing.Size(968, 44);
            this.lblDetailHeader.TabIndex = 0;
            this.lblDetailHeader.Text = "Chi tiết hóa đơn (chọn một hóa đơn phía trên để xem)";
            this.lblDetailHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // dgvOrderDetails
            // 
            this.dgvOrderDetails.AllowUserToAddRows = false;
            this.dgvOrderDetails.AllowUserToDeleteRows = false;
            this.dgvOrderDetails.AllowUserToResizeRows = false;
            this.dgvOrderDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrderDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOrderDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOrderDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvOrderDetails.ColumnHeadersHeight = 38;
            this.dgvOrderDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrderDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrderDetails.EnableHeadersVisualStyles = false;
            this.dgvOrderDetails.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvOrderDetails.Location = new System.Drawing.Point(16, 44);
            this.dgvOrderDetails.MultiSelect = false;
            this.dgvOrderDetails.Name = "dgvOrderDetails";
            this.dgvOrderDetails.ReadOnly = true;
            this.dgvOrderDetails.RowHeadersVisible = false;
            this.dgvOrderDetails.RowTemplate.Height = 34;
            this.dgvOrderDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderDetails.Size = new System.Drawing.Size(968, 166);
            this.dgvOrderDetails.TabIndex = 1;

            // 
            // FormOrderManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1040, 650);
            this.Controls.Add(this.tabControl);
            this.Name = "FormOrderManagement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Bán hàng & Hóa đơn";
            this.Load += new System.EventHandler(this.FormOrderManagement_Load);
            this.tabControl.ResumeLayout(false);
            this.tabPos.ResumeLayout(false);
            this.pnlPosRoot.ResumeLayout(false);
            this.pnlPosLeft.ResumeLayout(false);
            this.pnlCartCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.pnlCartHeader.ResumeLayout(false);
            this.pnlCartHeader.PerformLayout();
            this.pnlPosInputCard.ResumeLayout(false);
            this.pnlPosInputCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.grpCheckout.ResumeLayout(false);
            this.pnlSummaryBox.ResumeLayout(false);
            this.pnlCashierBox.ResumeLayout(false);
            this.tabHistory.ResumeLayout(false);
            this.pnlHistoryRoot.ResumeLayout(false);
            this.pnlOrdersCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.pnlOrdersHeader.ResumeLayout(false);
            this.pnlOrdersHeader.PerformLayout();
            this.pnlDetailCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).EndInit();
            this.pnlDetailHeader.ResumeLayout(false);
            this.pnlFilterCard.ResumeLayout(false);
            this.pnlFilterCard.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPos;
        private System.Windows.Forms.Panel pnlPosRoot;
        private System.Windows.Forms.Panel pnlPosLeft;
        private System.Windows.Forms.Panel pnlPosInputCard;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Button btnAddByBarcode;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cboProduct;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Panel pnlPosSpacer;
        private System.Windows.Forms.Panel pnlCartCard;
        private System.Windows.Forms.Panel pnlCartHeader;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Button btnClearCart;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Panel pnlPosGap;
        private System.Windows.Forms.Panel grpCheckout;
        private System.Windows.Forms.Panel pnlCheckoutAccent;
        private System.Windows.Forms.Label lblCheckoutTitle;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.Panel pnlCashierBox;
        private System.Windows.Forms.Label lblCashier;
        private System.Windows.Forms.Panel pnlSummaryBox;
        private System.Windows.Forms.Label lblTotalItems;
        private System.Windows.Forms.Label lblFinalCaption;
        private System.Windows.Forms.Label lblFinalAmount;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.Panel pnlHistoryRoot;
        private System.Windows.Forms.Panel pnlFilterCard;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblFilterCashier;
        private System.Windows.Forms.TextBox txtFilterCashier;
        private System.Windows.Forms.Label lblFilterCustomer;
        private System.Windows.Forms.ComboBox cboFilterCustomer;
        private System.Windows.Forms.Button btnFilterOrders;
        private System.Windows.Forms.Button btnPrintSelected;
        private System.Windows.Forms.Panel pnlHistSpacer1;
        private System.Windows.Forms.Panel pnlOrdersCard;
        private System.Windows.Forms.Panel pnlOrdersHeader;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.Panel pnlHistSpacer2;
        private System.Windows.Forms.Panel pnlDetailCard;
        private System.Windows.Forms.Panel pnlDetailHeader;
        private System.Windows.Forms.Label lblDetailHeader;
        private System.Windows.Forms.DataGridView dgvOrderDetails;
    }
}
