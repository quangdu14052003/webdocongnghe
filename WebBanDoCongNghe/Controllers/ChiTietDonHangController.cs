using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDoCongNghe.Models;

namespace WebBanDoCongNghe.Controllers
{
    public class ChiTietDonHangController : Controller
    {
        // GET: ChiTietDonHang
        public string a = conetion.connet;
        // GET: sanpham
        public ActionResult Index()
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            return View();
        }
        public ActionResult selectCTDH(FormCollection collection,int? page)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            List<sp_CTDHSelectResult> CTDH = null; 
            if (!string.IsNullOrEmpty(collection["searchTerm"]))
            {
                CTDH = context.sp_CTDHSelect().Where(x => x.IdDH == int.Parse(collection["searchTerm"])).ToList();
            }
            else
            {
                CTDH = context.sp_CTDHSelect().ToList();
            }
            int pagenumber = page ?? 1;
            return View(CTDH.ToPagedList(pagenumber,12));
        }
        public ActionResult Create()
        {
            if (Request.Form.Count > 0)
            {
                QLBHCNDataContext context = new QLBHCNDataContext(a);
                context.sp_themCTDH(
                int.Parse(Request.Form["IdDH"]),
                int.Parse(Request.Form["IdSP"]),
                int.Parse(Request.Form["SoLuong"])
                );
                return RedirectToAction("selectCTDH");
            }
            return View();
        }
        public ActionResult Delete(int IdCTDH)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            context.sp_xoaCTDH(IdCTDH);
            return RedirectToAction("selectCTDH");
        }
        public ActionResult Edit(int IdCTDH)
        {

            QLBHCNDataContext context = new QLBHCNDataContext(a);
            ChiTietDonHang p = context.ChiTietDonHangs.FirstOrDefault(x => x.IdCTDH == IdCTDH);
            if (Request.Form.Count == 0)
            {
                return View(p);
            }
            p.IdDH = int.Parse(Request.Form["IdDH"]);
            p.IdSP = int.Parse(Request.Form["IdSP"]);
            p.SoLuong = int.Parse(Request.Form["SoLuong"]);
            context.SubmitChanges();
            return RedirectToAction("selectCTDH");

        }
    }
}