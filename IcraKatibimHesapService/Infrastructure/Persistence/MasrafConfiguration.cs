using IcraKatibimHesapService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IcraKatibimHesapService.Infrastructure.Persistence
{
    public class MasrafConfiguration : IEntityTypeConfiguration<Masraf>
    {
        public void Configure(EntityTypeBuilder<Masraf> builder)
        {
            builder.Property(x => x.Tutar)
                .HasPrecision(18, 2);
        }
    }
}
