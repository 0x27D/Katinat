using Demo.DAL;
using Demo.Models;
using System.Collections.Generic;

namespace Demo.BLL
{
    public class ChiNhanhBLL
    {
        private readonly ChiNhanhDAL _dal = new();
        public List<ChiNhanh> GetAll() => _dal.GetAll();
    }
}
