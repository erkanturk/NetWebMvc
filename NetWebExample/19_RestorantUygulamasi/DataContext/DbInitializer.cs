using _19_RestorantUygulamasi.Models;

using Microsoft.EntityFrameworkCore;

namespace _19_RestorantUygulamasi.DataContext
{
    public static class DbInitializer
    {
        public static void Initialize(RestorantContext context)
        {
            //context.Database.EnsureCreated();
            context.Database.Migrate();
            if (!context.Masalar.Any())
            {
                context.Masalar.AddRange(
                    Enumerable.Range(1, 20).Select(i => new Masa { MasaNumarasi = i, DoluMu = false })
                    );
                context.SaveChanges();
            }
            if (!context.Kullanicilar.Any())
            {

                context.Kullanicilar.Add(new Kullanici { KullaniciAdi = "Admin", Sifre="1234" , Rol = "Admin" });
                context.SaveChanges();
            }

        }
    }
}
