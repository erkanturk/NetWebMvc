using _19_RestorantUygulamasi.DataContext;
using _19_RestorantUygulamasi.Filters;
using _19_RestorantUygulamasi.Helpers;
using _19_RestorantUygulamasi.Models;
using _19_RestorantUygulamasi.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _19_RestorantUygulamasi.Controllers;

[GirisKontrol]
public class GarsonController(RestorantContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var masalar = await context.Masalar.OrderBy(m => m.MasaNumarasi).ToListAsync();
        var liste = new List<MasaListeViewModel>();
        foreach (var masa in masalar)
        {
            liste.Add(new MasaListeViewModel
            {
                Masa = masa,
                AktifRezervasyon = await AktifRezervasyonGetir(masa.Id)
            });
        }
        return View(liste);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DurumDegistir(int masaId)
    {
        var masa = await context.Masalar.FindAsync(masaId);
        if (masa is null)
        {
            return NotFound("Masa bulunamadı");
        }
        if (masa.DoluMu)
        {
            masa.DoluMu = false;
        }
        else
        {
            masa.DoluMu = true;
        }
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> RezervasyonAktifEt(int rezervasyonId)
    {
        var rezervasyon = await context.Rezervasyonlar.FindAsync(rezervasyonId);
        if (rezervasyon is null)
        {
            return NotFound("Rezervasyon bulunamadı");
        }
        var masa = await context.Masalar.FindAsync(rezervasyon.MasaId);
        if (masa is null)
        {
            return NotFound("Masa bulunamadı");
        }
        masa.DoluMu = true;
        await context.SaveChangesAsync();
        HttpContext.Session.SetInt32(SessionKeys.AktifRezervasyon(masa.Id), rezervasyon.Id);
        return RedirectToAction(nameof(MasaDetay), new {masaId=masa.Id});
    }
    public async Task<IActionResult> MasaDetay(int masaId)
    {
        var masa = await context.Masalar.FindAsync(masaId);
        if (masa is null)
        {
            return NotFound("Masa bulunamadı");
        }
        var bugun = DateTime.Today;
        var bugunRezervasyonlar = await context.Rezervasyonlar.Where(r => r.MasaId == masaId && r.RezervasyonTarihi.Date == bugun)
            .OrderBy(r => r.RezervasyonTarihi).ToListAsync();
        var viewModel = new MasaDetayViewModel
        {
            Masa=masa,
            BugunRezervasyonlar=bugunRezervasyonlar,
            AktifRezervasyonId=HttpContext.Session.GetInt32(SessionKeys.AktifRezervasyon(masaId))
        };
        return View(viewModel);
    }
    [HttpPost]
    public async Task<IActionResult> MasayiBosalt(int masaId)
    {
        var masa = await context.Masalar.FindAsync(masaId);
        if (masa is null)
        {
            return NotFound("Masa bulunamadı");
        }
        var aktifId = HttpContext.Session.GetInt32(SessionKeys.AktifRezervasyon(masaId));
        if (aktifId.HasValue)
        {
            var aktif = await context.Rezervasyonlar.FindAsync(aktifId.Value);
            if (aktif is not null)
            {
                context.Rezervasyonlar.Remove(aktif);
            }
        }
        masa.DoluMu = false;
        HttpContext.Session.Remove(SessionKeys.AktifRezervasyon(masaId));
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(MasaDetay), new { masaId });
    }
    private async Task<Rezervasyon?> AktifRezervasyonGetir(int masaId)
    {
        var aktifId = HttpContext.Session.GetInt32(SessionKeys.AktifRezervasyon(masaId));
        return aktifId.HasValue?await context.Rezervasyonlar.FindAsync(aktifId.Value):null;
    }
}
