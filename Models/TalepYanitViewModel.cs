using Microsoft.AspNetCore.Http;
using System; // DateTime için
using System.ComponentModel.DataAnnotations; // Display için

namespace ProjectBasics.Models
{
    public class TalepYanitViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Talep Başlığı")]
        public string Baslik { get; set; }

        [Display(Name = "Talep İçeriği")]
        public string Icerik { get; set; } // Bu, Talep modelindeki Aciklama'ya karşılık gelir

        [Display(Name = "Kategori")]
        public string KategoriAdi { get; set; }

        // Yeni Eklenenler
        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime Tarih { get; set; } 

        [Display(Name = "Orijinal Talep Dosyası")]
        public string? DosyaYolu { get; set; } 

        [Required(ErrorMessage = "Yanıt alanı boş bırakılamaz.")]
        [Display(Name = "Yanıtınız")]
        public string Yanit { get; set; }

        [Display(Name = "Yanıt Dosyası Yükle")] 
        public IFormFile? YuklenenDosya { get; set; } 
    }
}
