namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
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
            dgvProducts = new DataGridView();
            lblId = new Label();
            txtId = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblStock = new Label();
            txtStockQuantity = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();

            // dgvProducts
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.Location = new Point(20, 215);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(860, 290);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;

            // lblId & txtId
            lblId.AutoSize = true;
            lblId.Location = new Point(20, 20);
            lblId.Name = "lblId";
            lblId.Size = new Size(44, 15);
            lblId.Text = "Mã SP:";

            txtId.Location = new Point(120, 17);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(140, 23);

            // lblBarcode & txtBarcode
            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(300, 20);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Size = new Size(57, 15);
            lblBarcode.Text = "Mã vạch:";

            txtBarcode.Location = new Point(390, 17);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(210, 23);

            // lblProductName & txtProductName
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(20, 58);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(84, 15);
            lblProductName.Text = "Tên sản phẩm:";

            txtProductName.Location = new Point(120, 55);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(480, 23);

            // lblPrice & txtPrice
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(20, 96);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(51, 15);
            lblPrice.Text = "Giá bán:";

            txtPrice.Location = new Point(120, 93);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(140, 23);

            // lblStock & txtStockQuantity
            lblStock.AutoSize = true;
            lblStock.Location = new Point(300, 96);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(55, 15);
            lblStock.Text = "Tồn kho:";

            txtStockQuantity.Location = new Point(390, 93);
            txtStockQuantity.Name = "txtStockQuantity";
            txtStockQuantity.Size = new Size(210, 23);

            // lblCategory & cboCategory
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(20, 134);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(65, 15);
            lblCategory.Text = "Danh mục:";

            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(120, 131);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(260, 23);

            // lblKeyword, txtKeyword & btnSearch
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(405, 134);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(58, 15);
            lblKeyword.Text = "Tìm kiếm:";

            txtKeyword.Location = new Point(470, 131);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Tên SP hoặc mã vạch...";
            txtKeyword.Size = new Size(280, 23);

            btnSearch.Location = new Point(765, 129);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(115, 28);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // CRUD & Action Buttons
            btnLoad.Location = new Point(20, 172);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(115, 32);
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            btnAdd.Location = new Point(150, 172);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(115, 32);
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Location = new Point(280, 172);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(115, 32);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Location = new Point(410, 172);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(115, 32);
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            btnBack.Location = new Point(540, 172);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(115, 32);
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;

            // FormProductManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 525);
            Controls.Add(btnBack);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(cboCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtStockQuantity);
            Controls.Add(lblStock);
            Controls.Add(txtPrice);
            Controls.Add(lblPrice);
            Controls.Add(txtProductName);
            Controls.Add(lblProductName);
            Controls.Add(txtBarcode);
            Controls.Add(lblBarcode);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(dgvProducts);
            Name = "FormProductManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sản Phẩm";
            Load += FormProductManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dgvProducts;
        private Label lblId;
        private TextBox txtId;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblStock;
        private TextBox txtStockQuantity;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnBack;
    }
}