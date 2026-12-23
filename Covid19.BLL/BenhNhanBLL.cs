using System;
using System.Collections.Generic;
using System.Linq;
using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL
{
    public class BenhNhanHienThiDTO
    {
        public string MaBN { get; set; } = string.Empty;
        public string TenBN { get; set; } = string.Empty;
        public string TenTinhTrang { get; set; } = string.Empty;
        public string F { get; set; } = string.Empty;
        public int MaTT { get; set; }
        public string? GhiChu { get; set; }
        public string? BNTXG { get; set; }
    }

    public class ThongKeTinhTrangDTO
    {
        public string TenTT { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }

    public class ThongKeFDTO
    {
        public string NhomF { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }

    public class BenhNhanBLL
    {
        private readonly BenhNhanDAL _bnDal = new();
        private readonly TinhTrangDAL _ttDal = new();

        public List<BenhNhan> LayTatCa() => _bnDal.LayTatCa();

        public List<BenhNhan> LayTheoTinhTrang(int maTT) => _bnDal.LayTheoTinhTrang(maTT);

        public List<BenhNhanHienThiDTO> LayDanhSachHienThi()
        {
            var ds = _bnDal.LayTatCa();
            var mapNguon = ds.ToDictionary(
                x => x.MaBN.Trim(),
                x => x.BNTXG?.Trim(),
                StringComparer.OrdinalIgnoreCase);

            return ds.Select(bn => new BenhNhanHienThiDTO
            {
                MaBN = bn.MaBN,
                TenBN = bn.TenBN,
                TenTinhTrang = bn.TinhTrang?.TenTT ?? "",
                F = TinhF(bn.MaBN.Trim(), mapNguon),
                MaTT = bn.MaTT,
                GhiChu = bn.GhiChu,
                BNTXG = bn.BNTXG
            }).ToList();
        }

        public string TinhF(string maBN, Dictionary<string, string?> mapNguon)
        {
            int cap = 0;
            string current = maBN;
            var daDuyet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            while (true)
            {
                if (!daDuyet.Add(current))
                    return ""; 

                if (!mapNguon.TryGetValue(current, out string? nguon))
                    return ""; 

                if (string.IsNullOrWhiteSpace(nguon))
                    return $"F{cap}"; 

                if (!mapNguon.ContainsKey(nguon))
                    return ""; 

                cap++;
                current = nguon;
            }
        }

        public void LuuBenhNhan(string maBN, string tenBN, int maTT, string? ghiChu, string? bntxg)
        {
            maBN = maBN?.Trim() ?? "";
            tenBN = tenBN?.Trim() ?? "";
            bntxg = string.IsNullOrWhiteSpace(bntxg) ? null : bntxg.Trim();

            if (string.IsNullOrEmpty(maBN) || string.IsNullOrEmpty(tenBN))
                throw new Exception("Vui lòng nhập đầy đủ thông tin bệnh nhân!");

            if (maBN.Length != 6)
                throw new Exception("Mã bệnh nhân phải có 6 kí tự!");

            if (bntxg != null && bntxg.Equals(maBN, StringComparison.OrdinalIgnoreCase))
                throw new Exception("Bệnh nhân không thể tự lây nhiễm từ chính mình!");

            var bn = new BenhNhan
            {
                MaBN = maBN,
                TenBN = tenBN,
                MaTT = maTT,
                GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim(),
                BNTXG = bntxg
            };

            if (_bnDal.TonTai(maBN))
                _bnDal.CapNhat(bn);
            else
                _bnDal.ThemMoi(bn);
        }

        public List<ThongKeTinhTrangDTO> ThongKeTheoTinhTrang()
        {
            var dsTT = _ttDal.LayTatCa();
            var dsBN = _bnDal.LayTatCa();

            return dsTT.Select(tt => new ThongKeTinhTrangDTO
            {
                TenTT = tt.TenTT,
                SoLuong = dsBN.Count(bn => bn.MaTT == tt.MaTT)
            }).ToList();
        }

        public List<ThongKeFDTO> ThongKeTheoF()
        {
            var dsHienThi = LayDanhSachHienThi();
            return dsHienThi
                .Where(x => !string.IsNullOrEmpty(x.F))
                .GroupBy(x => x.F)
                .OrderBy(g => g.Key)
                .Select(g => new ThongKeFDTO
                {
                    NhomF = g.Key,
                    SoLuong = g.Count()
                }).ToList();
        }
    }
}