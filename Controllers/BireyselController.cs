using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ProjectBasics.Data;
using ProjectBasics.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjectBasics.Controllers
{
    public class BireyselController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public BireyselController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }
        private async Task<(IActionResult result, int? kullaniciId)> YetkiKontrol(){
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (!kullaniciId.HasValue){
                TempData["HataMesaji"] = "Giriş yapmanız gerekiyor.";
                return (RedirectToAction("Index", "Login"), null);
            }
            var kullanici = await _context.Kullanicilar.FirstOrDefaultAsync(k => k.Id == kullaniciId.Value && k.KullaniciTipi == "Bireysel");
            if (kullanici == null)
            {
                TempData["HataMesaji"] = "Bu sayfaya erişim yetkiniz yoktur.";
                return (RedirectToAction("Index", "Login"), null);
            }
            return (null, kullaniciId);
        }

        private async Task AnaKategorileriYukleAsync()
        {
            var anaKategoriler = await _context.Kategoriler
                .Where(k => k.UstKategoriId == null)
                .ToListAsync();

            ViewBag.AnaKategoriler = new SelectList(anaKategoriler, "Id", "Ad");
        }

        [HttpGet]
        public async Task<JsonResult> AltKategorilerGetir(int anaKategoriId)
        {
            var altKategoriler = await _context.Kategoriler
                .Where(k => k.UstKategoriId == anaKategoriId)
                .Select(k => new { id = k.Id, ad = k.Ad })
                .ToListAsync();
            return Json(altKategoriler);
        }
        
        public async Task<IActionResult> Index()
        {
            var (yetkiSonuc, kullaniciId) = await YetkiKontrol();
            if (yetkiSonuc != null)
            {
                return yetkiSonuc;
            }

            await AnaKategorileriYukleAsync();

            var sonTalepler = await _context.Talepler
            .Where(t => t.KullaniciId == kullaniciId.Value)
            .OrderByDescending(t => t.Tarih)
            .Take(5)
            .ToListAsync();

            foreach (var talep in sonTalepler)
            {
                var kategori = await _context.Kategoriler.FindAsync(talep.KategoriId);
                talep.KategoriAdi = kategori?.Ad ?? "Bilinmiyor";
            }

            ViewBag.SonTalepler = sonTalepler;
            ViewData["Title"] = "Müşteri Paneli";

            return View(new TalepOluşturViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TalepOlustur(TalepOluşturViewModel model)
        {
            var (yetkiSonuc, kullaniciId) = await YetkiKontrol();
            if (yetkiSonuc != null)
            {
                return yetkiSonuc;
            }

            if (model.KategoriId == 0)
            {
                ModelState.AddModelError("KategoriId", "Lütfen Bir Kategori Seçiniz.");
            }

            if (ModelState.IsValid)
            {
                string dosyaYolu = "";
                if (model.Dosya != null && model.Dosya.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.Dosya.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Dosya.CopyToAsync(fileStream);
                    }
                    dosyaYolu = "/uploads/" + uniqueFileName;
                }

                var yeniTalep = new Talep
                {
                    Baslik = model.Baslik,
                    Aciklama = model.Aciklama,
                    KategoriId = model.KategoriId,
                    KullaniciId = kullaniciId.Value,
                    Tarih = DateTime.Now,
                    DosyaYolu = dosyaYolu,
                    Durum = "Bekliyor",
                    YanitTarihi = null
                };

                _context.Talepler.Add(yeniTalep);
                await _context.SaveChangesAsync();

                TempData["Mesaj"] = "Talebiniz başarıyla oluşturuldu.";
                return RedirectToAction("Index", "Bireysel");
            }
            await AnaKategorileriYukleAsync();
            ViewData["Title"] = "Müşteri Paneli";
            return View("Index", model);
        }
       [HttpGet]
        public async Task<IActionResult> BenzerTalepleriBul(string aramaMetni)
        {
            var mevcutKullaniciId = HttpContext.Session.GetInt32("KullaniciId");

            if (!mevcutKullaniciId.HasValue || string.IsNullOrEmpty(aramaMetni) || aramaMetni.Length < 3)
            {
                return Json(new List<object>());
            }

            var aramaKelimeleri = aramaMetni.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var kullaniciTalepleri = await _context.Talepler.Where(t => t.KullaniciId == mevcutKullaniciId.Value)
            .ToListAsync();

            var siraliBenzerTalepler = kullaniciTalepleri
                .Select(t => new
                {
                    Talep = t,
                    BenzerlikPuani = aramaKelimeleri.Sum(k =>
                        (t.Baslik != null && t.Baslik.ToLower().Contains(k) ? 2 : 0) +
                        (t.Aciklama != null && t.Aciklama.ToLower().Contains(k) ? 1 : 0)
                    )
                })
                .Where(x => x.BenzerlikPuani > 0) 
                .OrderByDescending(x => x.BenzerlikPuani) 
                .Take(5)
                .Select(x => new { id = x.Talep.Id, baslik = x.Talep.Baslik, aciklama = x.Talep.Aciklama })
                .ToList();

            return Json(siraliBenzerTalepler);
        }

        public async Task<IActionResult> Taleplerim()
        {
            var (yetkiSonuc, kullaniciId) = await YetkiKontrol();
            if (yetkiSonuc != null)
            {
                return yetkiSonuc;
            }

            var talepler = await _context.Talepler
            .Where(t => t.KullaniciId == kullaniciId.Value)
            .OrderByDescending(t => t.Tarih)
            .ToListAsync();

            foreach (var talep in talepler)
            {
                var kategori = await _context.Kategoriler.FindAsync(talep.KategoriId);
                talep.KategoriAdi = kategori?.Ad ?? "Kategori Yok";
            }

            return View(talepler);
        }

        public async Task<IActionResult> TalepDetay(int id)
        {
            var (yetkiSonuc, kullaniciId) = await YetkiKontrol();
            if (yetkiSonuc != null)
            {
                return yetkiSonuc;
            }
            
            var talep = await _context.Talepler.FirstOrDefaultAsync(t => t.Id == id);

            if (talep == null || talep.KullaniciId != kullaniciId.Value)
            {
                TempData["HataMesaji"] = "Bu talebi görüntüleme yetkiniz yoktur.";
                return RedirectToAction("Taleplerim", "Bireysel");
            }
            
            var kategori = await _context.Kategoriler.FirstOrDefaultAsync(k => k.Id == talep.KategoriId);
            talep.KategoriAdi = kategori?.Ad ?? "Bilinmiyor";

            return View(talep);
        }
    }
}
