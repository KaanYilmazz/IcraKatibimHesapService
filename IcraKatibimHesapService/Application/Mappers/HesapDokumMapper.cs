using IcraKatibimHesapService.Application.DTOs;
using IcraKatibimHesapService.Domain.ValueObjects;

namespace IcraKatibimHesapService.Application.Mappers
{
    public static class HesapDokumMapper
    {
        public static HesapDokumResponseDto ToDto(this HesapSatiri s)
        {
            return new HesapDokumResponseDto
            {
                Tarih = s.Tarih,
                Islem = s.Islem,
                IsleyenFaiz = s.IsleyenFaiz,
                Tahsilat = s.Tahsilat,
                FaizeGiden = s.FaizeGiden,
                MasrafaGiden = s.MasrafaGiden,
                AnaparayaGiden = s.AnaparayaGiden,
                KalanAnapara = s.KalanAnapara,
                KalanFaiz = s.KalanFaiz,
                KalanMasraf = s.KalanMasraf
            };
        }
    }

}
