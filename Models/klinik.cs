using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models
{
    public class Klinik
buraya {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Klinik Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres bilgisi zorunludur.")]//..
        [StringLength(250)]
        [Display(Name = "Adres")]
        public string Adres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Çalışma saatleri zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Çalışma Saatleri")]// bura ek gelir mi 
        public string CalismaSaatleri { get; set; } = string.Empty;
    }
}