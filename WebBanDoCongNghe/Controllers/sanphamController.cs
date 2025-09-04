using PagedList;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDoCongNghe.Models;

namespace WebBanDoCongNghe.Controllers
{
    public class sanphamController : Controller
    {
        public string a = conetion.connet;
        // GET: sanpham
       
        public ActionResult selectsanpham(FormCollection collection, int? page)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            List<sp_SanPhamSelectResult> sanphamad = null;
            string tk = collection["searchTerm"];
            if (!string.IsNullOrEmpty(tk))
            {
                sanphamad = context.sp_SanPhamSelect().Where(x => x.TenSanPham.Contains(tk)).ToList();
            }
            else
            {
                sanphamad = context.sp_SanPhamSelect().ToList();
            }
            int pagenumber = page ?? 1;
            return View(sanphamad.ToPagedList(pagenumber, 12));
        }
        public ActionResult Create()
        {
            if (Request.Form.Count > 0)
            {
                QLBHCNDataContext context = new QLBHCNDataContext(a);
                HttpPostedFileBase file = Request.Files["HinhAnh"];
                string fileName = null;
                if (file != null)
                {
                    string serverPath = HttpContext.Server.MapPath("~/Hinh");
                    string filePath = serverPath + "/" + file.FileName;
                    file.SaveAs(filePath);
                    fileName = file.FileName;
                }
                context.sp_themsp(
                Request.Form["TenSanPham"],
                Request.Form["MoTa"],
                double.Parse(Request.Form["DonGia"]),
                int.Parse(Request.Form["SoLuong"]),
                int.Parse(Request.Form["Loai"]),
                fileName);
                return RedirectToAction("selectsanpham");
            }
            return View();
        }
        public ActionResult Delete(int IdSP)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            context.sp_xoasp(IdSP);
            return RedirectToAction("selectsanpham");
        }
        public ActionResult Edit(int IdSP)
        {
           
                QLBHCNDataContext context = new QLBHCNDataContext(a);
                SanPham p = context.SanPhams.FirstOrDefault(x => x.IdSP == IdSP);
                if (Request.Form.Count == 0)
                {
                    return View(p);
                }
                p.TenSanPham = Request.Form["TenSanPham"];
                p.Mota = Request.Form["MoTa"];
                p.DonGia = double.Parse(Request.Form["DonGia"]);
                p.SoLuong = int.Parse(Request.Form["SoLuong"]);
                p.Loai = int.Parse(Request.Form["Loai"]);
                HttpPostedFileBase file = Request.Files["HinhAnh"];
                if (file != null && file.FileName != "")
                {
                    string serverPath = HttpContext.Server.MapPath("~/Hinh");
                    string filePath = serverPath + "/" + file.FileName;
                    file.SaveAs(filePath);
                    p.HinhAnh = file.FileName;
                }
                context.SubmitChanges();
                return RedirectToAction("selectsanpham");
            
        }
    }

}
