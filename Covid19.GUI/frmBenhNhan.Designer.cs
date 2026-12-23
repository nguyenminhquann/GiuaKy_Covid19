namespace Covid19.GUI
{
    partial class frmBenhNhan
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
            menuStrip1 = new MenuStrip();
            chứcNăngToolStripMenuItem = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuBieuDo = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            label1 = new Label();
            groupBox1 = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            cboLayNhiemTu = new ComboBox();
            txtGhiChu = new TextBox();
            cboTinhTrang = new ComboBox();
            txtTenBN = new TextBox();
            txtMaBN = new TextBox();
            btnCapNhat = new Button();
            btnThoat = new Button();
            dgvBenhNhan = new DataGridView();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { chứcNăngToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1110, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem
            // 
            chứcNăngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe, mnuBieuDo, mnuThoat });
            chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            chứcNăngToolStripMenuItem.Size = new Size(93, 24);
            chứcNăngToolStripMenuItem.Text = "Chức năng";
            // 
            // mnuThongKe
            // 
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.ShortcutKeys = Keys.Control | Keys.R;
            mnuThongKe.Size = new Size(255, 26);
            mnuThongKe.Text = "Thống Kê";
            mnuThongKe.Click += mnuThongKe_Click;
            // 
            // mnuBieuDo
            // 
            mnuBieuDo.Name = "mnuBieuDo";
            mnuBieuDo.ShortcutKeys = Keys.Control | Keys.T;
            mnuBieuDo.Size = new Size(255, 26);
            mnuBieuDo.Text = "Biểu đồ thống kê";
            mnuBieuDo.Click += mnuBieuDo_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(255, 26);
            mnuThoat.Text = "Thoát";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(273, 43);
            label1.Name = "label1";
            label1.Size = new Size(577, 38);
            label1.TabIndex = 1;
            label1.Text = "Thông Tin Ca Bệnh COVID-19 tại Việt Nam";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cboLayNhiemTu);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(cboTinhTrang);
            groupBox1.Controls.Add(txtTenBN);
            groupBox1.Controls.Add(txtMaBN);
            groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(44, 122);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(368, 413);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin bệnh nhân";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 364);
            label6.Name = "label6";
            label6.Size = new Size(126, 23);
            label6.TabIndex = 11;
            label6.Text = "Lây Nhiễm Từ:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 235);
            label5.Name = "label5";
            label5.Size = new Size(73, 23);
            label5.TabIndex = 10;
            label5.Text = "Ghi Chú";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 177);
            label4.Name = "label4";
            label4.Size = new Size(96, 23);
            label4.TabIndex = 9;
            label4.Text = "Tình Trạng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 125);
            label3.Name = "label3";
            label3.Size = new Size(66, 23);
            label3.TabIndex = 8;
            label3.Text = "Tên BN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 68);
            label2.Name = "label2";
            label2.Size = new Size(64, 23);
            label2.TabIndex = 7;
            label2.Text = "Mã BN";
            // 
            // cboLayNhiemTu
            // 
            cboLayNhiemTu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLayNhiemTu.FormattingEnabled = true;
            cboLayNhiemTu.Location = new Point(157, 356);
            cboLayNhiemTu.Name = "cboLayNhiemTu";
            cboLayNhiemTu.Size = new Size(151, 31);
            cboLayNhiemTu.TabIndex = 4;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(157, 232);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(190, 100);
            txtGhiChu.TabIndex = 3;
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(157, 177);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(151, 31);
            cboTinhTrang.TabIndex = 2;
            // 
            // txtTenBN
            // 
            txtTenBN.Location = new Point(157, 125);
            txtTenBN.Name = "txtTenBN";
            txtTenBN.Size = new Size(125, 30);
            txtTenBN.TabIndex = 1;
            // 
            // txtMaBN
            // 
            txtMaBN.Location = new Point(157, 68);
            txtMaBN.Name = "txtMaBN";
            txtMaBN.Size = new Size(190, 30);
            txtMaBN.TabIndex = 0;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(101, 541);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(94, 42);
            btnCapNhat.TabIndex = 5;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(260, 540);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 42);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // dgvBenhNhan
            // 
            dgvBenhNhan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBenhNhan.Location = new Point(430, 122);
            dgvBenhNhan.Name = "dgvBenhNhan";
            dgvBenhNhan.RowHeadersWidth = 51;
            dgvBenhNhan.Size = new Size(655, 461);
            dgvBenhNhan.TabIndex = 3;
            dgvBenhNhan.CellClick += dgvBenhNhan_CellClick;
            // 
            // frmBenhNhan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1110, 605);
            Controls.Add(dgvBenhNhan);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThoat);
            MainMenuStrip = menuStrip1;
            Name = "frmBenhNhan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thông tin bệnh nhân";
            Load += frmBenhNhan_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem chứcNăngToolStripMenuItem;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuBieuDo;
        private ToolStripMenuItem mnuThoat;
        private Label label1;
        private GroupBox groupBox1;
        private ComboBox cboLayNhiemTu;
        private TextBox txtGhiChu;
        private ComboBox cboTinhTrang;
        private TextBox txtTenBN;
        private TextBox txtMaBN;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnCapNhat;
        private Button btnThoat;
        private DataGridView dgvBenhNhan;
    }
}