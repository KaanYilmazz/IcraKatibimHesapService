using IcraKatibimHesapService.Application.Interfaces;
using IcraKatibimHesapService.Domain.Entities;
using IcraKatibimHesapService.Domain.ValueObjects;

namespace IcraKatibimHesapService.Application.Services
{
    public class HesapDokumService : IHesapDokumService
    {
        private readonly ITahsilatDagitimService _dagitimService;

        public HesapDokumService(ITahsilatDagitimService dagitimService)
        {
            _dagitimService = dagitimService;
        }

        public List<HesapSatiri> Hesapla(IcraDosyasi dosya, DateTime hesapTarihi)
        {
            var satirlar = new List<HesapSatiri>();

            decimal kalanAnapara = dosya.AsilAlacak;
            decimal kalanFaiz = 0;
            decimal kalanMasraf = dosya.Masraflar.Sum(x => x.Tutar);

            DateTime sonTarih = dosya.FaizBaslangicTarihi;

            var tahsilatlar = dosya.Tahsilatlar
                .OrderBy(x => x.Tarih)
                .ToList();

            foreach (var tahsilat in tahsilatlar)
            {
                // 1️⃣ Faiz işlet (son tarihten tahsilat tarihine kadar)
                var gun = (tahsilat.Tarih - sonTarih).Days;
                if (gun < 0) gun = 0;

                var isleyenFaiz =
                    kalanAnapara * dosya.FaizOrani / 100 * gun / 365;

                kalanFaiz += isleyenFaiz;

                // 2️⃣ Tahsilatı dağıt
                var dagitim = _dagitimService.Dagit(
                    tahsilat.Tutar,
                    kalanFaiz,
                    kalanMasraf,
                    kalanAnapara
                );

                kalanFaiz -= dagitim.FaizeGiden;
                kalanMasraf -= dagitim.MasrafaGiden;
                kalanAnapara -= dagitim.AnaparayaGiden;

                // 3️⃣ Satırı yaz
                satirlar.Add(new HesapSatiri
                {
                    Tarih = tahsilat.Tarih,
                    Islem = "Tahsilat",
                    IsleyenFaiz = Math.Round(isleyenFaiz, 2),
                    Tahsilat = tahsilat.Tutar,
                    FaizeGiden = dagitim.FaizeGiden,
                    MasrafaGiden = dagitim.MasrafaGiden,
                    AnaparayaGiden = dagitim.AnaparayaGiden,
                    KalanAnapara = kalanAnapara,
                    KalanFaiz = kalanFaiz,
                    KalanMasraf = kalanMasraf
                });

                sonTarih = tahsilat.Tarih;
            }

            // 4️⃣ Son tahsilattan hesap tarihine kadar faiz
            var sonGun = (hesapTarihi - sonTarih).Days;
            if (sonGun > 0)
            {
                var sonFaiz =
                    kalanAnapara * dosya.FaizOrani / 100 * sonGun / 365;

                kalanFaiz += sonFaiz;

                satirlar.Add(new HesapSatiri
                {
                    Tarih = hesapTarihi,
                    Islem = "Faiz İşletimi",
                    IsleyenFaiz = Math.Round(sonFaiz, 2),
                    Tahsilat = 0,
                    KalanAnapara = kalanAnapara,
                    KalanFaiz = kalanFaiz,
                    KalanMasraf = kalanMasraf
                });
            }

            return satirlar;
        }
    }
}