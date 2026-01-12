using IcraKatibimHesapService.Domain.Entities;
using IcraKatibimHesapService.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace IcraKatibimHesapService.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<IcraDosyasi> IcraDosyalari => Set<IcraDosyasi>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
        public static void Seed(AppDbContext context)
        {
            if (context.IcraDosyalari.Any())
                return;

            var dosya = new IcraDosyasi
            {
                AsilAlacak = 100_000m,
                FaizOrani = 24,
                FaizBaslangicTarihi = new DateTime(2023, 1, 1),
                FaizTuru = FaizTuru.Yasal,
                Masraflar =
        {
            new Masraf
            {
                Tutar = 1_200m,
                Tarih = DateTime.Today.AddMonths(-2),
                Tur = "Tebligat"
            },
            new Masraf
            {
                Tutar = 350m,
                Tarih = DateTime.Today.AddMonths(-1),
                Tur = "Harç"
            }
        },
                Tahsilatlar =
        {
            new Tahsilat
            {
                Tutar = 10_000m,
                Tarih = DateTime.Today.AddMonths(-1)
            }
        }
            };

            context.IcraDosyalari.Add(dosya);
            context.SaveChanges();
        }

    }
}
