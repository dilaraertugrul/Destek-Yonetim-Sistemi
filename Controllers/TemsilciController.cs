using Microsoft.AspNetCore.Mvc;
using ProjectBasics.Data;
using ProjectBasics.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjectBasics.Controllers
{
    public class TemsilciController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TemsilciController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<IActionResult> YetkiKontrol()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (!kullaniciId.HasValue)
            {
                TempData["HataMesaji"] = "Lütfen giriş yapınız.";
                return RedirectToAction("Index", "Login");
            }
            var kullanici = await _context.Kullanicilar.FirstOrDefaultAsync(k => k.Id == kullaniciId.Value && k.KullaniciTipi == "Temsilci");

            if (kullanici == null)
            {
                TempData["HataMesaji"] = "Bu sayfaya erişim yetkiniz yoktur.";
                return RedirectToAction("Index", "Login");
            }

            return null;
        }

        public async Task<IActionResult> Index()
        {
            var yetkiSonuc = await YetkiKontrol();
            if (yetkiSonuc != null)
            {
                return yetkiSonuc;
            }

            var bekleyenTalepSayisi = await _context.Talepler.CountAsync(t => t.Durum == "Bekliyor");
            var yanitlananTalepSayisi = await _context.Talepler.CountAsync(t => t.Durum == "Yanıtlandı");
            var toplamTalepSayisi = await _context.Talepler.CountAsync();

            ViewData["Title"] = "Temsilci Paneli";
            ViewBag.BekleyenTalepSayisi = bekleyenTalepSayisi;
            ViewBag.YanitlananTalepSayisi = yanitlananTalepSayisi;
            ViewBag.ToplamTalepSayisi = toplamTalepSayisi;
            return View();
        }
        public async Task<IActionResult> TalepleriListele(string durum)
        {
            var yetkiSonuc = await YetkiKontrol();
            if (yetkiSonuc != null)
            {
                return yetkiSonuc;
            }
            var query = _context.Talepler.AsQueryable();

            if (!string.IsNullOrEmpty(durum)){
                query = query.Where(t => t.Durum == durum);
                ViewBag.CurrentStatus = durum; 
            }
            else{
                ViewBag.CurrentStatus = "Tüm Talepler"; 
            }
            var talepler = await query.ToListAsync();

            foreach (var talep in talepler){
                var kategori = await _context.Kategoriler.FirstOrDefaultAsync(k => k.Id == talep.KategoriId);
                talep.KategoriAdi = kategori != null ? kategori.Ad : "Bilinmiyor";
            }
            var gruplanmisTalepler = talepler.GroupBy(t => t.KullaniciId).ToList();

            return View(gruplanmisTalepler);
        }

        public async Task<IActionResult> TalepDetay(int id)
        {
            var yetkiSonuc = await YetkiKontrol();
            if (yetkiSonuc != null)
            {
                return yetkiSonuc;
            }

            var talep = await _context.Talepler.FirstOrDefaultAsync(t => t.Id == id);

            if (talep == null)
            {
                return NotFound();
            }

            // Kategori bilgisini manuel olarak çektim
            var kategori = await _context.Kategoriler.FirstOrDefaultAsync(k => k.Id == talep.KategoriId);
            talep.KategoriAdi = kategori != null ? kategori.Ad : "Bilinmiyor";

            return View(talep);
        } 
        [HttpGet]
public async Task<IActionResult> Yanitla(int id)
{
            var yetkiSonuc = await YetkiKontrol();
            if (yetkiSonuc != null)
            {
                return yetkiSonuc;
            }

    var talep = await _context.Talepler.FirstOrDefaultAsync(t => t.Id == id);

    if (talep == null)
    {
        return NotFound();
    }
    var kategori = await _context.Kategoriler.FirstOrDefaultAsync(k => k.Id == talep.KategoriId);
    talep.KategoriAdi = kategori != null ? kategori.Ad : "Bilinmiyor";
    var viewModel = new TalepYanitViewModel
    {
        Id = talep.Id,
        Baslik = talep.Baslik,
        Icerik = talep.Aciklama, 
        KategoriAdi = talep.KategoriAdi,
        Tarih = talep.Tarih,
        DosyaYolu = talep.DosyaYolu,
        Yanit = talep.Yanit
    };

    return View(viewModel); 
}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Yanitla(Talep talepModel)
        {
            var yetkiSonuc = await YetkiKontrol();
            if (yetkiSonuc != null){
                return yetkiSonuc;
            }

            var mevcutTalep = await _context.Talepler.FirstOrDefaultAsync(t => t.Id == talepModel.Id);

            if (mevcutTalep == null){
                return NotFound();
            }

            mevcutTalep.Yanit = talepModel.Yanit;
            mevcutTalep.YanitTarihi = DateTime.Now;
            mevcutTalep.Durum = "Yanıtlandı";

            _context.Talepler.Update(mevcutTalep);
            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Talep başarıyla yanıtlandı.";
            return RedirectToAction("TalepleriListele");
        }
    }
}
