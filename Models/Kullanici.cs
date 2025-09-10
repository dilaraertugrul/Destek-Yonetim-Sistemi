using System.ComponentModel.DataAnnotations;

namespace ProjectBasics.Models
{
    public class Kullanici : Base
    {
        public string TcNo { get; set; }
        public string KullaniciTipi { get; set; }  
        [Required]
        public string SifreHash { get; set; } 

        [Required]
        public string SifreTuzu { get; set; }  
    }
}
