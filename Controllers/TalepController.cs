using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectBasics.Data;
using ProjectBasics.Models;

[Route("Talep")]
public class TalepController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _hostEnvironment;

    // Dosya yükleme için IWebHostEnvironment servisi eklendi
    public TalepController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
    {
        _context = context;
        _hostEnvironment = hostEnvironment;
    }

    // Kategorileri hem GET hem de POST metotları için yükleyen yardımcı metot
    private async Task KategorileriYukleAsync()
    {
        var kategoriler = await _context.Kategoriler.Where(k => k.UstKategoriId == null).ToListAsync();
        ViewBag.Kategoriler = new SelectList(kategoriler, "Id", "Ad");
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null)
        {
            TempData["HataMesaji"] = "Talep oluşturmak için giriş yapmalısınız.";
            return RedirectToAction("Index", "Login");
        }
        
        await KategorileriYukleAsync();
        return View(new TalepOluşturViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Kaydet(TalepOluşturViewModel model)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null)
        {
            return Unauthorized();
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
            await _context.SaveChangesAsync(); // Asenkron kaydetme

            TempData["BasariliMesaj"] = "Talebiniz başarıyla gönderildi.";
            return RedirectToAction("Index", "Home");
        }

        // Doğrulama başarısız olursa, kategorileri tekrar yükle ve view'i döndür
        await KategorileriYukleAsync();
        return View("Index", model);
    }
}
