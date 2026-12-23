namespace Covid19.GUI
{
    partial class frmBieuDo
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
            pnlBottom = new System.Windows.Forms.Panel();
            btnLuuAnh = new System.Windows.Forms.Button();
            tabBieuDo = new System.Windows.Forms.TabControl();
            tabCot = new System.Windows.Forms.TabPage();
            tabTron = new System.Windows.Forms.TabPage();
            pnlBottom.SuspendLayout();
            tabBieuDo.SuspendLayout();
            SuspendLayout();

            // pnlBottom
            pnlBottom.Controls.Add(btnLuuAnh);
            pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlBottom.Location = new System.Drawing.Point(0, 512);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new System.Drawing.Size(850, 48);
            pnlBottom.TabIndex = 0;

            // btnLuuAnh
            btnLuuAnh.Location = new System.Drawing.Point(12, 9);
            btnLuuAnh.Name = "btnLuuAnh";
            btnLuuAnh.Size = new System.Drawing.Size(110, 30);
            btnLuuAnh.TabIndex = 0;
            btnLuuAnh.Text = "Lưu ảnh";
            btnLuuAnh.UseVisualStyleBackColor = true;
            btnLuuAnh.Click += btnLuuAnh_Click;

            // tabBieuDo
            tabBieuDo.Controls.Add(tabCot);
            tabBieuDo.Controls.Add(tabTron);
            tabBieuDo.Dock = System.Windows.Forms.DockStyle.Fill;
            tabBieuDo.Location = new System.Drawing.Point(0, 0);
            tabBieuDo.Name = "tabBieuDo";
            tabBieuDo.SelectedIndex = 0;
            tabBieuDo.Size = new System.Drawing.Size(850, 512);
            tabBieuDo.TabIndex = 1;

            // tabCot
            tabCot.Location = new System.Drawing.Point(4, 24);
            tabCot.Name = "tabCot";
            tabCot.Padding = new System.Windows.Forms.Padding(3);
            tabCot.Size = new System.Drawing.Size(842, 484);
            tabCot.TabIndex = 0;
            tabCot.Text = "Biểu đồ theo Tình trạng";
            tabCot.UseVisualStyleBackColor = true;

            // tabTron
            tabTron.Location = new System.Drawing.Point(4, 24);
            tabTron.Name = "tabTron";
            tabTron.Padding = new System.Windows.Forms.Padding(3);
            tabTron.Size = new System.Drawing.Size(842, 484);
            tabTron.TabIndex = 1;
            tabTron.Text = "Biểu đồ tỉ lệ nhóm F";
            tabTron.UseVisualStyleBackColor = true;

            // frmBieuDo
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(850, 560);
            Controls.Add(tabBieuDo);
            Controls.Add(pnlBottom);
            Name = "frmBieuDo";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Biểu đồ thống kê";
            Load += frmBieuDo_Load;
            pnlBottom.ResumeLayout(false);
            tabBieuDo.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBottom = null!;
        private System.Windows.Forms.Button btnLuuAnh = null!;
        private System.Windows.Forms.TabControl tabBieuDo = null!;
        private System.Windows.Forms.TabPage tabCot = null!;
        private System.Windows.Forms.TabPage tabTron = null!;
    }
}