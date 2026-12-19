namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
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
            lblTitle = new Label();
            txtSearch = new TextBox();
            cboFilterRole = new ComboBox();
            btnSearch = new Button();
            btnResetFilter = new Button();
            dgvUsers = new DataGridView();
            grpDetail = new GroupBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            chkIsActive = new CheckBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnToggleStatus = new Button();
            btnClear = new Button();
            btnPrevPage = new Button();
            btnNextPage = new Button();
            lblPageInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            grpDetail.SuspendLayout();
            SuspendLayout();

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 128, 128);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(940, 32);
            lblTitle.Text = "QUẢN LÝ TÀI KHOẢN NHÂN VIÊN";

            // txtSearch
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(20, 58);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm theo tên đăng nhập hoặc họ tên...";
            txtSearch.Size = new Size(280, 27);

            // cboFilterRole
            cboFilterRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterRole.Font = new Font("Segoe UI", 10F);
            cboFilterRole.Location = new Point(310, 58);
            cboFilterRole.Name = "cboFilterRole";
            cboFilterRole.Size = new Size(140, 25);

            // btnSearch
            btnSearch.BackColor = Color.FromArgb(0, 128, 128);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(460, 57);
            btnSearch.Size = new Size(90, 29);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Click += btnSearch_Click;

            // btnResetFilter
            btnResetFilter.BackColor = Color.Gray;
            btnResetFilter.FlatAppearance.BorderSize = 0;
            btnResetFilter.FlatStyle = FlatStyle.Flat;
            btnResetFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResetFilter.ForeColor = Color.White;
            btnResetFilter.Location = new Point(558, 57);
            btnResetFilter.Size = new Size(85, 29);
            btnResetFilter.Text = "Làm mới";
            btnResetFilter.Click += btnResetFilter_Click;

            // dgvUsers
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.Location = new Point(20, 98);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(623, 355);
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;

            // Pagination
            btnPrevPage.Location = new Point(20, 463);
            btnPrevPage.Size = new Size(95, 30);
            btnPrevPage.Text = "« Trang trước";
            btnPrevPage.Click += btnPrevPage_Click;

            lblPageInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPageInfo.Location = new Point(125, 468);
            lblPageInfo.Size = new Size(410, 22);
            lblPageInfo.Text = "Trang 1 / 1";
            lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;

            btnNextPage.Location = new Point(548, 463);
            btnNextPage.Size = new Size(95, 30);
            btnNextPage.Text = "Trang sau »";
            btnNextPage.Click += btnNextPage_Click;

            // grpDetail
            grpDetail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpDetail.Location = new Point(660, 55);
            grpDetail.Name = "grpDetail";
            grpDetail.Size = new Size(305, 438);
            grpDetail.Text = "Thông tin tài khoản";

            lblUsername.Font = new Font("Segoe UI", 9.5F);
            lblUsername.Location = new Point(15, 35);
            lblUsername.Size = new Size(275, 20);
            lblUsername.Text = "Tên đăng nhập:";

            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(15, 58);
            txtUsername.Size = new Size(275, 27);

            lblPassword.Font = new Font("Segoe UI", 9.5F);
            lblPassword.Location = new Point(15, 95);
            lblPassword.Size = new Size(275, 20);
            lblPassword.Text = "Mật khẩu (để trống nếu giữ nguyên khi sửa):";

            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(15, 118);
            txtPassword.Size = new Size(275, 27);
            txtPassword.UseSystemPasswordChar = true;

            lblFullName.Font = new Font("Segoe UI", 9.5F);
            lblFullName.Location = new Point(15, 155);
            lblFullName.Size = new Size(275, 20);
            lblFullName.Text = "Họ và tên:";

            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.Location = new Point(15, 178);
            txtFullName.Size = new Size(275, 27);

            lblRole.Font = new Font("Segoe UI", 9.5F);
            lblRole.Location = new Point(15, 215);
            lblRole.Size = new Size(275, 20);
            lblRole.Text = "Vai trò:";

            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = new Font("Segoe UI", 10F);
            cboRole.Location = new Point(15, 238);
            cboRole.Size = new Size(275, 25);

            chkIsActive.Checked = true;
            chkIsActive.Font = new Font("Segoe UI", 9.5F);
            chkIsActive.Location = new Point(15, 276);
            chkIsActive.Size = new Size(275, 24);
            chkIsActive.Text = "Đang hoạt động (IsActive)";

            btnAdd.BackColor = Color.FromArgb(0, 128, 128);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(15, 315);
            btnAdd.Size = new Size(132, 36);
            btnAdd.Text = "Thêm mới";
            btnAdd.Click += btnAdd_Click;

            btnUpdate.BackColor = Color.FromArgb(0, 110, 190);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(158, 315);
            btnUpdate.Size = new Size(132, 36);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Click += btnUpdate_Click;

            btnToggleStatus.BackColor = Color.FromArgb(200, 70, 50);
            btnToggleStatus.FlatAppearance.BorderSize = 0;
            btnToggleStatus.FlatStyle = FlatStyle.Flat;
            btnToggleStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnToggleStatus.ForeColor = Color.White;
            btnToggleStatus.Location = new Point(15, 362);
            btnToggleStatus.Size = new Size(132, 36);
            btnToggleStatus.Text = "Khóa / Mở khóa";
            btnToggleStatus.Click += btnToggleStatus_Click;

            btnClear.BackColor = Color.DimGray;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(158, 362);
            btnClear.Size = new Size(132, 36);
            btnClear.Text = "Nhập mới";
            btnClear.Click += btnClear_Click;

            grpDetail.Controls.Add(lblUsername);
            grpDetail.Controls.Add(txtUsername);
            grpDetail.Controls.Add(lblPassword);
            grpDetail.Controls.Add(txtPassword);
            grpDetail.Controls.Add(lblFullName);
            grpDetail.Controls.Add(txtFullName);
            grpDetail.Controls.Add(lblRole);
            grpDetail.Controls.Add(cboRole);
            grpDetail.Controls.Add(chkIsActive);
            grpDetail.Controls.Add(btnAdd);
            grpDetail.Controls.Add(btnUpdate);
            grpDetail.Controls.Add(btnToggleStatus);
            grpDetail.Controls.Add(btnClear);

            // FormUserManagement
            BackColor = Color.White;
            ClientSize = new Size(985, 515);
            Controls.Add(lblTitle);
            Controls.Add(txtSearch);
            Controls.Add(cboFilterRole);
            Controls.Add(btnSearch);
            Controls.Add(btnResetFilter);
            Controls.Add(dgvUsers);
            Controls.Add(btnPrevPage);
            Controls.Add(lblPageInfo);
            Controls.Add(btnNextPage);
            Controls.Add(grpDetail);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormUserManagement";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý tài khoản";
            Load += FormUserManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            grpDetail.ResumeLayout(false);
            grpDetail.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private TextBox txtSearch;
        private ComboBox cboFilterRole;
        private Button btnSearch;
        private Button btnResetFilter;
        private DataGridView dgvUsers;
        private GroupBox grpDetail;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblRole;
        private ComboBox cboRole;
        private CheckBox chkIsActive;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnToggleStatus;
        private Button btnClear;
        private Button btnPrevPage;
        private Button btnNextPage;
        private Label lblPageInfo;
    }
}
