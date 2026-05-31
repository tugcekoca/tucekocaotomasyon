using System.Data.Entity;

namespace tucekocaotomasyon
{
    internal class MusteriDbContext : DbContext
    {
        public MusteriDbContext() : base("MusteriDbContext")
        {
            Database.SetInitializer<MusteriDbContext>(null);
        }

        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Oda> Odalar { get; set; }
        public DbSet<Tur> Turler { get; set; }
        public DbSet<Rezervasyon> Rezervasyonlar { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Musteri>().ToTable("Tablo_Musteri", "dbo");
            modelBuilder.Entity<Oda>().ToTable("Tablo_Oda", "dbo");
            modelBuilder.Entity<Tur>().ToTable("Tablo_OdaTuru", "dbo");
            modelBuilder.Entity<Rezervasyon>().ToTable("Tablo_Rezervasyon", "dbo");

            base.OnModelCreating(modelBuilder);
        }
    }
}