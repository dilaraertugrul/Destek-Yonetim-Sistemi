namespace ProjectBasics.Models
{
    public class Kategori : Base
    {
        public string Ad { get; set; } // base al
        
        public int? UstKategoriId { get; set; }

        public virtual Kategori UstKategori { get; set; }  // sil
        public virtual ICollection<Kategori> AltKategoriler { get; set; } 
    }
}