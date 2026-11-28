using System.ComponentModel.DataAnnotations;

namespace _19_RestorantUygulamasi.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Kullanıcı adı zorunludur")]
        [Display(Name ="Kullanıcı Adı")]
        public string KullaniciAdi {  get; set; }
        [Required(ErrorMessage ="Şifre Zorunludur")]
        [Display(Name = "Şifre")]
        public string Sifre {  get; set; }

        public string Rol { get; set; } = "Garson";
    }
}
