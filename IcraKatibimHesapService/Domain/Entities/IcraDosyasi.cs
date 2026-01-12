using IcraKatibimHesapService.Domain.Enums;

namespace IcraKatibimHesapService.Domain.Entities
{
    public class IcraDosyasi
    {
        public int Id { get; set; }

        public decimal AsilAlacak { get; set; }

        public DateTime FaizBaslangicTarihi { get; set; }

        public decimal FaizOrani { get; set; }

        public FaizTuru FaizTuru { get; set; }

        public ICollection<Masraf> Masraflar { get; set; } = new List<Masraf>();
        public ICollection<Tahsilat> Tahsilatlar { get; set; } = new List<Tahsilat>();
    }
}
