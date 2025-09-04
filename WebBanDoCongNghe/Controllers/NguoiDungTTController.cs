using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDoCongNghe.Models;

namespace WebBanDoCongNghe.Controllers
{
    public class NguoiDungTTController : Controller
    {
        // GET: NguoiDungTT
        public ActionResult TTdonhang()
        {
            QLBHCNDataContext context = new QLBHCNDataContext(conetion.connet);
            List<sp_TTnguoidungdonhangResult> dhnd = context.sp_TTnguoidungdonhang().Where(x=>x.HoVaTen == Session["UserName"].ToString()).ToList();
            return View(dhnd);
        }
        public ActionResult TTKH()
        {
            QLBHCNDataContext context = new QLBHCNDataContext(conetion.connet);
            List<sp_khachhangResult> dhnd = context.sp_khachhang().Where(x => x.HoVaTen == Session["UserName"].ToString()).ToList();
            return View(dhnd);
        }
        public ActionResult Edit()
        {
            string a = Session["IdKH"].ToString();
            int b = int.Parse(a);
            QLBHCNDataContext context = new QLBHCNDataContext(conetion.connet);
            KhachHang p = context.KhachHangs.FirstOrDefault(x => x.IdKH == b);
            if (Request.Form.Count == 0)
            {
                return View(p);
            }
            p.HoVaTen = Request.Form["HoVaTen"];
            p.Gmail = Request.Form["Gmail"];
            p.SDT = Request.Form["SDT"];
            p.DiaChi = Request.Form["DiaChi"];
            context.SubmitChanges();
            return RedirectToAction("TTKH");
        }
    }
}