using IcraKatibimHesapService.Domain.Entities;
using IcraKatibimHesapService.Domain.ValueObjects;

namespace IcraKatibimHesapService.Application.Interfaces
{
    public interface IHesapDokumService
    {
        List<HesapSatiri> Hesapla(IcraDosyasi dosya, DateTime hesapTarihi);
    }
}
