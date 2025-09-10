using Microsoft.AspNetCore.Mvc;
using ProjectBasics.Data;
using ProjectBasics.Models;
using System.Linq;

public class KategoriController : Controller
{
    private readonly ApplicationDbContext _context;

    public KategoriController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult UstKategoriler()
    {
        var ustKategoriler = _context.Kategoriler
            .Where(k => k.UstKategoriId == null)
            .ToList();

        return View(ustKategoriler);
    }
    public IActionResult AltKategoriler(int ustKategoriId)
    {
        var altKategoriler = _context.Kategoriler
            .Where(k => k.UstKategoriId == ustKategoriId)
            .ToList();

        return View(altKategoriler);
    }
}
