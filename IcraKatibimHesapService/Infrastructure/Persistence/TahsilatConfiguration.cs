using IcraKatibimHesapService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IcraKatibimHesapService.Infrastructure.Persistence
{
    public class TahsilatConfiguration : IEntityTypeConfiguration<Tahsilat>
    {
        public void Configure(EntityTypeBuilder<Tahsilat> builder)
        {
            builder.Property(x => x.Tutar)
                .HasPrecision(18, 2);
        }
    }
}
