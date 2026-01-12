using IcraKatibimHesapService.Application.DTOs;
using IcraKatibimHesapService.Application.Interfaces;
using IcraKatibimHesapService.Domain.Entities;

namespace IcraKatibimHesapService.Application.Services
{
    public class DosyaHesapService : IDosyaHesapService
    {
        private readonly ITahsilatDagitimService _dagitimService;

        public DosyaHesapService(ITahsilatDagitimService dagitimService)
        {
            _dagitimService = dagitimService;
        }
        public DosyaHesapResponseDto Hesapla(IcraDosyasi dosya, DateTime hesapTarihi)
        {
            var gun = (hesapTarihi - dosya.FaizBaslangicTarihi).Days;
            if (gun < 0) gun = 0;

            var isleyenFaiz =
                dosya.AsilAlacak * dosya.FaizOrani / 100 * gun / 365;

            var toplamMasraf = dosya.Masraflar.Sum(x => x.Tutar);
            var toplamTahsilat = dosya.Tahsilatlar.Sum(x => x.Tutar);

            var dagitim = _dagitimService.Dagit(
                toplamTahsilat,
                isleyenFaiz,
                toplamMasraf,
                dosya.AsilAlacak
            );

            var kalanFaiz = isleyenFaiz - dagitim.FaizeGiden;
            var kalanMasraf = toplamMasraf - dagitim.MasrafaGiden;
            var kalanAnapara = dosya.AsilAlacak - dagitim.AnaparayaGiden;

            return new DosyaHesapResponseDto
            {
                AsilAlacak = dosya.AsilAlacak,
                IsleyenFaiz = Math.Round(kalanFaiz, 2),
                ToplamMasraf = Math.Round(kalanMasraf, 2),
                ToplamTahsilat = toplamTahsilat,
                GuncelBakiye = Math.Round(
                    kalanFaiz + kalanMasraf + kalanAnapara, 2)
            };
        }
    }
}
