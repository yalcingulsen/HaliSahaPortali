using HaliSahaPortali.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HaliSahaPortali.Controllers
{
    // Herkese açık sayfalar: tesis ve saha listeleme, filtreleme, detay
    public class KesfetController : Controller
    {
        private readonly AppDbContext _context;

        public KesfetController(AppDbContext context)
        {
            _context = context;
        }

        // /Kesfet/Tesisler?ara=...&ilce=...
        public async Task<IActionResult> Tesisler(string? ara, string? ilce)
        {
            var sorgu = _context.Tesisler.Include(t => t.Sahalar).Include(t => t.Yorumlar).AsQueryable();

            if (!string.IsNullOrWhiteSpace(ara))
                sorgu = sorgu.Where(t => t.Ad.ToLower().Contains(ara.ToLower()));

            if (!string.IsNullOrWhiteSpace(ilce))
                sorgu = sorgu.Where(t => t.Ilce == ilce);

            ViewBag.Ilceler = await _context.Tesisler
                .Select(t => t.Ilce).Distinct().OrderBy(i => i).ToListAsync();
            ViewBag.Ara = ara;
            ViewBag.Ilce = ilce;

            return View(await sorgu.OrderBy(t => t.Ad).ToListAsync());
        }

        // /Kesfet/TesisDetay/5
        public async Task<IActionResult> TesisDetay(int id)
        {
            var tesis = await _context.Tesisler
                .Include(t => t.Sahalar)
                .Include(t => t.Yorumlar).ThenInclude(y => y.Kullanici)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tesis == null) return NotFound();
            return View(tesis);
        }

        // /Kesfet/Sahalar?zemin=...&kapali=true&maxUcret=...
        public async Task<IActionResult> Sahalar(string? zemin, bool? kapali, decimal? maxUcret)
        {
            var sorgu = _context.Sahalar.Include(s => s.Tesis).AsQueryable();

            if (!string.IsNullOrWhiteSpace(zemin))
                sorgu = sorgu.Where(s => s.ZeminTuru == zemin);

            if (kapali.HasValue)
                sorgu = sorgu.Where(s => s.KapaliMi == kapali.Value);

            if (maxUcret.HasValue)
                sorgu = sorgu.Where(s => s.SaatlikUcret <= maxUcret.Value);

            ViewBag.Zeminler = await _context.Sahalar
                .Select(s => s.ZeminTuru).Distinct().OrderBy(z => z).ToListAsync();
            ViewBag.Zemin = zemin;
            ViewBag.Kapali = kapali;
            ViewBag.MaxUcret = maxUcret;

            return View(await sorgu.OrderBy(s => s.SaatlikUcret).ToListAsync());
        }
    }
}