using Microsoft.AspNetCore.Http; 
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic; 

namespace ProjectBasics.Models
{
    public class TalepOluşturViewModel
    {
        [Required(ErrorMessage = "Talep başlığı zorunludur.")]
        [StringLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir.")]
        public string Baslik { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
        public string Aciklama { get; set; }

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        public int KategoriId { get; set; } 

        public IFormFile? Dosya { get; set; } 
    }
}