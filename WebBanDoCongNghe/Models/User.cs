using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebBanDoCongNghe.Models
{

    public class User
    {
        public int IdDN { get; set; }
        public int IdKH { get; set; }
        public string TenTaiKhoan { get; set; }
        public string MatKhau { get; set; }
        public string gmail { get; set; }
        public int IdQ { get; set; }
    }

}