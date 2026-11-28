using _19_RestorantUygulamasi.Models;

namespace _19_RestorantUygulamasi.ViewModel
{
    public class MasaListeViewModel
    {
        public required Masa Masa { get; set; }
        public Rezervasyon? AktifRezervasyon { get; set; }
    }
}
