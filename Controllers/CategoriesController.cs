using CampusTech.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusTech.Controllers;

public class CategoriesController : Controller
{
   private readonly DataContext _context;

   public CategoriesController(DataContext context)
   {
    _context = context;
   }
    public ActionResult Index()
    {
        var kategoriler=_context.Kategoriler.ToList();
        return View(kategoriler);
    }
    
    public ActionResult List()
    {   var kategoriler=_context.Kategoriler.ToList();
        return View(kategoriler);
    }
    public ActionResult Details(int id)
    {
        var kategori=_context.Kategoriler.Where(i=>i.Id==id).FirstOrDefault();
        return View(kategori);
    }

    public ActionResult Create()
    {
        return View();
    }
    
    [HttpPost]
    public ActionResult Create(string kategoriAdi,string kategoriAciklama,bool kategoriAktifmi)
    {
        var entity =new Category{
          Name=kategoriAdi,
          Description=kategoriAciklama,
          IsActive=kategoriAktifmi
        };

        _context.Kategoriler.Add(entity);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}