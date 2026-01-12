namespace IcraKatibimHesapService.Application.DTOs
{
    public class HesapDokumResponseDto
    {
        public DateTime Tarih { get; set; }
        public string Islem { get; set; } = null!;

        public decimal IsleyenFaiz { get; set; }
        public decimal Tahsilat { get; set; }

        public decimal FaizeGiden { get; set; }
        public decimal MasrafaGiden { get; set; }
        public decimal AnaparayaGiden { get; set; }

        public decimal KalanAnapara { get; set; }
        public decimal KalanFaiz { get; set; }
        public decimal KalanMasraf { get; set; }
    }

}
