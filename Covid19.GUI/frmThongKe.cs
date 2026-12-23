using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Covid19.BLL;
using Covid19.DAL.Models;

namespace Covid19.GUI
{
    public partial class frmThongKe : Form
    {
        private readonly TinhTrangBLL _tinhTrangBLL = new();
        private readonly BenhNhanBLL _benhNhanBLL = new();
        private readonly ReportViewer _reportViewer = new() { Dock = DockStyle.Fill };

        public frmThongKe()
        {
            InitializeComponent();
            pnlReport.Controls.Add(_reportViewer);
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            cboTinhTrang.DataSource = _tinhTrangBLL.LayTatCa();
            cboTinhTrang.DisplayMember = "TenTT";
            cboTinhTrang.ValueMember = "MaTT";
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (cboTinhTrang.SelectedItem is not TinhTrang tt) return;

            var dsBenhNhan = _benhNhanBLL.LayTheoTinhTrang(tt.MaTT);
            string reportPath = Path.Combine(Application.StartupPath, "Reports", "rptThongKe.rdlc");

            _reportViewer.LocalReport.ReportPath = reportPath;
            _reportViewer.LocalReport.DataSources.Clear();
            _reportViewer.LocalReport.DataSources.Add(new ReportDataSource("dsBenhNhan", dsBenhNhan));
            _reportViewer.LocalReport.SetParameters(new ReportParameter("pTenTinhTrang", tt.TenTT));
            _reportViewer.RefreshReport();
        }
    }
}