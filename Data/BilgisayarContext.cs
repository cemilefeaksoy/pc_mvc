using Microsoft.EntityFrameworkCore;
using deneme_api.Models;

namespace deneme_api.Data;

public class BilgisayarContext : DbContext
{
    public BilgisayarContext(DbContextOptions<BilgisayarContext> options)
        : base(options)
    {
    }

    public DbSet<Bilgisayar> Bilgisayarlar { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Bilgisayar>().HasData(
            new Bilgisayar
            {
                Id = 1,
                Ad = "Oyun Canavarı",
                Ram = 32,
                Cpu = "Ryzen 7 7800X3D",
                Gpu = "RTX 4080",
                Disk = "1TB NVMe",
                Fiyat = 89000
            },
            new Bilgisayar
            {
                Id = 2,
                Ad = "İş İstasyonu",
                Ram = 64,
                Cpu = "Intel i9-14900K",
                Gpu = "RTX 4070",
                Disk = "2TB NVMe",
                Fiyat = 115000
            }
        );
    }
}
