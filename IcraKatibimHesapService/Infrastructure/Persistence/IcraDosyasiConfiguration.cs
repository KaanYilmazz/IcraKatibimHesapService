using IcraKatibimHesapService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IcraKatibimHesapService.Infrastructure.Persistence
{
    public class IcraDosyasiConfiguration : IEntityTypeConfiguration<IcraDosyasi>
    {
        public void Configure(EntityTypeBuilder<IcraDosyasi> builder)
        {
            builder.Property(x => x.AsilAlacak)
                .HasPrecision(18, 2);

            builder.Property(x => x.FaizOrani)
                .HasPrecision(5, 2);

            builder.HasMany(x => x.Masraflar);
            builder.HasMany(x => x.Tahsilatlar);
        }
    }
}
