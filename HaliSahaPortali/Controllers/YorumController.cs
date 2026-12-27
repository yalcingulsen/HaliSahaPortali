using HaliSahaPortali.Data;
using HaliSahaPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HaliSahaPortali.Controllers
{
    [Authorize]
    public class YorumController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public YorumController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Giriş yapan kullanıcı tesise puan ve yorum bırakır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle([Bind("TesisId,Puan,Metin")] Yorum yorum)
        {
            // Kullanıcı bilgisi formdan gelmiyor, aşağıda biz atıyoruz
            ModelState.Remove("KullaniciId");

            if (!await _context.Tesisler.AnyAsync(t => t.Id == yorum.TesisId))
                return NotFound();

            if (!ModelState.IsValid)
            {
                TempData["Hata"] = "Yorum kaydedilemedi. 1-5 arası puan seçin ve en fazla 500 karakter yorum yazın.";
                return RedirectToAction("TesisDetay", "Kesfet", new { id = yorum.TesisId });
            }

            yorum.KullaniciId = _userManager.GetUserId(User)!;
            yorum.Tarih = DateTime.UtcNow;
            _context.Yorumlar.Add(yorum);
            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Yorumun eklendi.";
            return RedirectToAction("TesisDetay", "Kesfet", new { id = yorum.TesisId });
        }

        // Admin: tüm yorumlar
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Tumu()
        {
            var liste = await _context.Yorumlar
                .Include(y => y.Tesis)
                .Include(y => y.Kullanici)
                .OrderByDescending(y => y.Tarih)
                .ToListAsync();
            return View(liste);
        }

        // Admin: uygunsuz yorumu siler
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Sil(int id)
        {
            var yorum = await _context.Yorumlar.FindAsync(id);
            if (yorum == null) return NotFound();

            _context.Yorumlar.Remove(yorum);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Yorum silindi.";
            return RedirectToAction(nameof(Tumu));
        }
    }
}
