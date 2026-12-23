using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Covid19.DAL.Models;

namespace Covid19.DAL
{
    public class TinhTrangDAL
    {
        public List<TinhTrang> LayTatCa()
        {
            using var db = new Covid19Context();
            return db.TinhTrangs.AsNoTracking().OrderBy(t => t.MaTT).ToList();
        }
    }
}