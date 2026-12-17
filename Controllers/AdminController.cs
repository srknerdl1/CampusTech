using CampusTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusTech.Controllers;

[Authorize]
public class AdminController : Controller
{
    private readonly DataContext _context;

    public AdminController(DataContext context)
    {
        _context=context;
    }


    public ActionResult Index()
    {
        ViewData["ToplamCihaz"]=_context.Urunler.Count();
        ViewData["AktifCihaz"]=_context.Urunler.Where(i=>i.IsActive).Count();
        ViewData["ToplamKategori"]=_context.Kategoriler.Count();
        ViewData["ToplamSlider"]=_context.Sliders.Count();
        var sonCihazlar = _context.Urunler
            .Include(i=>i.Category)
            .OrderByDescending(i => i.Id)
            .Take(5)
            .ToList();

        return View(sonCihazlar);
    }
}