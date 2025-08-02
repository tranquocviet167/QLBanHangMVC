using BanHang.Data;
using Microsoft.AspNetCore.Mvc;
using BanHang.ViewModels;
namespace BanHang.ViewComponents
{
    public class MenuLoaiViewComponent : ViewComponent
    {
        private readonly BanHangContext db;
        public MenuLoaiViewComponent(BanHangContext context) => db=context;

        public IViewComponentResult Invoke()
        {
            var data = db.Loais.Select(lo => new MenuLoaiVM
            {
                MaLoai=lo.MaLoai,
                TenLoai = lo.TenLoai,
                SoLuong=lo.HangHoas.Count
            }).OrderBy(x=>x.TenLoai);
            return View(data);
        }
    }
}
