using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Covid19.BLL;

namespace Covid19.GUI
{
    public partial class frmBenhNhan : Form
    {
        private readonly TinhTrangBLL _tinhTrangBLL = new();
        private readonly BenhNhanBLL _benhNhanBLL = new();

        public frmBenhNhan()
        {
            InitializeComponent();
        }

        private void frmBenhNhan_Load(object sender, EventArgs e)
        {
            CauHinhGrid();
            TaiComboBoxTinhTrang();
            TaiComboBoxLayNhiemTu();
            TaiDanhSachBenhNhan();
            DatLaiMacDinh();
        }

        private void CauHinhGrid()
        {
            dgvBenhNhan.AutoGenerateColumns = false;
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.AllowUserToAddRows = false;
            dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenhNhan.MultiSelect = false;
            dgvBenhNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvBenhNhan.Columns.Clear();
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaBN", HeaderText = "Mã BN", FillWeight = 18 });
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenBN", HeaderText = "Tên BN", FillWeight = 38 });
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenTinhTrang", HeaderText = "Tình Trạng", FillWeight = 26 });
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "F", HeaderText = "F", FillWeight = 18 });
        }

        private void TaiComboBoxTinhTrang()
        {
            cboTinhTrang.DataSource = _tinhTrangBLL.LayTatCa();
            cboTinhTrang.DisplayMember = "TenTT";
            cboTinhTrang.ValueMember = "MaTT";
        }

        private void TaiComboBoxLayNhiemTu()
        {
            var dsMa = new List<string> { "" }; // Dòng đầu tiên để trống
            foreach (var bn in _benhNhanBLL.LayTatCa())
            {
                dsMa.Add(bn.MaBN);
            }
            cboLayNhiemTu.DataSource = dsMa;
        }

        private void TaiDanhSachBenhNhan()
        {
            dgvBenhNhan.DataSource = null;
            dgvBenhNhan.DataSource = _benhNhanBLL.LayDanhSachHienThi();
        }

        private void DatLaiMacDinh()
        {
            txtMaBN.Clear();
            txtTenBN.Clear();
            txtGhiChu.Clear();
            if (cboTinhTrang.Items.Count > 0) cboTinhTrang.SelectedIndex = 0;
            if (cboLayNhiemTu.Items.Count > 0) cboLayNhiemTu.SelectedIndex = 0;
            dgvBenhNhan.ClearSelection();
            txtMaBN.Focus();
        }

        private void dgvBenhNhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvBenhNhan.Rows[e.RowIndex].DataBoundItem is BenhNhanHienThiDTO bn)
            {
                txtMaBN.Text = bn.MaBN;
                txtTenBN.Text = bn.TenBN;
                cboTinhTrang.SelectedValue = bn.MaTT;
                txtGhiChu.Text = bn.GhiChu ?? "";
                cboLayNhiemTu.SelectedItem = string.IsNullOrWhiteSpace(bn.BNTXG) ? "" : bn.BNTXG;
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                int maTT = cboTinhTrang.SelectedValue is int val ? val : 0;
                string? bntxg = cboLayNhiemTu.SelectedItem?.ToString();

                _benhNhanBLL.LuuBenhNhan(txtMaBN.Text, txtTenBN.Text, maTT, txtGhiChu.Text, bntxg);

                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiComboBoxLayNhiemTu();
                TaiDanhSachBenhNhan();
                DatLaiMacDinh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e) => this.Close();

        private void mnuThongKe_Click(object sender, EventArgs e)
        {
            using var frm = new frmThongKe();
            frm.ShowDialog();
        }

        private void mnuBieuDo_Click(object sender, EventArgs e)
        {
            using var frm = new frmBieuDo();
            frm.ShowDialog();
        }

        private void mnuThoat_Click(object sender, EventArgs e) => this.Close();
    }
}