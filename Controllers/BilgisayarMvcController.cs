using deneme_api.Data;
using deneme_api.Dtos;
using deneme_api.Models;
using deneme_api.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace deneme_api.Controllers;

[Route("Bilgisayar")]
public class BilgisayarMvcController : Controller
{
    private readonly BilgisayarContext _context;

    public BilgisayarMvcController(BilgisayarContext context)
    {
        _context = context;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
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

        var vm = new BilgisayarIndexViewModel
        {
            Items = items,
            Create = new BilgisayarCreateDto()
        };

        return View(vm);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BilgisayarCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View("Create", dto);
        }

        var item = new Bilgisayar
        {
            Ad = dto.Ad.Trim(),
            Ram = dto.Ram,
            Cpu = dto.Cpu.Trim(),
            Gpu = dto.Gpu.Trim(),
            Disk = dto.Disk.Trim(),
            Fiyat = dto.Fiyat
        };

        _context.Bilgisayarlar.Add(item);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Kayıt eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View("Create", new BilgisayarCreateDto());
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _context.Bilgisayarlar
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        var dto = new BilgisayarUpdateDto
        {
            Ad = item.Ad,
            Ram = item.Ram,
            Cpu = item.Cpu,
            Gpu = item.Gpu,
            Disk = item.Disk,
            Fiyat = item.Fiyat
        };

        ViewData["Id"] = item.Id;
        return View(dto);
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BilgisayarUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Id"] = id;
            return View(dto);
        }

        var item = await _context.Bilgisayarlar.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        item.Ad = dto.Ad.Trim();
        item.Ram = dto.Ram;
        item.Cpu = dto.Cpu.Trim();
        item.Gpu = dto.Gpu.Trim();
        item.Disk = dto.Disk.Trim();
        item.Fiyat = dto.Fiyat;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Kayıt güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Bilgisayarlar.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        _context.Bilgisayarlar.Remove(item);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Kayıt silindi.";
        return RedirectToAction(nameof(Index));
    }

    
}
