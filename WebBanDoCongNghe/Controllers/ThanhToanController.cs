using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDoCongNghe.Models;

namespace WebBanDoCongNghe.Controllers
{
    public class ThanhToanController : Controller
    {
        // GET: ThanhToan
        public string a = conetion.connet;

        public ActionResult selectthanhtoan(FormCollection collection,int? page)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            List<sp_thanhtoanResult> thanhtoan = null;
            string tk = collection["searchTerm"];
            if (!string.IsNullOrEmpty(tk))
            {
                thanhtoan = context.sp_thanhtoan().Where(x => x.HoVaTen.Contains(tk)).ToList();
            }
            else
            {
                thanhtoan = context.sp_thanhtoan().ToList();
            }
            int pagenumber = page ?? 1;
            return View(thanhtoan.ToPagedList(pagenumber,12));
        }
      
        public ActionResult Delete(int IdTT)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            context.sp_xoathanhtoan(IdTT);
            return RedirectToAction("selectthanhtoan");
        }
        public ActionResult Edit(int IdTT)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            ThanhToan p = context.ThanhToans.FirstOrDefault(x => x.IdTT == IdTT);
            if (Request.Form.Count == 0)
            {
                return View(p);
            }
            p.IdDH = int.Parse(Request.Form["IdDH"]);
            p.NgayThanhToan =DateTime.Parse(Request.Form["NgayThanhToan"]);
            p.PhuongThucThanhToan = Request.Form["PhuongThucThanhToan"];
            p.SoTienThanhToan =int.Parse(Request.Form["SoTienThanhToan"]);
            context.SubmitChanges();
            return RedirectToAction("selectthanhtoan");

        }
    }
}