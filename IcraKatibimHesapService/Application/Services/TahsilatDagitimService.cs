using IcraKatibimHesapService.Application.Interfaces;
using IcraKatibimHesapService.Domain.ValueObjects;

namespace IcraKatibimHesapService.Application.Services
{
    public class TahsilatDagitimService : ITahsilatDagitimService
    {
        public TahsilatDagitimSonucu Dagit(
            decimal tahsilatTutari,
            decimal isleyenFaiz,
            decimal toplamMasraf,
            decimal asilAlacak)
        {
            var kalan = tahsilatTutari;

            var sonuc = new TahsilatDagitimSonucu();

            // 1️⃣ Faiz
            if (kalan > 0 && isleyenFaiz > 0)
            {
                var faizPay = Math.Min(kalan, isleyenFaiz);
                sonuc.FaizeGiden = faizPay;
                kalan -= faizPay;
            }

            // 2️⃣ Masraf
            if (kalan > 0 && toplamMasraf > 0)
            {
                var masrafPay = Math.Min(kalan, toplamMasraf);
                sonuc.MasrafaGiden = masrafPay;
                kalan -= masrafPay;
            }

            // 3️⃣ Anapara
            if (kalan > 0 && asilAlacak > 0)
            {
                var anaparaPay = Math.Min(kalan, asilAlacak);
                sonuc.AnaparayaGiden = anaparaPay;
                kalan -= anaparaPay;
            }

            return sonuc;
        }
    }

}
