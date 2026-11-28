using _19_RestorantUygulamasi.Models;
using Microsoft.EntityFrameworkCore;

namespace _19_RestorantUygulamasi.DataContext
{
    public class RestorantContext(DbContextOptions<RestorantContext> options):DbContext(options)
    {
        public DbSet<Masa> Masalar => Set<Masa>();
        public DbSet<Rezervasyon> Rezervasyonlar=>Set<Rezervasyon>();
        public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
        public DbSet<LogTablosu> LogTablosu => Set<LogTablosu>();
    }
}
