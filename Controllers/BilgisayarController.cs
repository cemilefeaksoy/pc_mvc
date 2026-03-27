using deneme_api.Data;
using deneme_api.Dtos;
using deneme_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace deneme_api.Controllers;

[ApiController]
[Route("api/bilgisayar")]
public class BilgisayarController : ControllerBase
{
    private readonly BilgisayarContext _context;

    public BilgisayarController(BilgisayarContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<BilgisayarDto>>> GetAll()
    {
        var items = await _context.Bilgisayarlar
            .AsNoTracking()
            .Select(item => new BilgisayarDto
            {
                Id = item.Id,
                Ad = item.Ad,
                Ram = item.Ram,
                Cpu = item.Cpu,
                Gpu = item.Gpu,
                Disk = item.Disk,
                Fiyat = item.Fiyat
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BilgisayarDto>> GetById(int id)
    {
        var item = await _context.Bilgisayarlar
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        return Ok(MapToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<BilgisayarDto>> Create(BilgisayarCreateDto dto)
    {
        var ad = dto.Ad?.Trim();
        var cpu = dto.Cpu?.Trim();
        var gpu = dto.Gpu?.Trim();
        var disk = dto.Disk?.Trim();

        if (string.IsNullOrWhiteSpace(ad) ||
            string.IsNullOrWhiteSpace(cpu) ||
            string.IsNullOrWhiteSpace(gpu) ||
            string.IsNullOrWhiteSpace(disk))
        {
            return BadRequest("Tüm alanları doldurmalısınız.");
        }

        var item = new Bilgisayar
        {
            Ad = ad,
            Ram = dto.Ram,
            Cpu = cpu,
            Gpu = gpu,
            Disk = disk,
            Fiyat = dto.Fiyat
        };

        _context.Bilgisayarlar.Add(item);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, MapToDto(item));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BilgisayarDto>> Update(int id, BilgisayarUpdateDto dto)
    {
        var ad = dto.Ad?.Trim();
        var cpu = dto.Cpu?.Trim();
        var gpu = dto.Gpu?.Trim();
        var disk = dto.Disk?.Trim();

        if (string.IsNullOrWhiteSpace(ad) ||
            string.IsNullOrWhiteSpace(cpu) ||
            string.IsNullOrWhiteSpace(gpu) ||
            string.IsNullOrWhiteSpace(disk))
        {
            return BadRequest("Tüm alanları doldurmalısınız.");
        }

        var item = await _context.Bilgisayarlar.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        item.Ad = ad;
        item.Ram = dto.Ram;
        item.Cpu = cpu;
        item.Gpu = gpu;
        item.Disk = disk;
        item.Fiyat = dto.Fiyat;

        await _context.SaveChangesAsync();

        return Ok(MapToDto(item));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Bilgisayarlar.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        _context.Bilgisayarlar.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static BilgisayarDto MapToDto(Bilgisayar item)
    {
        return new BilgisayarDto
        {
            Id = item.Id,
            Ad = item.Ad,
            Ram = item.Ram,
            Cpu = item.Cpu,
            Gpu = item.Gpu,
            Disk = item.Disk,
            Fiyat = item.Fiyat
        };
    }
}
