using PagedList;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Configuration;
using System.Web.Mvc;
using WebBanDoCongNghe.Models;

namespace WebBanDoCongNghe.Controllers
{
    public class DangNhapController : Controller
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["dangnhap"].ConnectionString;

        // GET: DangNhap
        public string a = conetion.connet;

        public ActionResult selectdangnhap(FormCollection collection, int? page)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            List<sp_dangnhapResult> dangnhap = null;
            string tk = collection["searchTerm"];
            if (!string.IsNullOrEmpty(tk))
            {
                dangnhap = context.sp_dangnhap().Where(x => x.HoVaTen.Contains(tk)).ToList();
            }
            else
            {
                dangnhap = context.sp_dangnhap().ToList();
            }
            int pagenumber = page ?? 1;
            return View(dangnhap.ToPagedList(pagenumber,12));
        }
        public ActionResult Create()
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            if (Request.Form.Count > 0)
            {
                string rawPassword = Request.Form["MatKhau"];
                string md5 = ComputeMD5Hash(rawPassword);
                context.sp_themdangnhap(
                int.Parse(Request.Form["IdKH"]),
              Request.Form["TenTaiKhoan"],
                md5,
                int.Parse(Request.Form["IdQ"]));
                return RedirectToAction("selectdangnhap");
            }
            return View();
        }
        public ActionResult Delete(int IdDN)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            context.sp_xoadangnhap(IdDN);
            return RedirectToAction("selectdangnhap");
        }
        public ActionResult Edit(int IdDN)
        {

            QLBHCNDataContext context = new QLBHCNDataContext(a);
            DangNhap p = context.DangNhaps.FirstOrDefault(x => x.IdDN == IdDN);
            if (Request.Form.Count == 0)
            {
                return View(p);
            }
            p.IdDN = int.Parse(Request.Form["IdDN"]);
            p.TenTaiKhoan = Request.Form["TenTaiKhoan"];
            p.MatKhau = Request.Form["MatKhau"];
            p.IdQ = int.Parse(Request.Form["IdQ"]);
            context.SubmitChanges();
            return RedirectToAction("selectdangnhap");
        }
        public ActionResult Login()
        {
            if (ModelState.IsValid)
            {

                var loggedInUser = AuthenticateUser(Request.Form["TenTaiKhoan"], Request.Form["MatKhau"]);

                if (loggedInUser != null)
                {
                    Session["Username"] = loggedInUser.TenTaiKhoan;
                    Session["IdQ"] = loggedInUser.IdQ;
                    Session["IdKH"] = loggedInUser.IdKH;
                    if (loggedInUser.IdQ == 2)
                    {
                        return RedirectToAction("Index", "CTsanpham");
                    }
                    else
                    {
                        return RedirectToAction("selectkhachhang", "KhachHang");
                    }
                }
                else if (Request.Form["TenTaiKhoan"] != null)
                {
                    ViewBag.Message = "Tên đăng nhập hoặc mật khẩu không đúng.";
                }
            }

            return View();
        }

        private User AuthenticateUser(string username, string password)
        {
            User user = null;
            if (username != null && password != null)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string md5 = ComputeMD5Hash(password);
                    SqlCommand cmd = new SqlCommand("[sp_xulydangnhap]", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TenTaiKhoan", username);
                    cmd.Parameters.AddWithValue("@MatKhau", md5);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        user = new User
                        {
                            IdDN = reader.GetInt32(0),
                            IdKH = reader.GetInt32(1),
                            TenTaiKhoan = reader.GetString(2),
                            IdQ = reader.GetInt32(5)
                        };
                    }
                    reader.Close();
                    conn.Close();
                }
            }
            return user;
        }
        public ActionResult Logout()
        {
            Session["Username"] = null;
            Session["tentk"] = null;
            Session["gmail"] = null;
            User user = null;           
            return RedirectToAction("Index", "CTsanpham");
        }

        public ActionResult dangky()
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);

            if (Request.Form.Count > 0)
            {
                string rawPassword = Request.Form["MatKhau"];
                string md5 = ComputeMD5Hash(rawPassword);
                context.sp_dangky(
                Request.Form["TenTaiKhoan"],
                md5,
                Request.Form["HoVaTen"],
                Request.Form["Gmail"],
                Request.Form["SDT"],
                Request.Form["DiaChi"]);
                return RedirectToAction("Login");
            }
            return View();
        }
        private string ComputeMD5Hash(string input)
        {

            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }
        public ActionResult quenmk(FormCollection collection)
        {
            QLBHCNDataContext context = new QLBHCNDataContext(a);
            var qmk = quenmatkhau(collection["TenTaiKhoan"]);
            if (collection["TenTaiKhoan"] != null)
            {
                if (qmk != null)
                {
                    if (collection["Gmail"] != qmk.gmail)
                    {
                        ViewBag.Message = "Gmail không đúng";
                        Session["trave"] = "false";
                        return View();
                    }
                    else
                    {
                        Session["trave"] = "true";
                        Session["tentk"] = collection["TenTaiKhoan"];
                        Session["gmail"] = collection["Gmail"];
                        if (collection["MatKhauMoi"] != null && collection["NhapLaiMK"] != null)
                        {
                            if (collection["MatKhauMoi"].ToString() != collection["NhapLaiMK"].ToString())
                            {
                                ViewBag.Message = "Mật khẩu không trùng nhau";
                                return View();
                            }
                            else
                            {
                                string rawPassword = collection["MatKhauMoi"];
                                string md5 = ComputeMD5Hash(rawPassword);
                                DangNhap dn = context.DangNhaps.FirstOrDefault(x => x.IdDN == qmk.IdDN);
                                dn.MatKhau = md5;
                                context.SubmitChanges();
                                Session["tentk"] = null;
                                Session["gmail"] = null;
                                Session["trave"] = null;
                                return RedirectToAction("Login");
                            }

                        }

                    }
                }
                else
                {
                    ViewBag.Message = "Tài khoản không tồn tại";
                    return View();
                }
            }
            return View();
        }
        private User quenmatkhau(string username)
        {
            User user = null;
            if (username != null)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("[sp_xulyquenmk]", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TenTaiKhoan", username);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        user = new User
                        {
                            IdDN = reader.GetInt32(0),
                            gmail = reader.GetString(1)
                        };
                    }
                    reader.Close();
                    conn.Close();
                }
            }
            return user;
        }
    }
}