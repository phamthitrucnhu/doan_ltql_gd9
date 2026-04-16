namespace QUANLYLICHLAMVIEC.Reports
{
    partial class frmThongKeLich
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            reportViewer2 = new Microsoft.Reporting.WinForms.ReportViewer();
            pnlFilter = new Panel();
            dtpNgayLoc = new DateTimePicker();
            btnLocLich = new Button();
            label1 = new Label();
            pnlFilter.SuspendLayout();
            SuspendLayout();
            // 
            // reportViewer1
            // 
            reportViewer1.Location = new Point(0, 0);
            reportViewer1.Name = "ReportViewer";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(396, 246);
            reportViewer1.TabIndex = 0;
            // 
            // reportViewer2
            // 
            reportViewer2.Location = new Point(0, 0);
            reportViewer2.Name = "ReportViewer";
            reportViewer2.ServerReport.BearerToken = null;
            reportViewer2.Size = new Size(396, 246);
            reportViewer2.TabIndex = 0;
            // 
            // pnlFilter
            // 
            pnlFilter.Controls.Add(label1);
            pnlFilter.Controls.Add(btnLocLich);
            pnlFilter.Controls.Add(dtpNgayLoc);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 0);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(800, 92);
            pnlFilter.TabIndex = 0;
            // 
            // dtpNgayLoc
            // 
            dtpNgayLoc.Location = new Point(172, 27);
            dtpNgayLoc.Name = "dtpNgayLoc";
            dtpNgayLoc.Size = new Size(250, 27);
            dtpNgayLoc.TabIndex = 0;
            // 
            // btnLocLich
            // 
            btnLocLich.Location = new Point(486, 25);
            btnLocLich.Name = "btnLocLich";
            btnLocLich.Size = new Size(94, 29);
            btnLocLich.TabIndex = 1;
            btnLocLich.Text = "Xem lịch";
            btnLocLich.UseVisualStyleBackColor = true;
            btnLocLich.Click += btnLocLich_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 34);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 2;
            label1.Text = "Chọn ngày";
            // 
            // frmThongKeLich
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlFilter);
            Name = "frmThongKeLich";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống Kê Lịch";
            Load += frmThongKeLich_Load;
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private QLLLVDataSet qlllvDataSet1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer2;
        private Panel pnlFilter;
        private Label label1;
        private Button btnLocLich;
        private DateTimePicker dtpNgayLoc;
    }
}