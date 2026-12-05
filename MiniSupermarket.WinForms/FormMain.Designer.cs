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
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnForm1 = new System.Windows.Forms.Button();
            this.btnForm2 = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 128, 128);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(320, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CHỌN CHỨC NĂNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // btnForm1 (Nút 1: Quản lý Nhóm hàng)
            // 
            this.btnForm1.BackColor = System.Drawing.Color.FromArgb(0, 128, 128);
            this.btnForm1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnForm1.FlatAppearance.BorderSize = 0;
            this.btnForm1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnForm1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnForm1.ForeColor = System.Drawing.Color.White;
            this.btnForm1.Location = new System.Drawing.Point(40, 75);
            this.btnForm1.Name = "btnForm1";
            this.btnForm1.Size = new System.Drawing.Size(280, 45);
            this.btnForm1.TabIndex = 1;
            this.btnForm1.Text = "Quản lý Nhóm hàng";
            this.btnForm1.UseVisualStyleBackColor = false;
            this.btnForm1.Click += new System.EventHandler(this.btnForm1_Click);

            // 
            // btnForm2 (Nút 2: Form thứ 2 của bạn)
            // 
            this.btnForm2.BackColor = System.Drawing.Color.FromArgb(0, 128, 128);
            this.btnForm2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnForm2.FlatAppearance.BorderSize = 0;
            this.btnForm2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnForm2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnForm2.ForeColor = System.Drawing.Color.White;
            this.btnForm2.Location = new System.Drawing.Point(40, 135);
            this.btnForm2.Name = "btnForm2";
            this.btnForm2.Size = new System.Drawing.Size(280, 45);
            this.btnForm2.TabIndex = 2;
            this.btnForm2.Text = "Quản lý khách hàng";
            this.btnForm2.UseVisualStyleBackColor = false;
            this.btnForm2.Click += new System.EventHandler(this.btnForm2_Click);

            // 
            // FormMain
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(360, 220);
            this.Controls.Add(this.btnForm2);
            this.Controls.Add(this.btnForm1);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu chính";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnForm1;
        private System.Windows.Forms.Button btnForm2;
    }
}
