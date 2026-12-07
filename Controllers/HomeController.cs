using CampusTech.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace CampusTech.Controllers;

public class HomeController : Controller
{
    private readonly DataContext _context;
    public HomeController(DataContext context)
    {
        _context=context;
    }
    public ActionResult Index()
    {
        var urunler=_context.Urunler.Where(i=>i.IsFeatured && i.IsActive).ToList();
        return View(urunler);
    }

    public ActionResult About()
    {
        return View();

    }
    public ActionResult Contact()
    {
        return View();
    }
}