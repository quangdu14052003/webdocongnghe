using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDoCongNghe.Models;

namespace WebApplication.Controllers
{
    public class GioHangController : Controller
    {
        string connection = conetion.connet;
        private readonly QLBHCNDataContext context;
            public GioHangController()
        {
            context = new QLBHCNDataContext(connection);
        }
        // GET: GioHang 
       
        public ActionResult Index()
        {          
            var gioHangItems = (from gh in context.GioHangs
                                join sp in context.SanPhams on gh.IdSP equals sp.IdSP
                                select new GioHangViewModel
                                {
                                    IdGH = gh.IdGH,
                                    TenSanPham = sp.TenSanPham,
                                    SoLuong = gh.SoLuong ?? 0,
                                    DonGia = sp.DonGia, 
                                    ThanhTien = (gh.SoLuong ?? 0) * (sp.DonGia),
                                    HinhAnh = sp.HinhAnh,
                                }).ToList();
            double tongTien = gioHangItems.Sum(item => item.ThanhTien);
            ViewBag.TongTien = tongTien;
            for (int i = 0; i <= gioHangItems.Count; i++)
            {
                Session["soluong"] = getslgiohang.soluongtrongiohang + i;
            }
            return View(gioHangItems);
        }

        private int kiemtra(int kt)
        {
            // Kiểm tra sản phẩm trong giỏ hàng
            var gioHangItem = context.GioHangs.FirstOrDefault(gh => gh.IdSP == kt);
            return gioHangItem != null ? gioHangItem.IdGH : -1; 
        }
        public ActionResult AddToCart(int id)
        {
            int idGH = kiemtra(id);
            if (idGH != -1)
            {
               
                var gioHangItem = context.GioHangs.FirstOrDefault(gh => gh.IdGH == idGH);
                if (gioHangItem != null)
                {
                    gioHangItem.SoLuong += 1;
                }
            }
            else
            {
                var sanPham = context.SanPhams.FirstOrDefault(sp => sp.IdSP == id);
                if (sanPham != null)
                {
                    var newGioHangItem = new GioHang
                    {
                        IdSP = sanPham.IdSP,
                        SoLuong = 1, 
                        
                    };                 
                    context.GioHangs.InsertOnSubmit(newGioHangItem);
                }
                else
                {
                    return HttpNotFound();
                }
            }
            context.SubmitChanges();

            return RedirectToAction("Index", "GioHang");
        }

        public ActionResult RemoveFromCart(int id)
        {
            var gioHangItem = context.GioHangs.FirstOrDefault(g => g.IdGH == id);
            if (gioHangItem != null)
            {
                context.GioHangs.DeleteOnSubmit(gioHangItem);
                context.SubmitChanges();
            }

            return RedirectToAction("Index"); // Quay lại trang giỏ hàng sau khi xóa
        }
        public JsonResult TangSoLuong(int idGH)
        {
            var gioHangItem = context.GioHangs.FirstOrDefault(gh => gh.IdGH == idGH);

            if (gioHangItem != null)
            {
                gioHangItem.SoLuong += 1;
                context.SubmitChanges();
                return Json(new { success = true, newQuantity = gioHangItem.SoLuong });
            }

            return Json(new { success = false });
         
        }

     
        public JsonResult GiamSoLuong(int idGH)
        {
            var gioHangItem = context.GioHangs.FirstOrDefault(gh => gh.IdGH == idGH);

            if (gioHangItem != null && gioHangItem.SoLuong > 1)
            {
                gioHangItem.SoLuong -= 1;
                context.SubmitChanges();
                return Json(new { success = true, newQuantity = gioHangItem.SoLuong });
            }

            return Json(new { success = false });
        }

        public ActionResult Checkdangnhap()
        {
            if (Session["UserName"] == null)
            {
                return RedirectToAction("Login", "DangNhap");
            }
            else
            {
                return RedirectToAction("Index", "CTsanpham");
            }
        }
    }
}