using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Covid19.DAL.Models;

namespace Covid19.DAL
{
    public class BenhNhanDAL
    {
        public List<BenhNhan> LayTatCa()
        {
            using var db = new Covid19Context();
            return db.BenhNhans
                .Include(b => b.TinhTrang)
                .AsNoTracking()
                .OrderBy(b => b.MaBN)
                .ToList();
        }

        public List<BenhNhan> LayTheoTinhTrang(int maTT)
        {
            using var db = new Covid19Context();
            return db.BenhNhans
                .Include(b => b.TinhTrang)
                .AsNoTracking()
                .Where(b => b.MaTT == maTT)
                .OrderBy(b => b.MaBN)
                .ToList();
        }

        public BenhNhan? LayTheoMa(string maBN)
        {
            using var db = new Covid19Context();
            return db.BenhNhans
                .Include(b => b.TinhTrang)
                .AsNoTracking()
                .FirstOrDefault(b => b.MaBN == maBN);
        }

        public bool TonTai(string maBN)
        {
            using var db = new Covid19Context();
            return db.BenhNhans.Any(b => b.MaBN == maBN);
        }

        public void ThemMoi(BenhNhan bn)
        {
            using var db = new Covid19Context();
            db.BenhNhans.Add(bn);
            db.SaveChanges();
        }

        public void CapNhat(BenhNhan bn)
        {
            using var db = new Covid19Context();
            var goc = db.BenhNhans.FirstOrDefault(b => b.MaBN == bn.MaBN);
            if (goc == null) return;

            goc.TenBN = bn.TenBN;
            goc.MaTT = bn.MaTT;
            goc.GhiChu = bn.GhiChu;
            goc.BNTXG = bn.BNTXG;
            db.SaveChanges();
        }
    }
}