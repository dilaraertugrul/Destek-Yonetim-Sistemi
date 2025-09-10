using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectBasics.Models
{
    public class Talep : Base
    {
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string? DosyaYolu { get; set; }
        public int KullaniciId { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;

        [ForeignKey("Kategori")]
        public int KategoriId { get; set; }

        [NotMapped]
        public string? KategoriAdi { get; set; }
        public string Durum { get; set; } = "Bekliyor";

        public string? Yanit { get; set; }
        public DateTime? YanitTarihi { get; set; }
        public string? YanitDosyaYolu { get; set; }
        
    }
}
