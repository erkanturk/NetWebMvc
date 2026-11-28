namespace _19_RestorantUygulamasi.Helpers
{
    public static class SessionKeys
    {
        public const string KullaniciAdi = "KullaniciAdi";
        public const string Rol = "Rol";
        public static string AktifRezervasyon(int masaId) => $"AktifRezervasyon_{masaId}";
    }
}
