using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ScottPlot;
using ScottPlot.WinForms;
using Covid19.BLL;

namespace Covid19.GUI
{
    public partial class frmBieuDo : Form
    {
        private readonly BenhNhanBLL _benhNhanBLL = new();
        private readonly FormsPlot _plotCot = new() { Dock = DockStyle.Fill };
        private readonly FormsPlot _plotTron = new() { Dock = DockStyle.Fill };

        public frmBieuDo()
        {
            InitializeComponent();
            tabCot.Controls.Add(_plotCot);
            tabTron.Controls.Add(_plotTron);
        }

        private void frmBieuDo_Load(object sender, EventArgs e)
        {
            VeBieuDoCot();
            VeBieuDoTron();
        }

        private void VeBieuDoCot()
        {
            var data = _benhNhanBLL.ThongKeTheoTinhTrang();
            _plotCot.Plot.Clear();
            _plotCot.Plot.Font.Set("Arial"); // Hiển thị đúng dấu tiếng Việt

            double[] values = data.Select(x => (double)x.SoLuong).ToArray();
            var bars = _plotCot.Plot.Add.Bars(values);
            foreach (var bar in bars.Bars)
            {
                bar.Label = bar.Value.ToString("0");
            }
            bars.ValueLabelStyle.Bold = true;

            Tick[] ticks = Enumerable.Range(0, data.Count)
                .Select(i => new Tick(i, data[i].TenTT))
                .ToArray();

            _plotCot.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
            _plotCot.Plot.Axes.Margins(bottom: 0, top: 0.2);
            _plotCot.Plot.Title("Số lượng bệnh nhân theo tình trạng");
            _plotCot.Plot.XLabel("Tình trạng");
            _plotCot.Plot.YLabel("Số lượng bệnh nhân");
            _plotCot.Refresh();
        }

        private void VeBieuDoTron()
        {
            var data = _benhNhanBLL.ThongKeTheoF();
            _plotTron.Plot.Clear();
            _plotTron.Plot.Font.Set("Arial");

            int tong = data.Sum(x => x.SoLuong);
            ScottPlot.Color[] palette = { Colors.SteelBlue, Colors.Coral, Colors.MediumSeaGreen, Colors.Orange, Colors.MediumPurple };
            var slices = new List<PieSlice>();
            for (int i = 0; i < data.Count; i++)
            {
                double phanTram = tong > 0 ? data[i].SoLuong * 100.0 / tong : 0;
                slices.Add(new PieSlice
                {
                    Value = data[i].SoLuong,
                    FillColor = palette[i % palette.Length],
                    Label = $"{data[i].NhomF}: {data[i].SoLuong} ({phanTram:0.#}%)",
                    LegendText = $"{data[i].NhomF} ({data[i].SoLuong} BN)"
                });
            }

            var pie = _plotTron.Plot.Add.Pie(slices);
            pie.ExplodeFraction = 0.05;
            pie.SliceLabelDistance = 1.25;

            _plotTron.Plot.ShowLegend();
            _plotTron.Plot.Axes.Frameless();
            _plotTron.Plot.HideGrid();
            _plotTron.Plot.Title("Tỉ lệ bệnh nhân theo nhóm F");
            _plotTron.Refresh();
        }

        private void btnLuuAnh_Click(object sender, EventArgs e)
        {
            FormsPlot plotDangHienThi = tabBieuDo.SelectedTab == tabCot ? _plotCot : _plotTron;

            using var sfd = new SaveFileDialog
            {
                Filter = "PNG Image (*.png)|*.png",
                DefaultExt = "png",
                FileName = tabBieuDo.SelectedTab == tabCot ? "BieuDo_TinhTrang.png" : "BieuDo_NhomF.png"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                plotDangHienThi.Plot.SavePng(sfd.FileName, 900, 550);
                MessageBox.Show("Lưu ảnh thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}