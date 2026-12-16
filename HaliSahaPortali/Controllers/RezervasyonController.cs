using HaliSahaPortali.Data;
using HaliSahaPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HaliSahaPortali.Controllers
{
    [Authorize]
    public class RezervasyonController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public RezervasyonController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Rezervasyon formu
        public IActionResult Olustur(int? sahaId)
        {
            ViewBag.SahaId = new SelectList(_context.Sahalar, "Id", "Ad", sahaId);
            return View(new Rezervasyon { SahaId = sahaId ?? 0, Tarih = DateOnly.FromDateTime(DateTime.Today) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Olustur(Rezervasyon rezervasyon)
        {
            ModelState.Remove("KullaniciId");

            if (rezervasyon.Tarih < DateOnly.FromDateTime(DateTime.Today))
                ModelState.AddModelError("Tarih", "Geçmiş bir tarihe rezervasyon yapılamaz.");

            bool doluMu = await _context.Rezervasyonlar.AnyAsync(r =>
                r.SahaId == rezervasyon.SahaId &&
                r.Tarih == rezervasyon.Tarih &&
                r.BaslangicSaati == rezervasyon.BaslangicSaati &&
                !r.IptalEdildi);

            if (doluMu)
                ModelState.AddModelError("", "Bu saha o tarih ve saatte dolu. Başka bir saat seçin.");

            if (!ModelState.IsValid)
            {
                ViewBag.SahaId = new SelectList(_context.Sahalar, "Id", "Ad", rezervasyon.SahaId);
                return View(rezervasyon);
            }

            rezervasyon.KullaniciId = _userManager.GetUserId(User)!;
            _context.Rezervasyonlar.Add(rezervasyon);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Rezervasyonun oluşturuldu.";
            return RedirectToAction(nameof(Rezervasyonlarim));
        }

        // Kullanıcının kendi rezervasyonları
        public async Task<IActionResult> Rezervasyonlarim()
        {
            var kullaniciId = _userManager.GetUserId(User);
            var liste = await _context.Rezervasyonlar
                .Include(r => r.Saha)
                .Where(r => r.KullaniciId == kullaniciId)
                .OrderByDescending(r => r.Tarih).ThenBy(r => r.BaslangicSaati)
                .ToListAsync();
            return View(liste);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Iptal(int id)
        {
            var kullaniciId = _userManager.GetUserId(User);
            var rez = await _context.Rezervasyonlar
                .FirstOrDefaultAsync(r => r.Id == id && r.KullaniciId == kullaniciId);
            if (rez == null) return NotFound();

            rez.IptalEdildi = true;
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Rezervasyon iptal edildi.";
            return RedirectToAction(nameof(Rezervasyonlarim));
        }

        // Admin: tüm rezervasyonlar
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Tumu()
        {
            var liste = await _context.Rezervasyonlar
                .Include(r => r.Saha)
                .Include(r => r.Kullanici)
                .OrderByDescending(r => r.Tarih).ThenBy(r => r.BaslangicSaati)
                .ToListAsync();
            return View(liste);
        }
    }
}