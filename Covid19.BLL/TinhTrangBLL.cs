using System.Collections.Generic;
using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL
{
    public class TinhTrangBLL
    {
        private readonly TinhTrangDAL _dal = new();

        public List<TinhTrang> LayTatCa() => _dal.LayTatCa();
    }
}