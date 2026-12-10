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

    public ActionResult List(int? id ,string? q)
{
    var urunler=_context.Urunler.Where(i=>i.IsActive).ToList();

    if (id != null)
    {
        urunler = urunler.Where(i =>i.CategoryId == id).ToList();
    }
    if(!string.IsNullOrEmpty(q))
    {
        urunler = urunler.Where(i =>
            (i.Title != null && i.Title.ToLower().Contains(q.ToLower())) ||
            (i.Description != null && i.Description.ToLower().Contains(q.ToLower()))
        ).ToList();
    }
    ViewData["q"]=q;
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

public ActionResult Create()
    {
        ViewData["kategoriler"]=_context.Kategoriler.ToList();
        return View();
    }

    [HttpPost]
    public ActionResult Create(string urunAdi,int kategoriId,double urunFiyat,int urunStok,string urunUrl,string urunAciklama,bool urunOneCiksinmi,bool urunAktifmi)
    {
        
           
         var entity= new Device
         {
           Title=urunAdi,
           CategoryId=kategoriId,
           Price=urunFiyat,
           Stock=urunStok,
           ImageUrl=urunUrl,
           Description=urunAciklama,
           IsFeatured=urunOneCiksinmi,
           IsActive=urunAktifmi  
         };

        _context.Urunler.Add(entity);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}