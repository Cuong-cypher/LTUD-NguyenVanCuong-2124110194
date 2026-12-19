namespace MiniSupermarket.WinForms
{
    partial class FormMain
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
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelNav = new System.Windows.Forms.Panel();
            this.pnlActiveIndicator = new System.Windows.Forms.Panel();
            this.btnUserManage = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnCustomer = new System.Windows.Forms.Button();
            this.btnProduct = new System.Windows.Forms.Button();
            this.btnCategory = new System.Windows.Forms.Button();
            this.btnPOS = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblLogoSub = new System.Windows.Forms.Label();
            this.lblLogoTitle = new System.Windows.Forms.Label();
            this.pnlLogoIcon = new System.Windows.Forms.Panel();
            this.lblLogoInitial = new System.Windows.Forms.Label();
            this.panelUserFooter = new System.Windows.Forms.Panel();
            this.pnlFooterDivider = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblFooterRole = new System.Windows.Forms.Label();
            this.lblFooterUser = new System.Windows.Forms.Label();
            this.panelTopHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderBorder = new System.Windows.Forms.Panel();
            this.lblRoleBadge = new System.Windows.Forms.Label();
            this.lblUserGreeting = new System.Windows.Forms.Label();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.panelMainContent = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            this.panelNav.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.pnlLogoIcon.SuspendLayout();
            this.panelUserFooter.SuspendLayout();
            this.panelTopHeader.SuspendLayout();
            this.SuspendLayout();

            // 
            // panelMainContent
            // 
            this.panelMainContent.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.panelMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMainContent.Location = new System.Drawing.Point(230, 62);
            this.panelMainContent.Name = "panelMainContent";
            this.panelMainContent.Size = new System.Drawing.Size(1050, 658);
            this.panelMainContent.TabIndex = 2;

            // 
            // panelTopHeader
            // 
            this.panelTopHeader.BackColor = System.Drawing.Color.White;
            this.panelTopHeader.Controls.Add(this.lblRoleBadge);
            this.panelTopHeader.Controls.Add(this.lblUserGreeting);
            this.panelTopHeader.Controls.Add(this.lblBreadcrumb);
            this.panelTopHeader.Controls.Add(this.pnlHeaderBorder);
            this.panelTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopHeader.Location = new System.Drawing.Point(230, 0);
            this.panelTopHeader.Name = "panelTopHeader";
            this.panelTopHeader.Size = new System.Drawing.Size(1050, 62);
            this.panelTopHeader.TabIndex = 1;

            // 
            // pnlHeaderBorder
            // 
            this.pnlHeaderBorder.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlHeaderBorder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderBorder.Location = new System.Drawing.Point(0, 61);
            this.pnlHeaderBorder.Name = "pnlHeaderBorder";
            this.pnlHeaderBorder.Size = new System.Drawing.Size(1050, 1);
            this.pnlHeaderBorder.TabIndex = 0;

            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBreadcrumb.Location = new System.Drawing.Point(24, 17);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(580, 28);
            this.lblBreadcrumb.TabIndex = 1;
            this.lblBreadcrumb.Text = "TRANG CHỦ";
            this.lblBreadcrumb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblUserGreeting
            // 
            this.lblUserGreeting.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserGreeting.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUserGreeting.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUserGreeting.Location = new System.Drawing.Point(690, 19);
            this.lblUserGreeting.Name = "lblUserGreeting";
            this.lblUserGreeting.Size = new System.Drawing.Size(240, 24);
            this.lblUserGreeting.TabIndex = 2;
            this.lblUserGreeting.Text = "Xin chào, User";
            this.lblUserGreeting.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // lblRoleBadge
            // 
            this.lblRoleBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(204, 251, 241);
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblRoleBadge.Location = new System.Drawing.Point(940, 18);
            this.lblRoleBadge.Name = "lblRoleBadge";
            this.lblRoleBadge.Size = new System.Drawing.Size(86, 26);
            this.lblRoleBadge.TabIndex = 3;
            this.lblRoleBadge.Text = "Admin";
            this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.panelSidebar.Controls.Add(this.panelNav);
            this.panelSidebar.Controls.Add(this.panelUserFooter);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(230, 720);
            this.panelSidebar.TabIndex = 0;

            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(13, 93, 86);
            this.panelLogo.Controls.Add(this.lblLogoSub);
            this.panelLogo.Controls.Add(this.lblLogoTitle);
            this.panelLogo.Controls.Add(this.pnlLogoIcon);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(230, 76);
            this.panelLogo.TabIndex = 0;

            // 
            // pnlLogoIcon
            // 
            this.pnlLogoIcon.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.pnlLogoIcon.Controls.Add(this.lblLogoInitial);
            this.pnlLogoIcon.Location = new System.Drawing.Point(16, 17);
            this.pnlLogoIcon.Name = "pnlLogoIcon";
            this.pnlLogoIcon.Size = new System.Drawing.Size(42, 42);
            this.pnlLogoIcon.TabIndex = 0;

            // 
            // lblLogoInitial
            // 
            this.lblLogoInitial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogoInitial.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblLogoInitial.ForeColor = System.Drawing.Color.White;
            this.lblLogoInitial.Location = new System.Drawing.Point(0, 0);
            this.lblLogoInitial.Name = "lblLogoInitial";
            this.lblLogoInitial.Size = new System.Drawing.Size(42, 42);
            this.lblLogoInitial.TabIndex = 0;
            this.lblLogoInitial.Text = "MK";
            this.lblLogoInitial.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblLogoTitle
            // 
            this.lblLogoTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLogoTitle.ForeColor = System.Drawing.Color.White;
            this.lblLogoTitle.Location = new System.Drawing.Point(68, 17);
            this.lblLogoTitle.Name = "lblLogoTitle";
            this.lblLogoTitle.Size = new System.Drawing.Size(150, 24);
            this.lblLogoTitle.TabIndex = 1;
            this.lblLogoTitle.Text = "MINH KHANG";

            // 
            // lblLogoSub
            // 
            this.lblLogoSub.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLogoSub.ForeColor = System.Drawing.Color.FromArgb(153, 246, 228);
            this.lblLogoSub.Location = new System.Drawing.Point(69, 41);
            this.lblLogoSub.Name = "lblLogoSub";
            this.lblLogoSub.Size = new System.Drawing.Size(150, 18);
            this.lblLogoSub.TabIndex = 2;
            this.lblLogoSub.Text = "TẠP HÓA TIỆN LỢI";

            // 
            // panelNav
            // 
            this.panelNav.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.panelNav.Controls.Add(this.pnlActiveIndicator);
            this.panelNav.Controls.Add(this.btnUserManage);
            this.panelNav.Controls.Add(this.btnReports);
            this.panelNav.Controls.Add(this.btnCustomer);
            this.panelNav.Controls.Add(this.btnProduct);
            this.panelNav.Controls.Add(this.btnCategory);
            this.panelNav.Controls.Add(this.btnPOS);
            this.panelNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelNav.Location = new System.Drawing.Point(0, 76);
            this.panelNav.Name = "panelNav";
            this.panelNav.Size = new System.Drawing.Size(230, 526);
            this.panelNav.TabIndex = 1;

            // 
            // pnlActiveIndicator
            // 
            this.pnlActiveIndicator.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.pnlActiveIndicator.Location = new System.Drawing.Point(0, 20);
            this.pnlActiveIndicator.Name = "pnlActiveIndicator";
            this.pnlActiveIndicator.Size = new System.Drawing.Size(5, 48);
            this.pnlActiveIndicator.TabIndex = 6;
            this.pnlActiveIndicator.Visible = false;

            // 
            // btnPOS
            // 
            this.btnPOS.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnPOS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPOS.FlatAppearance.BorderSize = 0;
            this.btnPOS.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnPOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPOS.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPOS.ForeColor = System.Drawing.Color.White;
            this.btnPOS.Location = new System.Drawing.Point(0, 20);
            this.btnPOS.Name = "btnPOS";
            this.btnPOS.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnPOS.Size = new System.Drawing.Size(230, 48);
            this.btnPOS.TabIndex = 0;
            this.btnPOS.Text = "Bán hàng (POS)";
            this.btnPOS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPOS.UseVisualStyleBackColor = false;
            this.btnPOS.Click += new System.EventHandler(this.btnPOS_Click);

            // 
            // btnCategory
            // 
            this.btnCategory.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCategory.FlatAppearance.BorderSize = 0;
            this.btnCategory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCategory.ForeColor = System.Drawing.Color.White;
            this.btnCategory.Location = new System.Drawing.Point(0, 72);
            this.btnCategory.Name = "btnCategory";
            this.btnCategory.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnCategory.Size = new System.Drawing.Size(230, 48);
            this.btnCategory.TabIndex = 1;
            this.btnCategory.Text = "Quản lý danh mục";
            this.btnCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCategory.UseVisualStyleBackColor = false;
            this.btnCategory.Click += new System.EventHandler(this.btnCategory_Click);

            // 
            // btnProduct
            // 
            this.btnProduct.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProduct.FlatAppearance.BorderSize = 0;
            this.btnProduct.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProduct.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnProduct.ForeColor = System.Drawing.Color.White;
            this.btnProduct.Location = new System.Drawing.Point(0, 124);
            this.btnProduct.Name = "btnProduct";
            this.btnProduct.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnProduct.Size = new System.Drawing.Size(230, 48);
            this.btnProduct.TabIndex = 2;
            this.btnProduct.Text = "Quản lý sản phẩm";
            this.btnProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProduct.UseVisualStyleBackColor = false;
            this.btnProduct.Click += new System.EventHandler(this.btnProduct_Click);

            // 
            // btnCustomer
            // 
            this.btnCustomer.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomer.FlatAppearance.BorderSize = 0;
            this.btnCustomer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCustomer.ForeColor = System.Drawing.Color.White;
            this.btnCustomer.Location = new System.Drawing.Point(0, 176);
            this.btnCustomer.Name = "btnCustomer";
            this.btnCustomer.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnCustomer.Size = new System.Drawing.Size(230, 48);
            this.btnCustomer.TabIndex = 3;
            this.btnCustomer.Text = "Quản lý khách hàng";
            this.btnCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomer.UseVisualStyleBackColor = false;
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);

            // 
            // btnReports (Chừa sẵn để gắn FormReport sau)
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(0, 228);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(230, 48);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text = "Báo cáo & Thống kê";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);

            // 
            // btnUserManage
            // 
            this.btnUserManage.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnUserManage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUserManage.FlatAppearance.BorderSize = 0;
            this.btnUserManage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnUserManage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserManage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUserManage.ForeColor = System.Drawing.Color.White;
            this.btnUserManage.Location = new System.Drawing.Point(0, 280);
            this.btnUserManage.Name = "btnUserManage";
            this.btnUserManage.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnUserManage.Size = new System.Drawing.Size(230, 48);
            this.btnUserManage.TabIndex = 5;
            this.btnUserManage.Text = "Quản lý tài khoản";
            this.btnUserManage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUserManage.UseVisualStyleBackColor = false;
            this.btnUserManage.Click += new System.EventHandler(this.btnUserManage_Click);

            // 
            // panelUserFooter
            // 
            this.panelUserFooter.BackColor = System.Drawing.Color.FromArgb(13, 93, 86);
            this.panelUserFooter.Controls.Add(this.btnLogout);
            this.panelUserFooter.Controls.Add(this.lblFooterRole);
            this.panelUserFooter.Controls.Add(this.lblFooterUser);
            this.panelUserFooter.Controls.Add(this.pnlFooterDivider);
            this.panelUserFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelUserFooter.Location = new System.Drawing.Point(0, 602);
            this.panelUserFooter.Name = "panelUserFooter";
            this.panelUserFooter.Size = new System.Drawing.Size(230, 118);
            this.panelUserFooter.TabIndex = 2;

            // 
            // pnlFooterDivider
            // 
            this.pnlFooterDivider.BackColor = System.Drawing.Color.FromArgb(20, 184, 166);
            this.pnlFooterDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFooterDivider.Location = new System.Drawing.Point(0, 0);
            this.pnlFooterDivider.Name = "pnlFooterDivider";
            this.pnlFooterDivider.Size = new System.Drawing.Size(230, 1);
            this.pnlFooterDivider.TabIndex = 0;

            // 
            // lblFooterUser
            // 
            this.lblFooterUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFooterUser.ForeColor = System.Drawing.Color.White;
            this.lblFooterUser.Location = new System.Drawing.Point(16, 14);
            this.lblFooterUser.Name = "lblFooterUser";
            this.lblFooterUser.Size = new System.Drawing.Size(198, 22);
            this.lblFooterUser.TabIndex = 1;
            this.lblFooterUser.Text = "username";

            // 
            // lblFooterRole
            // 
            this.lblFooterRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFooterRole.ForeColor = System.Drawing.Color.FromArgb(153, 246, 228);
            this.lblFooterRole.Location = new System.Drawing.Point(16, 36);
            this.lblFooterRole.Name = "lblFooterRole";
            this.lblFooterRole.Size = new System.Drawing.Size(198, 18);
            this.lblFooterRole.TabIndex = 2;
            this.lblFooterRole.Text = "Vai trò: [Admin]";

            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(153, 27, 27);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(16, 66);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(198, 36);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.panelMainContent);
            this.Controls.Add(this.panelTopHeader);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(1024, 620);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tạp hóa Tiện lợi Minh Khang - Hệ thống quản lý";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.panelSidebar.ResumeLayout(false);
            this.panelNav.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.pnlLogoIcon.ResumeLayout(false);
            this.panelUserFooter.ResumeLayout(false);
            this.panelTopHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Panel pnlLogoIcon;
        private System.Windows.Forms.Label lblLogoInitial;
        private System.Windows.Forms.Label lblLogoTitle;
        private System.Windows.Forms.Label lblLogoSub;
        private System.Windows.Forms.Panel panelNav;
        private System.Windows.Forms.Panel pnlActiveIndicator;
        private System.Windows.Forms.Button btnPOS;
        private System.Windows.Forms.Button btnCategory;
        private System.Windows.Forms.Button btnProduct;
        private System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnUserManage;
        private System.Windows.Forms.Panel panelUserFooter;
        private System.Windows.Forms.Panel pnlFooterDivider;
        private System.Windows.Forms.Label lblFooterUser;
        private System.Windows.Forms.Label lblFooterRole;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelTopHeader;
        private System.Windows.Forms.Panel pnlHeaderBorder;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Label lblUserGreeting;
        private System.Windows.Forms.Label lblRoleBadge;
        private System.Windows.Forms.Panel panelMainContent;
    }
}
