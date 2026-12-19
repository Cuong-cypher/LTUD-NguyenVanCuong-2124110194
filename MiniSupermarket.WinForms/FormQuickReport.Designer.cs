namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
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
            this.pnlRoot = new System.Windows.Forms.Panel();
            this.pnlOrdersCard = new System.Windows.Forms.Panel();
            this.dgvDayOrders = new System.Windows.Forms.DataGridView();
            this.pnlOrdersHeader = new System.Windows.Forms.Panel();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.pnlSpacer2 = new System.Windows.Forms.Panel();
            this.tblKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKpiOrders = new System.Windows.Forms.Panel();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.lblKpiOrdersTitle = new System.Windows.Forms.Label();
            this.pnlAccentOrders = new System.Windows.Forms.Panel();
            this.pnlKpiRevenue = new System.Windows.Forms.Panel();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblKpiRevenueTitle = new System.Windows.Forms.Label();
            this.pnlAccentRevenue = new System.Windows.Forms.Panel();
            this.pnlKpiBestSeller = new System.Windows.Forms.Panel();
            this.lblBestSeller = new System.Windows.Forms.Label();
            this.lblKpiBestTitle = new System.Windows.Forms.Label();
            this.pnlAccentBest = new System.Windows.Forms.Panel();
            this.pnlSpacer1 = new System.Windows.Forms.Panel();
            this.pnlFilterCard = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.dtpReportDate = new System.Windows.Forms.DateTimePicker();
            this.lblDateCaption = new System.Windows.Forms.Label();
            this.pnlRoot.SuspendLayout();
            this.pnlOrdersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDayOrders)).BeginInit();
            this.pnlOrdersHeader.SuspendLayout();
            this.tblKpi.SuspendLayout();
            this.pnlKpiOrders.SuspendLayout();
            this.pnlKpiRevenue.SuspendLayout();
            this.pnlKpiBestSeller.SuspendLayout();
            this.pnlFilterCard.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlRoot
            // 
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlRoot.Controls.Add(this.pnlOrdersCard);
            this.pnlRoot.Controls.Add(this.pnlSpacer2);
            this.pnlRoot.Controls.Add(this.tblKpi);
            this.pnlRoot.Controls.Add(this.pnlSpacer1);
            this.pnlRoot.Controls.Add(this.pnlFilterCard);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Location = new System.Drawing.Point(0, 0);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(20);
            this.pnlRoot.Size = new System.Drawing.Size(1020, 640);
            this.pnlRoot.TabIndex = 0;

            // 
            // pnlFilterCard
            // 
            this.pnlFilterCard.BackColor = System.Drawing.Color.White;
            this.pnlFilterCard.Controls.Add(this.lblStatus);
            this.pnlFilterCard.Controls.Add(this.btnRunReport);
            this.pnlFilterCard.Controls.Add(this.dtpReportDate);
            this.pnlFilterCard.Controls.Add(this.lblDateCaption);
            this.pnlFilterCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterCard.Location = new System.Drawing.Point(20, 20);
            this.pnlFilterCard.Name = "pnlFilterCard";
            this.pnlFilterCard.Size = new System.Drawing.Size(980, 72);
            this.pnlFilterCard.TabIndex = 0;

            // 
            // lblDateCaption
            // 
            this.lblDateCaption.AutoSize = true;
            this.lblDateCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDateCaption.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblDateCaption.Location = new System.Drawing.Point(20, 26);
            this.lblDateCaption.Name = "lblDateCaption";
            this.lblDateCaption.Size = new System.Drawing.Size(128, 17);
            this.lblDateCaption.TabIndex = 0;
            this.lblDateCaption.Text = "Chọn ngày báo cáo:";

            // 
            // dtpReportDate
            // 
            this.dtpReportDate.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReportDate.Location = new System.Drawing.Point(162, 21);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.Size = new System.Drawing.Size(160, 26);
            this.dtpReportDate.TabIndex = 1;

            // 
            // btnRunReport
            // 
            this.btnRunReport.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnRunReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRunReport.FlatAppearance.BorderSize = 0;
            this.btnRunReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(13, 93, 86);
            this.btnRunReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRunReport.ForeColor = System.Drawing.Color.White;
            this.btnRunReport.Location = new System.Drawing.Point(340, 17);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new System.Drawing.Size(136, 36);
            this.btnRunReport.TabIndex = 2;
            this.btnRunReport.Text = "Xem báo cáo";
            this.btnRunReport.UseVisualStyleBackColor = false;
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);

            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStatus.Location = new System.Drawing.Point(680, 24);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(280, 22);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // pnlSpacer1
            // 
            this.pnlSpacer1.BackColor = System.Drawing.Color.Transparent;
            this.pnlSpacer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer1.Location = new System.Drawing.Point(20, 92);
            this.pnlSpacer1.Name = "pnlSpacer1";
            this.pnlSpacer1.Size = new System.Drawing.Size(980, 16);
            this.pnlSpacer1.TabIndex = 1;

            // 
            // tblKpi (3 thẻ KPI nổi bật)
            // 
            this.tblKpi.ColumnCount = 3;
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tblKpi.Controls.Add(this.pnlKpiOrders, 0, 0);
            this.tblKpi.Controls.Add(this.pnlKpiRevenue, 1, 0);
            this.tblKpi.Controls.Add(this.pnlKpiBestSeller, 2, 0);
            this.tblKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblKpi.Location = new System.Drawing.Point(20, 108);
            this.tblKpi.Name = "tblKpi";
            this.tblKpi.RowCount = 1;
            this.tblKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblKpi.Size = new System.Drawing.Size(980, 130);
            this.tblKpi.TabIndex = 2;

            // 
            // pnlKpiOrders (Thẻ 1: Tổng số hóa đơn)
            // 
            this.pnlKpiOrders.BackColor = System.Drawing.Color.FromArgb(254, 243, 199);
            this.pnlKpiOrders.Controls.Add(this.lblTotalOrders);
            this.pnlKpiOrders.Controls.Add(this.lblKpiOrdersTitle);
            this.pnlKpiOrders.Controls.Add(this.pnlAccentOrders);
            this.pnlKpiOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiOrders.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlKpiOrders.Name = "pnlKpiOrders";
            this.pnlKpiOrders.TabIndex = 0;

            this.pnlAccentOrders.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnlAccentOrders.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccentOrders.Size = new System.Drawing.Size(286, 6);

            this.lblKpiOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(146, 64, 14);
            this.lblKpiOrdersTitle.Location = new System.Drawing.Point(20, 24);
            this.lblKpiOrdersTitle.Size = new System.Drawing.Size(246, 22);
            this.lblKpiOrdersTitle.Text = "TỔNG SỐ HÓA ĐƠN";

            this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrders.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.lblTotalOrders.Location = new System.Drawing.Point(18, 52);
            this.lblTotalOrders.Size = new System.Drawing.Size(250, 52);
            this.lblTotalOrders.Text = "0";

            // 
            // pnlKpiRevenue (Thẻ 2: Tổng doanh thu)
            // 
            this.pnlKpiRevenue.BackColor = System.Drawing.Color.FromArgb(204, 251, 241);
            this.pnlKpiRevenue.Controls.Add(this.lblTotalRevenue);
            this.pnlKpiRevenue.Controls.Add(this.lblKpiRevenueTitle);
            this.pnlKpiRevenue.Controls.Add(this.pnlAccentRevenue);
            this.pnlKpiRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiRevenue.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.pnlKpiRevenue.Name = "pnlKpiRevenue";
            this.pnlKpiRevenue.TabIndex = 1;

            this.pnlAccentRevenue.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.pnlAccentRevenue.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccentRevenue.Size = new System.Drawing.Size(327, 6);

            this.lblKpiRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.lblKpiRevenueTitle.Location = new System.Drawing.Point(20, 24);
            this.lblKpiRevenueTitle.Size = new System.Drawing.Size(287, 22);
            this.lblKpiRevenueTitle.Text = "TỔNG DOANH THU";

            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblTotalRevenue.Location = new System.Drawing.Point(18, 54);
            this.lblTotalRevenue.Size = new System.Drawing.Size(291, 52);
            this.lblTotalRevenue.Text = "0 đ";

            // 
            // pnlKpiBestSeller (Thẻ 3: Mặt hàng bán chạy nhất)
            // 
            this.pnlKpiBestSeller.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.pnlKpiBestSeller.Controls.Add(this.lblBestSeller);
            this.pnlKpiBestSeller.Controls.Add(this.lblKpiBestTitle);
            this.pnlKpiBestSeller.Controls.Add(this.pnlAccentBest);
            this.pnlKpiBestSeller.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiBestSeller.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlKpiBestSeller.Name = "pnlKpiBestSeller";
            this.pnlKpiBestSeller.TabIndex = 2;

            this.pnlAccentBest.BackColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.pnlAccentBest.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccentBest.Size = new System.Drawing.Size(335, 6);

            this.lblKpiBestTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiBestTitle.ForeColor = System.Drawing.Color.FromArgb(7, 89, 133);
            this.lblKpiBestTitle.Location = new System.Drawing.Point(20, 24);
            this.lblKpiBestTitle.Size = new System.Drawing.Size(295, 22);
            this.lblKpiBestTitle.Text = "MẶT HÀNG BÁN CHẠY NHẤT";

            this.lblBestSeller.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblBestSeller.ForeColor = System.Drawing.Color.FromArgb(3, 105, 161);
            this.lblBestSeller.Location = new System.Drawing.Point(18, 52);
            this.lblBestSeller.Size = new System.Drawing.Size(299, 58);
            this.lblBestSeller.Text = "Chưa có dữ liệu";

            // 
            // pnlSpacer2
            // 
            this.pnlSpacer2.BackColor = System.Drawing.Color.Transparent;
            this.pnlSpacer2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer2.Location = new System.Drawing.Point(20, 238);
            this.pnlSpacer2.Name = "pnlSpacer2";
            this.pnlSpacer2.Size = new System.Drawing.Size(980, 16);
            this.pnlSpacer2.TabIndex = 3;

            // 
            // pnlOrdersCard
            // 
            this.pnlOrdersCard.BackColor = System.Drawing.Color.White;
            this.pnlOrdersCard.Controls.Add(this.dgvDayOrders);
            this.pnlOrdersCard.Controls.Add(this.pnlOrdersHeader);
            this.pnlOrdersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrdersCard.Location = new System.Drawing.Point(20, 254);
            this.pnlOrdersCard.Name = "pnlOrdersCard";
            this.pnlOrdersCard.Padding = new System.Windows.Forms.Padding(20, 0, 20, 20);
            this.pnlOrdersCard.Size = new System.Drawing.Size(980, 366);
            this.pnlOrdersCard.TabIndex = 4;

            this.pnlOrdersHeader.Controls.Add(this.lblOrdersTitle);
            this.pnlOrdersHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrdersHeader.Size = new System.Drawing.Size(940, 48);

            this.lblOrdersTitle.AutoSize = true;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOrdersTitle.Location = new System.Drawing.Point(0, 14);
            this.lblOrdersTitle.Text = "Chi tiết hóa đơn trong ngày";

            this.dgvDayOrders.AllowUserToAddRows = false;
            this.dgvDayOrders.AllowUserToDeleteRows = false;
            this.dgvDayOrders.AllowUserToResizeRows = false;
            this.dgvDayOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDayOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvDayOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDayOrders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDayOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDayOrders.ColumnHeadersHeight = 40;
            this.dgvDayOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDayOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDayOrders.EnableHeadersVisualStyles = false;
            this.dgvDayOrders.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvDayOrders.MultiSelect = false;
            this.dgvDayOrders.Name = "dgvDayOrders";
            this.dgvDayOrders.ReadOnly = true;
            this.dgvDayOrders.RowHeadersVisible = false;
            this.dgvDayOrders.RowTemplate.Height = 36;
            this.dgvDayOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // 
            // FormQuickReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1020, 640);
            this.Controls.Add(this.pnlRoot);
            this.Name = "FormQuickReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo doanh thu nhanh";
            this.Load += new System.EventHandler(this.FormQuickReport_Load);
            this.pnlRoot.ResumeLayout(false);
            this.pnlOrdersCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDayOrders)).EndInit();
            this.pnlOrdersHeader.ResumeLayout(false);
            this.pnlOrdersHeader.PerformLayout();
            this.tblKpi.ResumeLayout(false);
            this.pnlKpiOrders.ResumeLayout(false);
            this.pnlKpiRevenue.ResumeLayout(false);
            this.pnlKpiBestSeller.ResumeLayout(false);
            this.pnlFilterCard.ResumeLayout(false);
            this.pnlFilterCard.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlFilterCard;
        private System.Windows.Forms.Label lblDateCaption;
        private System.Windows.Forms.DateTimePicker dtpReportDate;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlSpacer1;
        private System.Windows.Forms.TableLayoutPanel tblKpi;
        private System.Windows.Forms.Panel pnlKpiOrders;
        private System.Windows.Forms.Panel pnlAccentOrders;
        private System.Windows.Forms.Label lblKpiOrdersTitle;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Panel pnlKpiRevenue;
        private System.Windows.Forms.Panel pnlAccentRevenue;
        private System.Windows.Forms.Label lblKpiRevenueTitle;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Panel pnlKpiBestSeller;
        private System.Windows.Forms.Panel pnlAccentBest;
        private System.Windows.Forms.Label lblKpiBestTitle;
        private System.Windows.Forms.Label lblBestSeller;
        private System.Windows.Forms.Panel pnlSpacer2;
        private System.Windows.Forms.Panel pnlOrdersCard;
        private System.Windows.Forms.Panel pnlOrdersHeader;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.DataGridView dgvDayOrders;
    }
}
