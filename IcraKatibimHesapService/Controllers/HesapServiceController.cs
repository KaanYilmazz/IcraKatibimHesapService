using IcraKatibimHesapService.Application.Interfaces;
using IcraKatibimHesapService.Application.Mappers;
using IcraKatibimHesapService.Application.Services;
using IcraKatibimHesapService.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/icra-dosya")]
public class HesapServiceController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IDosyaHesapService _hesapService;
    private readonly IHesapDokumService _hesapDokumService;

    public HesapServiceController(
    AppDbContext context,
    IDosyaHesapService hesapService,
    IHesapDokumService hesapDokumService)
    {
        _context = context;
        _hesapService = hesapService;
        _hesapDokumService = hesapDokumService;
    }

    [HttpGet("{id}/hesap")]
    public IActionResult DosyaHesabi(int id, DateTime tarih)
    {
        var dosya = _context.IcraDosyalari
            .Include(x => x.Masraflar)
            .Include(x => x.Tahsilatlar)
            .FirstOrDefault(x => x.Id == id);

        if (dosya == null)
            return NotFound();

        var sonuc = _hesapService.Hesapla(dosya, tarih);

        return Ok(sonuc);
    }

    [HttpGet("{id}/hesap-dokum")]
    public IActionResult HesapDokum(int id, DateTime tarih)
    {
        var dosya = _context.IcraDosyalari
            .Include(x => x.Masraflar)
            .Include(x => x.Tahsilatlar)
            .FirstOrDefault(x => x.Id == id);

        if (dosya == null)
            return NotFound();

        var satirlar = _hesapDokumService.Hesapla(dosya, tarih);

        var response = satirlar
            .Select(x => x.ToDto())
            .ToList();

        return Ok(response);
    }

}
