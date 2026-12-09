using CampusTech.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusTech.Controllers;

public class DevicesController : Controller
{

     private readonly DataContext _context;
    public DevicesController(DataContext context)
    {
        _context=context;
    }
    public ActionResult Index()
    {
        var urunler=_context.Urunler.ToList();
        return View(urunler);
    }

    public ActionResult List(int? id)
{
    List<Device> urunler;

    if (id != null)
    {
        urunler = _context.Urunler.Where(i => i.IsActive && i.CategoryId == id).ToList();
    }
    else
    {
        urunler = _context.Urunler.Where(i => i.IsActive).ToList();
    }

    return View(urunler);
}
   public ActionResult Details(int id)
{
    var urun = _context.Urunler.FirstOrDefault(i => i.Id == id && i.IsActive);

    if (urun == null)
    {
        return RedirectToAction("List");
    }

    ViewData["BenzerUrunler"] = _context.Urunler
        .Where(i => i.IsActive && i.Stock > 0 && i.CategoryId == urun.CategoryId && i.Id != urun.Id)
        .Take(3)
        .ToList();

    return View(urun);
}
}