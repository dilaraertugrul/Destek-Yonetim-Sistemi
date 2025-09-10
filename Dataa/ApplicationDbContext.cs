using Microsoft.EntityFrameworkCore;
using ProjectBasics.Models;

namespace ProjectBasics.Data
{
     public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Talep> Talepler { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<MusteriDetay> MusteriDetay { get; set; }
    }
}
