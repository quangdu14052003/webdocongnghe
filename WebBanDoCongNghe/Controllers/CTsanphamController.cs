using PagedList;
using PagedList.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using WebBanDoCongNghe.Models;

namespace LapTrinhWebNC.Controllers
{
    public class CTsanphamController : Controller
    {
        string connection = conetion.connet;
        public ActionResult Index(FormCollection collection,int? page)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(connection);
            List<SanPham> DSsanpham = new List<SanPham>();
            if (Session["soluong"] == null)
            {
                Session["soluong"] = 0;
            }
            var gioHangItems = (from gh in context.GioHangs
                                join sp in context.SanPhams on gh.IdSP equals sp.IdSP
                                select new GioHangViewModel
                                {
                                    IdGH = gh.IdGH,
                                    TenSanPham = sp.TenSanPham,
                                    SoLuong = gh.SoLuong ?? 0,
                                    DonGia = sp.DonGia,
                                    ThanhTien = (gh.SoLuong ?? 0) * (sp.DonGia)
                                }).ToList();        
            for (int i = 0; i <= gioHangItems.Count; i++)
            {
                Session["soluong"] = getslgiohang.soluongtrongiohang + i;
            }
            if (collection.Count == 0 || string.IsNullOrEmpty(collection["timkiem"]))
            {
                DSsanpham = context.SanPhams.ToList();
            }
            else
            {
                string min = collection["timkiem"];
                DSsanpham = context.SanPhams.Where(x => x.TenSanPham.Contains(min)).ToList();
            }
            int pageNumber = (page ?? 1);
            return View(DSsanpham.ToPagedList(pageNumber,12));
        }

        public ActionResult Details(int id)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(connection);
            SanPham p = context.SanPhams.FirstOrDefault(x => x.IdSP == id);
            return View(p);
        }

       
        public ActionResult timkiemctsanpham(string k)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(connection);
            List<SanPham> tkctsp = context.SanPhams.Where(x => x.TenSanPham == k).ToList();
            return View(tkctsp);
        }

      
    }
}