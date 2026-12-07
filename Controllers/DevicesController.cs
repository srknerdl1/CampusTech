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

    public ActionResult List()
    {
        var urunler=_context.Urunler.ToList();
        return View(urunler);
    }
    public ActionResult Details(int id)
    {
        var urun =_context.Urunler.Where(i=>i.Id==id).FirstOrDefault();
            
            return View(urun);
    }
}