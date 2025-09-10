using System.ComponentModel.DataAnnotations; 

namespace ProjectBasics.Models 
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "TC Kimlik No zorunludur.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "TC Kimlik No 11 karakter olmalıdır.")]
        public string TcNo { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Şifre tam olarak 6 karakter olmalıdır.")] 
        [DataType(DataType.Password)] 
        public string Sifre { get; set; }

        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre Tekrar")] 
        [Compare("Sifre", ErrorMessage = "Şifreler eşleşmiyor.")] 
        public string SifreTekrar { get; set; }

        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(50)]
        public string Ad { get; set; }

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(50)]
        public string Soyad { get; set; }

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")] 
        public string Eposta { get; set; }

        [Required(ErrorMessage = "Telefon alanı zorunludur.")]
        [StringLength(15)]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")] 
        public string Telefon { get; set; }

        [StringLength(500)] 
        public string Adres { get; set; }
    }
}