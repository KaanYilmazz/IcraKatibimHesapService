using IcraKatibimHesapService.Application.DTOs;
using IcraKatibimHesapService.Domain.Entities;

namespace IcraKatibimHesapService.Application.Interfaces
{
    public interface IDosyaHesapService
    {
        DosyaHesapResponseDto Hesapla(IcraDosyasi dosya, DateTime hesapTarihi);
    }
}
