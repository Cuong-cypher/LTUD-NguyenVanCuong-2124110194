namespace MiniSupermarket.WinForms
{
    partial class FormLogin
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
            pnlBrand = new Panel();
            lblVersion = new Label();
            lblBrandDesc = new Label();
            pnlAccentLine = new Panel();
            lblBrandSub = new Label();
            lblBrandName = new Label();
            pnlLogoBadge = new Panel();
            lblLogoText = new Label();
            pnlForm = new Panel();
            lblFooterHint = new Label();
            btnLogin = new Button();
            lblError = new Label();
            chkShowPass = new CheckBox();
            pnlPassBox = new Panel();
            txtPass = new TextBox();
            lblPassCaption = new Label();
            pnlUserBox = new Panel();
            txtUser = new TextBox();
            lblUserCaption = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            btnClose = new Button();
            pnlBrand.SuspendLayout();
            pnlLogoBadge.SuspendLayout();
            pnlForm.SuspendLayout();
            pnlPassBox.SuspendLayout();
            pnlUserBox.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(15, 118, 110);
            pnlBrand.Controls.Add(lblVersion);
            pnlBrand.Controls.Add(lblBrandDesc);
            pnlBrand.Controls.Add(pnlAccentLine);
            pnlBrand.Controls.Add(lblBrandSub);
            pnlBrand.Controls.Add(lblBrandName);
            pnlBrand.Controls.Add(pnlLogoBadge);
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(320, 470);
            pnlBrand.TabIndex = 0;
            // 
            // lblVersion
            // 
            lblVersion.Font = new Font("Segoe UI", 8.5F);
            lblVersion.ForeColor = Color.FromArgb(153, 246, 228);
            lblVersion.Location = new Point(20, 430);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(280, 22);
            lblVersion.TabIndex = 5;
            lblVersion.Text = "© 2026 Minh Khang Store  •  v1.0";
            lblVersion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBrandDesc
            // 
            lblBrandDesc.Font = new Font("Segoe UI", 9.5F);
            lblBrandDesc.ForeColor = Color.FromArgb(226, 232, 240);
            lblBrandDesc.Location = new Point(34, 304);
            lblBrandDesc.Name = "lblBrandDesc";
            lblBrandDesc.Size = new Size(252, 54);
            lblBrandDesc.TabIndex = 4;
            lblBrandDesc.Text = "Hệ thống quản lý bán hàng,\nkho hàng và hóa đơn nội bộ";
            lblBrandDesc.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnlAccentLine
            // 
            pnlAccentLine.BackColor = Color.FromArgb(245, 158, 11);
            pnlAccentLine.Location = new Point(130, 282);
            pnlAccentLine.Name = "pnlAccentLine";
            pnlAccentLine.Size = new Size(60, 4);
            pnlAccentLine.TabIndex = 3;
            // 
            // lblBrandSub
            // 
            lblBrandSub.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblBrandSub.ForeColor = Color.FromArgb(204, 251, 241);
            lblBrandSub.Location = new Point(20, 244);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(280, 24);
            lblBrandSub.TabIndex = 2;
            lblBrandSub.Text = "TẠP HÓA TIỆN LỢI";
            lblBrandSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBrandName
            // 
            lblBrandName.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBrandName.ForeColor = Color.White;
            lblBrandName.Location = new Point(20, 206);
            lblBrandName.Name = "lblBrandName";
            lblBrandName.Size = new Size(280, 38);
            lblBrandName.TabIndex = 1;
            lblBrandName.Text = "MINH KHANG";
            lblBrandName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLogoBadge
            // 
            pnlLogoBadge.BackColor = Color.FromArgb(245, 158, 11);
            pnlLogoBadge.Controls.Add(lblLogoText);
            pnlLogoBadge.Location = new Point(116, 95);
            pnlLogoBadge.Name = "pnlLogoBadge";
            pnlLogoBadge.Size = new Size(88, 88);
            pnlLogoBadge.TabIndex = 0;
            // 
            // lblLogoText
            // 
            lblLogoText.Dock = DockStyle.Fill;
            lblLogoText.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblLogoText.ForeColor = Color.White;
            lblLogoText.Location = new Point(0, 0);
            lblLogoText.Name = "lblLogoText";
            lblLogoText.Size = new Size(88, 88);
            lblLogoText.TabIndex = 0;
            lblLogoText.Text = "MK";
            lblLogoText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(lblFooterHint);
            pnlForm.Controls.Add(btnLogin);
            pnlForm.Controls.Add(lblError);
            pnlForm.Controls.Add(chkShowPass);
            pnlForm.Controls.Add(pnlPassBox);
            pnlForm.Controls.Add(lblPassCaption);
            pnlForm.Controls.Add(pnlUserBox);
            pnlForm.Controls.Add(lblUserCaption);
            pnlForm.Controls.Add(lblSubtitle);
            pnlForm.Controls.Add(lblTitle);
            pnlForm.Controls.Add(btnClose);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(320, 0);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(460, 470);
            pnlForm.TabIndex = 1;
            // 
            // lblFooterHint
            // 
            lblFooterHint.Font = new Font("Segoe UI", 8.5F);
            lblFooterHint.ForeColor = Color.FromArgb(148, 163, 184);
            lblFooterHint.Location = new Point(52, 424);
            lblFooterHint.Name = "lblFooterHint";
            lblFooterHint.Size = new Size(356, 22);
            lblFooterHint.TabIndex = 10;
            lblFooterHint.Text = "Liên hệ quản lý cửa hàng nếu bạn quên mật khẩu";
            lblFooterHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(15, 118, 110);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(13, 93, 86);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(52, 358);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(356, 46);
            btnLogin.TabIndex = 9;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(52, 330);
            lblError.Name = "lblError";
            lblError.Size = new Size(356, 22);
            lblError.TabIndex = 8;
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chkShowPass
            // 
            chkShowPass.AutoSize = true;
            chkShowPass.Cursor = Cursors.Hand;
            chkShowPass.Font = new Font("Segoe UI", 9F);
            chkShowPass.ForeColor = Color.FromArgb(71, 85, 105);
            chkShowPass.Location = new Point(52, 306);
            chkShowPass.Name = "chkShowPass";
            chkShowPass.Size = new Size(104, 19);
            chkShowPass.TabIndex = 7;
            chkShowPass.Text = "Hiện mật khẩu";
            chkShowPass.UseVisualStyleBackColor = true;
            chkShowPass.CheckedChanged += chkShowPass_CheckedChanged;
            // 
            // pnlPassBox
            // 
            pnlPassBox.BackColor = Color.FromArgb(248, 250, 252);
            pnlPassBox.Controls.Add(txtPass);
            pnlPassBox.Location = new Point(52, 252);
            pnlPassBox.Name = "pnlPassBox";
            pnlPassBox.Padding = new Padding(12, 10, 12, 8);
            pnlPassBox.Size = new Size(356, 44);
            pnlPassBox.TabIndex = 5;
            // 
            // txtPass
            // 
            txtPass.BackColor = Color.FromArgb(248, 250, 252);
            txtPass.BorderStyle = BorderStyle.None;
            txtPass.Dock = DockStyle.Fill;
            txtPass.Font = new Font("Segoe UI", 11F);
            txtPass.ForeColor = Color.FromArgb(15, 23, 42);
            txtPass.Location = new Point(12, 10);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '●';
            txtPass.PlaceholderText = "Nhập mật khẩu";
            txtPass.Size = new Size(332, 20);
            txtPass.TabIndex = 0;
            // 
            // lblPassCaption
            // 
            lblPassCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassCaption.ForeColor = Color.FromArgb(51, 65, 85);
            lblPassCaption.Location = new Point(52, 228);
            lblPassCaption.Name = "lblPassCaption";
            lblPassCaption.Size = new Size(200, 20);
            lblPassCaption.TabIndex = 4;
            lblPassCaption.Text = "Mật khẩu";
            // 
            // pnlUserBox
            // 
            pnlUserBox.BackColor = Color.FromArgb(248, 250, 252);
            pnlUserBox.Controls.Add(txtUser);
            pnlUserBox.Location = new Point(52, 168);
            pnlUserBox.Name = "pnlUserBox";
            pnlUserBox.Padding = new Padding(12, 10, 12, 8);
            pnlUserBox.Size = new Size(356, 44);
            pnlUserBox.TabIndex = 3;
            // 
            // txtUser
            // 
            txtUser.BackColor = Color.FromArgb(248, 250, 252);
            txtUser.BorderStyle = BorderStyle.None;
            txtUser.Dock = DockStyle.Fill;
            txtUser.Font = new Font("Segoe UI", 11F);
            txtUser.ForeColor = Color.FromArgb(15, 23, 42);
            txtUser.Location = new Point(12, 10);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "Tên đăng nhập";
            txtUser.Size = new Size(332, 20);
            txtUser.TabIndex = 0;
            // 
            // lblUserCaption
            // 
            lblUserCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserCaption.ForeColor = Color.FromArgb(51, 65, 85);
            lblUserCaption.Location = new Point(52, 144);
            lblUserCaption.Name = "lblUserCaption";
            lblUserCaption.Size = new Size(200, 20);
            lblUserCaption.TabIndex = 2;
            lblUserCaption.Text = "Tài khoản";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(52, 95);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(360, 22);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Nhập tài khoản nhân viên hoặc quản lý để bắt đầu";
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(50, 56);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(360, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Đăng nhập hệ thống";
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(100, 116, 139);
            btnClose.Location = new Point(412, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(36, 32);
            btnClose.TabIndex = 6;
            btnClose.TabStop = false;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // FormLogin
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(780, 470);
            Controls.Add(pnlForm);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Tạp hóa Tiện lợi Minh Khang";
            pnlBrand.ResumeLayout(false);
            pnlLogoBadge.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            pnlPassBox.ResumeLayout(false);
            pnlPassBox.PerformLayout();
            pnlUserBox.ResumeLayout(false);
            pnlUserBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Panel pnlLogoBadge;
        private System.Windows.Forms.Label lblLogoText;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Panel pnlAccentLine;
        private System.Windows.Forms.Label lblBrandDesc;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUserCaption;
        private System.Windows.Forms.Panel pnlUserBox;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPassCaption;
        private System.Windows.Forms.Panel pnlPassBox;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.CheckBox chkShowPass;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblFooterHint;
    }
}
