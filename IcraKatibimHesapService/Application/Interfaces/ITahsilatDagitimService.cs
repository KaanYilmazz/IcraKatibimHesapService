using IcraKatibimHesapService.Domain.ValueObjects;

namespace IcraKatibimHesapService.Application.Interfaces
{
    public interface ITahsilatDagitimService
    {
        TahsilatDagitimSonucu Dagit(
       decimal tahsilatTutari,
       decimal isleyenFaiz,
       decimal toplamMasraf,
       decimal asilAlacak
   );
    }
}
