namespace IcraKatibimHesapService.Domain.Entities
{
    public class Masraf
    {
        public int Id { get; set; }
        public decimal Tutar { get; set; }
        public DateTime Tarih { get; set; }
        public string Tur { get; set; } = null!;
    }
}
