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

        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnForm1 = new Button();
            btnForm2 = new Button();
            btnForm3 = new Button();
            btnForm4 = new Button();
            btnForm5 = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 128, 128);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(320, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CHỌN CHỨC NĂNG";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnForm1
            // 
            btnForm1.BackColor = Color.FromArgb(0, 128, 128);
            btnForm1.Cursor = Cursors.Hand;
            btnForm1.FlatAppearance.BorderSize = 0;
            btnForm1.FlatStyle = FlatStyle.Flat;
            btnForm1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnForm1.ForeColor = Color.White;
            btnForm1.Location = new Point(40, 75);
            btnForm1.Name = "btnForm1";
            btnForm1.Size = new Size(280, 45);
            btnForm1.TabIndex = 1;
            btnForm1.Text = "Quản lý danh mục";
            btnForm1.UseVisualStyleBackColor = false;
            btnForm1.Click += btnForm1_Click;
            // 
            // btnForm2
            // 
            btnForm2.BackColor = Color.FromArgb(0, 128, 128);
            btnForm2.Cursor = Cursors.Hand;
            btnForm2.FlatAppearance.BorderSize = 0;
            btnForm2.FlatStyle = FlatStyle.Flat;
            btnForm2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnForm2.ForeColor = Color.White;
            btnForm2.Location = new Point(40, 135);
            btnForm2.Name = "btnForm2";
            btnForm2.Size = new Size(280, 45);
            btnForm2.TabIndex = 2;
            btnForm2.Text = "Quản lý khách hàng";
            btnForm2.UseVisualStyleBackColor = false;
            btnForm2.Click += btnForm2_Click;
            // 
            // btnForm3
            // 
            btnForm3.BackColor = Color.FromArgb(0, 128, 128);
            btnForm3.Cursor = Cursors.Hand;
            btnForm3.FlatAppearance.BorderSize = 0;
            btnForm3.FlatStyle = FlatStyle.Flat;
            btnForm3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnForm3.ForeColor = Color.White;
            btnForm3.Location = new Point(40, 195);
            btnForm3.Name = "btnForm3";
            btnForm3.Size = new Size(280, 45);
            btnForm3.TabIndex = 3;
            btnForm3.Text = "Quản lý sản phẩm";
            btnForm3.UseVisualStyleBackColor = false;
            btnForm3.Click += btnForm3_Click;
            // 
            // btnForm4
            // 
            btnForm4.BackColor = Color.FromArgb(0, 128, 128);
            btnForm4.Cursor = Cursors.Hand;
            btnForm4.FlatAppearance.BorderSize = 0;
            btnForm4.FlatStyle = FlatStyle.Flat;
            btnForm4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnForm4.ForeColor = Color.White;
            btnForm4.Location = new Point(40, 255);
            btnForm4.Name = "btnForm4";
            btnForm4.Size = new Size(280, 45);
            btnForm4.TabIndex = 4;
            btnForm4.Text = "Bán hàng & Hóa đơn";
            btnForm4.UseVisualStyleBackColor = false;
            btnForm4.Click += btnForm4_Click;
            // 
            // btnForm5
            // 
            btnForm5.BackColor = Color.FromArgb(0, 128, 128);
            btnForm5.Cursor = Cursors.Hand;
            btnForm5.FlatAppearance.BorderSize = 0;
            btnForm5.FlatStyle = FlatStyle.Flat;
            btnForm5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnForm5.ForeColor = Color.White;
            btnForm5.Location = new Point(40, 315);
            btnForm5.Name = "btnForm5";
            btnForm5.Size = new Size(280, 45);
            btnForm5.TabIndex = 5;
            btnForm5.Text = "Quản lý tài khoản";
            btnForm5.UseVisualStyleBackColor = false;
            btnForm5.Click += btnForm5_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(200, 50, 50);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(40, 375);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(280, 45);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // FormMain
            // 
            BackColor = Color.White;
            ClientSize = new Size(360, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnForm5);
            Controls.Add(btnForm4);
            Controls.Add(btnForm3);
            Controls.Add(btnForm2);
            Controls.Add(btnForm1);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu chính";
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnForm1;
        private System.Windows.Forms.Button btnForm2;
        private System.Windows.Forms.Button btnForm3;
        private System.Windows.Forms.Button btnForm4;
        private System.Windows.Forms.Button btnForm5;
        private System.Windows.Forms.Button btnLogout;
    }
}