namespace IcraKatibimHesapService.Application.DTOs
{
    public class DosyaHesapResponseDto
    {
        public decimal AsilAlacak { get; set; }
        public decimal IsleyenFaiz { get; set; }
        public decimal ToplamMasraf { get; set; }
        public decimal ToplamTahsilat { get; set; }
        public decimal GuncelBakiye { get; set; }
    }
}
