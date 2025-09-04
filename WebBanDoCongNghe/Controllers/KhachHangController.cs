using PagedList;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDoCongNghe.Models;
using static System.Net.Mime.MediaTypeNames;

namespace WebBanDoCongNghe.Controllers
{
    public class KhachHangController : Controller
    {
        public string a = conetion.connet;
        // GET: KhachHang
   
        public ActionResult selectkhachhang(FormCollection collection,int? page)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            List<sp_khachhangResult> khachhang = null;
            string tk = collection["searchTerm"];
            if (!string.IsNullOrEmpty(tk))
            {
                khachhang = context.sp_khachhang().Where(x => x.HoVaTen.Contains(tk)).ToList();
            }
            else
            {
                khachhang = context.sp_khachhang().ToList();
            }
            int pagenumber = page ?? 1;
            return View(khachhang.ToPagedList(pagenumber,12));
        }
        public ActionResult Create()
        {
            if (Request.Form.Count > 0)
            {
                QLBHCNDataContext context = new QLBHCNDataContext(a);
                context.sp_themkhachhang(
                Request.Form["HoVaTen"],
                Request.Form["Gmail"],
                Request.Form["SDT"],
                Request.Form["DiaChi"]
                );
                return RedirectToAction("selectkhachhang");
            }
            return View();
        }
        public ActionResult Delete(int IdKH)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            context.sp_xoakhachhang(IdKH);
            return RedirectToAction("selectkhachhang");
        }
        public ActionResult Edit(int IdKH)
        {

            QLBHCNDataContext context = new QLBHCNDataContext(a);
            KhachHang p = context.KhachHangs.FirstOrDefault(x => x.IdKH == IdKH);
            if (Request.Form.Count == 0)
            {
                return View(p);
            }
            p.HoVaTen = Request.Form["HoVaTen"];
            p.Gmail = Request.Form["Gmail"];
            p.SDT = Request.Form["SDT"];
            p.DiaChi = Request.Form["DiaChi"];
            context.SubmitChanges();
            return RedirectToAction("selectkhachhang");
        }
    }
}