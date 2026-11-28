namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            dgvCustomers = new DataGridView();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtKeyword = new TextBox();
            cboMembershipRank = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            lblKeyword = new Label();
            lblCustomerId = new Label();
            lblCustomerName = new Label();
            lblPhoneNumber = new Label();
            lblAddress = new Label();
            lblRewardPoints = new Label();
            lblMembershipRank = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // lblKeyword
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(25, 23);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(55, 15);
            lblKeyword.Text = "Từ khóa:";

            // txtKeyword
            txtKeyword.Location = new Point(125, 20);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(540, 23);
            txtKeyword.TabIndex = 0;

            // btnSearch
            btnSearch.Location = new Point(680, 19);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 25);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // lblCustomerId
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(25, 68);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(88, 15);
            lblCustomerId.Text = "Mã khách hàng:";

            // txtCustomerId
            txtCustomerId.Location = new Point(125, 65);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(220, 23);
            txtCustomerId.TabIndex = 2;

            // lblCustomerName
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(25, 103);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(92, 15);
            lblCustomerName.Text = "Tên khách hàng:";

            // txtCustomerName
            txtCustomerName.Location = new Point(125, 100);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(220, 23);
            txtCustomerName.TabIndex = 3;

            // lblPhoneNumber
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(25, 138);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(80, 15);
            lblPhoneNumber.Text = "Số điện thoại:";

            // txtPhoneNumber
            txtPhoneNumber.Location = new Point(125, 135);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(220, 23);
            txtPhoneNumber.TabIndex = 4;

            // lblAddress
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(385, 68);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(47, 15);
            lblAddress.Text = "Địa chỉ:";

            // txtAddress
            txtAddress.Location = new Point(485, 65);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(290, 23);
            txtAddress.TabIndex = 5;

            // lblRewardPoints
            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Location = new Point(385, 103);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Size = new Size(83, 15);
            lblRewardPoints.Text = "Điểm tích lũy:";

            // txtRewardPoints
            txtRewardPoints.Location = new Point(485, 100);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(290, 23);
            txtRewardPoints.TabIndex = 6;
            txtRewardPoints.Text = "0";

            // lblMembershipRank
            lblMembershipRank.AutoSize = true;
            lblMembershipRank.Location = new Point(385, 138);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Size = new Size(92, 15);
            lblMembershipRank.Text = "Hạng thành viên:";

            // cboMembershipRank
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(485, 135);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(290, 23);
            cboMembershipRank.TabIndex = 7;

            // btnAdd
            btnAdd.Location = new Point(125, 180);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(95, 28);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Location = new Point(235, 180);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(95, 28);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Location = new Point(345, 180);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(95, 28);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // btnLoad
            btnLoad.Location = new Point(455, 180);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(95, 28);
            btnLoad.TabIndex = 11;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(25, 225);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(750, 260);
            dgvCustomers.TabIndex = 12;
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // FormCustomerManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 510);
            Controls.Add(dgvCustomers);
            Controls.Add(btnLoad);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(cboMembershipRank);
            Controls.Add(lblMembershipRank);
            Controls.Add(txtRewardPoints);
            Controls.Add(lblRewardPoints);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblPhoneNumber);
            Controls.Add(txtCustomerName);
            Controls.Add(lblCustomerName);
            Controls.Add(txtCustomerId);
            Controls.Add(lblCustomerId);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCustomers;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;
        private ComboBox cboMembershipRank;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Label lblKeyword;
        private Label lblCustomerId;
        private Label lblCustomerName;
        private Label lblPhoneNumber;
        private Label lblAddress;
        private Label lblRewardPoints;
        private Label lblMembershipRank;
    }
}