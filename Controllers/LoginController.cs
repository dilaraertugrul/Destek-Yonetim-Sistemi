using Microsoft.AspNetCore.Mvc;
using ProjectBasics.Data;
using ProjectBasics.Models;
using System.Linq;
using ProjectBasics.Helpers; 
using Microsoft.AspNetCore.Http;

namespace ProjectBasics.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string tcNo, string sifre, string kullaniciTipi)
        {
            var kullanici = _context.Kullanicilar
                .FirstOrDefault(k => k.TcNo == tcNo);

            if (kullanici != null)
            {
                if (SifrelemeYardimcisi.SifreDogrula(sifre, kullanici.SifreHash, kullanici.SifreTuzu))
                {
                    if (kullanici.KullaniciTipi.Trim() != kullaniciTipi.Trim())
                    {
                        ViewBag.Hata = "Seçtiğiniz kullanıcı tipi ile kayıtlı kullanıcı tipi uyuşmuyor.";
                        return View();
                    }
                    HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);

                    if (kullanici.KullaniciTipi.Trim() == "Bireysel")
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    else if (kullanici.KullaniciTipi.Trim() == "Temsilci")
                    {
                        return RedirectToAction("Index", "Temsilci");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
            }

            ViewBag.Hata = "Geçersiz TC Kimlik No veya şifre.";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}