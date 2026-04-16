namespace QUANLYLICHLAMVIEC.Reports
{
    partial class frmThongKeLuong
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
            pnlFilter = new Panel();
            label1 = new Label();
            btnLoc = new Button();
            label2 = new Label();
            numThang = new NumericUpDown();
            numNam = new NumericUpDown();
            pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            SuspendLayout();
            // 
            // pnlFilter
            // 
            pnlFilter.Controls.Add(numNam);
            pnlFilter.Controls.Add(numThang);
            pnlFilter.Controls.Add(label2);
            pnlFilter.Controls.Add(btnLoc);
            pnlFilter.Controls.Add(label1);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 0);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(800, 88);
            pnlFilter.TabIndex = 0;
            pnlFilter.Paint += pnlFilter_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 0;
            label1.Text = "Chọn tháng:";
            // 
            // btnLoc
            // 
            btnLoc.Location = new Point(634, 26);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(94, 29);
            btnLoc.TabIndex = 2;
            btnLoc.Text = "Lọc dữ liệu";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(339, 26);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 4;
            label2.Text = "Chọn năm:";
            // 
            // numThang
            // 
            numThang.Location = new Point(149, 24);
            numThang.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numThang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numThang.Name = "numThang";
            numThang.Size = new Size(150, 27);
            numThang.TabIndex = 5;
            numThang.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numNam
            // 
            numNam.Location = new Point(426, 24);
            numNam.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
            numNam.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            numNam.Name = "numNam";
            numNam.Size = new Size(150, 27);
            numNam.TabIndex = 6;
            numNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // frmThongKeLuong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlFilter);
            Name = "frmThongKeLuong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ThongKeLuong";
            Load += frmThongKeLuong_Load;
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFilter;
        private Label label2;
        private Button btnLoc;
        private Label label1;
        private NumericUpDown numNam;
        private NumericUpDown numThang;
    }
}