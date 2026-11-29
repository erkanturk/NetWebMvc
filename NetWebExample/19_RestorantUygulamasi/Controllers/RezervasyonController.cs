using _19_RestorantUygulamasi.DataContext;
using _19_RestorantUygulamasi.Helpers;
using _19_RestorantUygulamasi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _19_RestorantUygulamasi.Controllers
{
    public class RezervasyonController(RestorantContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var kayitlar = await context.LogTablosu.OrderByDescending(l => l.RezervasyonTarihi).ToListAsync();
            return View(kayitlar);
        }
        public async Task<IActionResult> Detay(int masaId)
        {
            var masa = await context.Masalar.FindAsync(masaId);
            if (masa is null)
            {
                return NotFound("Masa bulunamadı");
            }
            var rezervasyonlar = await context.Rezervasyonlar
                .Where(r => r.MasaId == masaId && r.RezervasyonTarihi >= DateTime.Today).OrderBy(r => r.RezervasyonTarihi).ToListAsync();
            MasaBilgisiniAktar(masa);
            return View(rezervasyonlar);

        }
        public async Task<IActionResult> Ekle(int masaId)
        {

            var masa = await context.Masalar.FindAsync(masaId);
            if (masa is null)
            {
                return NotFound("Masa bulunamadı");
            }
            MasaBilgisiniAktar(masa);
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(int masaId, string musteriAdi, DateTime rezervasyonTarihi)
        {

            var masa = await context.Masalar.FindAsync(masaId);
            if (masa is null)
            {
                return NotFound("Masa bulunamadı");
            }
            if (await AyniGunRezervasyonVarMi(masaId, rezervasyonTarihi))
            {
                ViewBag.ErrorMessage = "Bu masada seçinlen tarihte müsaitlik yok";
                MasaBilgisiniAktar(masa);
                return View();
            }
            context.Rezervasyonlar.Add(new Rezervasyon { MasaId = masaId, MusteriAdi = musteriAdi, RezervasyonTarihi = rezervasyonTarihi });
            context.LogTablosu.Add(new LogTablosu { MasaId = masaId, MusteriAdi = musteriAdi, RezervasyonTarihi = rezervasyonTarihi });
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Detay), new { masaId });
        }
        public async Task<IActionResult> Duzenle(int id)
        {
            var rezervasyon = await context.Rezervasyonlar
                .Include(r => r.Masa)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (rezervasyon is null)
            {
                return NotFound("Rezervasyon bulunamadı");
            }
            MasaBilgisiniAktar(rezervasyon.Masa);
            return View(rezervasyon);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, string musteriAdi, DateTime rezervasyonTarihi)
        {
            var rezervasyon = await context.Rezervasyonlar
                .Include(r => r.Masa)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (rezervasyon is null)
            {
                return NotFound("Rezervasyon bulunamadı");
            }
            if (await AyniGunRezervasyonVarMi(rezervasyon.MasaId, rezervasyonTarihi, haricId: id))
            {
                ViewBag.ErrorMessage = "Bu masada seçilen tarihte başka bir rezervasyon var";
                MasaBilgisiniAktar(rezervasyon.Masa);
                return View(rezervasyon);
            }
            rezervasyon.MusteriAdi = musteriAdi;
            rezervasyon.RezervasyonTarihi = rezervasyonTarihi;
            await context.SaveChangesAsync  ();
            return RedirectToAction(nameof(Detay), new { masaId = rezervasyon.MasaId });
        }
        public async Task<IActionResult> Sil(int id)
        {

            var rezervasyon = await context.Rezervasyonlar.Include(r => r.Masa).FirstOrDefaultAsync(r => r.Id == id);
            if (rezervasyon is null)
            {
                return NotFound("Rezervasyon bulunamadı");
            }
            MasaBilgisiniAktar(rezervasyon.Masa);
            return View(rezervasyon);
        }
        [HttpPost,ActionName("Sil")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SilOnay(int id)
        {

            var rezervasyon = await context.Rezervasyonlar.Include(r => r.Masa).FirstOrDefaultAsync(r => r.Id == id);
            if (rezervasyon is null)
            {
                return NotFound("Rezervasyon bulunamadı");
            }
            var masaId = rezervasyon.MasaId;
            context.Rezervasyonlar.Remove(rezervasyon);
            var aktifKey = SessionKeys.AktifRezervasyon(masaId);
            if (HttpContext.Session.GetInt32(aktifKey) == id)
            {
                rezervasyon.Masa.DoluMu = false;
                HttpContext.Session.Remove(aktifKey);
            }
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Detay), new { masaId });

        }
        private Task<bool> AyniGunRezervasyonVarMi(int masaId, DateTime tarih, int? haricId = null)
        {
            var gun = tarih.Date;
            return context.Rezervasyonlar.AnyAsync(r => r.MasaId == masaId && r.RezervasyonTarihi.Date == gun && (haricId == null || r.Id != haricId));
        }
        private void MasaBilgisiniAktar(Masa masa)
        {
            ViewBag.MasaId = masa.Id;
            ViewBag.MasaNumarasi = masa.MasaNumarasi;
        }
    }
}
