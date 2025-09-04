
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDoCongNghe.Models;

namespace LapTrinhWebNC.Controllers
{
    public class SanPhamController : Controller
    {
        // GET: SanPham
        String connection = conetion.connet;
        public ActionResult index()
        {
            QLBHCNDataContext context = new QLBHCNDataContext(connection);
            List<LoaiSanPham> dssanpham = context.LoaiSanPhams.ToList();
            return View(dssanpham);
        }
        public ActionResult details(int Id)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(connection);
            LoaiSanPham sp = context.LoaiSanPhams.Where(x => x.IdLSP == Id).FirstOrDefault();
            return View(sp);
        }

        public ActionResult CTSanPhams(int IdSanpham)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(connection);
            List<SanPham> dsctsanpham = context.SanPhams.Where(x => x.IdSP == IdSanpham).ToList();
            return View(dsctsanpham);
        }

        public ActionResult Create()
        {
            if (Request.Form.Count > 0)
            {
                int Masp =int.Parse(Request.Form["IdLSP"]);
                string TenSp = Request.Form["TenLoai"];

                QLBHCNDataContext context = new QLBHCNDataContext(connection);
                LoaiSanPham sanpham = new LoaiSanPham();
                sanpham.IdLSP = Masp;
                sanpham.TenLoai= TenSp;
                context.LoaiSanPhams.InsertOnSubmit(sanpham);
                context.SubmitChanges();
               return RedirectToAction("Index");
            }
            return View();
        }

        public ActionResult Edit(int id)
        {
            QLBHCNDataContext conn = new QLBHCNDataContext(connection);
            LoaiSanPham sanpham = conn.LoaiSanPhams.FirstOrDefault(x => x.IdLSP == id);
            if (Request.Form.Count == 0)
            {
                return View(sanpham);

            }
            int Masp = int.Parse(Request.Form["MaSp"]);
            string TenSp = Request.Form["TenSp"];

            sanpham.IdLSP = Masp;
            sanpham.TenLoai = TenSp;
           conn.SubmitChanges();
            return RedirectToAction("Index");
           
        }


        // xóa một sản phẩm bằng post id từ view
        public ActionResult Delete(int id)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(connection);
            LoaiSanPham p = context.LoaiSanPhams.FirstOrDefault(x => x.IdLSP == id);
            if (p != null)
            {
                context.LoaiSanPhams.DeleteOnSubmit(p);
                context.SubmitChanges();
            }
            return RedirectToAction("Index");

        }

      

    }
}