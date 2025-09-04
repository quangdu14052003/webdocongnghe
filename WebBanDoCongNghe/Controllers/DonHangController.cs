using PagedList;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDoCongNghe.Models;

namespace WebBanDoCongNghe.Controllers
{
    public class DonHangController : Controller
    {
        // GET: DonHang
        public string a = conetion.connet;
       
        public ActionResult selectdonhang(FormCollection collection,int? page)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            List<sp_donhangResult> donhang = null;
            string tk = collection["searchTerm"];
            if (!string.IsNullOrEmpty(tk))
            {
                donhang = context.sp_donhang().Where(x => x.HoVaTen.Contains(tk)).ToList();
            }
            else
            {
                donhang = context.sp_donhang().ToList();
            }
            int pagenumber = page ?? 1;
            return View(donhang.ToPagedList(pagenumber,12));
        }
        public ActionResult Create()
        {
            if (Request.Form.Count > 0)
            {
                QLBHCNDataContext context = new QLBHCNDataContext(a);
                context.sp_themdonhang(
                int.Parse(Request.Form["IdKH"]),
                DateTime.Parse(Request.Form["NgayDatHang"]),
                double.Parse(Request.Form["TongTien"]),
                Request.Form["TrangThai"]);
                return RedirectToAction("selectdonhang");
            }
            return View();
        }
        public ActionResult Delete(int IdDH)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            context.sp_xoadonhang(IdDH);
            return RedirectToAction("selectdonhang");
        }
        public ActionResult Edit(int IdDH)
        {

            QLBHCNDataContext context = new QLBHCNDataContext(a);
            DonHang p = context.DonHangs.FirstOrDefault(x => x.IdDH == IdDH);
            if (Request.Form.Count == 0)
            {
                return View(p);
            }
            p.IDKH =int.Parse(Request.Form["IDKH"]);
            p.NgayDatHang =DateTime.Parse( Request.Form["NgayDatHang"]).Date;
            p.TongTien = double.Parse(Request.Form["TongTien"]);
            p.TrangThai = Request.Form["SoLuong"];         
            context.SubmitChanges();
            return RedirectToAction("selectsanpham");
        }
    }
}