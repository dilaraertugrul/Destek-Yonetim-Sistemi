using Microsoft.AspNetCore.Mvc;
using ProjectBasics.Data;
using ProjectBasics.Models;
using ProjectBasics.Helpers; 

namespace ProjectBasics.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {

                if (_context.Kullanicilar.Any(k => k.TcNo == model.TcNo))
                {
                    ModelState.AddModelError("TcNo", "Bu TC Kimlik No ile zaten bir hesap mevcut.");
                    return View(model);
                }

                string sifreTuzu;
                string sifreHash = SifrelemeYardimcisi.SifreHashle(model.Sifre, out sifreTuzu);

                var yeniKullanici = new Kullanici
                {
                    TcNo = model.TcNo,
                    SifreHash = sifreHash,
                    SifreTuzu = sifreTuzu,
                    KullaniciTipi = "Bireysel" 
                };

                _context.Kullanicilar.Add(yeniKullanici);
                await _context.SaveChangesAsync(); 

                var musteriDetay = new MusteriDetay
                {
                    KullaniciId = yeniKullanici.Id,
                    Ad = model.Ad,
                    Soyad = model.Soyad,
                    Eposta = model.Eposta,
                    Telefon = model.Telefon,
                    Adres = model.Adres,
                    KayitTarihi = DateTime.Now
                };

                _context.MusteriDetay.Add(musteriDetay);
                await _context.SaveChangesAsync();

                TempData["Mesaj"] = "Destek Talebi Oluşturabilirsiniz.";
                return RedirectToAction("Index", "Login");
            }

            return View(model);
        }
        // !GEÇİCİ METOTLAR TEMSİLCİ ŞİFRESİ İÇİN
        [HttpGet]
        public IActionResult TemsilciSifre() 
        {
            ViewBag.GeneratedHash = ""; 
            ViewBag.GeneratedSalt = "";
            return View();
        }

        [HttpPost]
        public IActionResult TemsilciSifre(string plainPassword) 
        {
            if (!string.IsNullOrEmpty(plainPassword))
            {
                string salt;
                string hashedPassword = SifrelemeYardimcisi.SifreHashle(plainPassword, out salt);
                ViewBag.GeneratedHash = hashedPassword; 
                ViewBag.GeneratedSalt = salt;
            }
            else
            {
                ViewBag.GeneratedHash = "Lütfen bir şifre girin."; 
                ViewBag.GeneratedSalt = "";
            }
            return View();
        }
        
    }
}