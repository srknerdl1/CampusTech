using CampusTech.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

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
        var kategoriler=_context.Kategoriler.Select(i=> new CategoryGetModel
        {
            Id=i.Id,
            Name=i.Name,
            IsActive=i.IsActive,
            DeviceCount=i.Devices.Count()
        }).ToList();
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
    public ActionResult Create(CategoryCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var entity =new Category{
          Name=model.Name,
          Description=model.Description,
          IsActive=model.IsActive
        };

        _context.Kategoriler.Add(entity);
        _context.SaveChanges();
        return RedirectToAction("Index");
        }
        return View(model);
          
    }

    public ActionResult Edit(int id)
    {
        var entity=_context.Kategoriler.Select(i=> new CategoryEditModel
        {
            Id=i.Id,
            Name=i.Name!,
            Description=i.Description,
            IsActive=i.IsActive
        }).FirstOrDefault(i=>i.Id==id);
        return View(entity);
    }

    [HttpPost]
     public ActionResult Edit(int id,CategoryEditModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }
        if (ModelState.IsValid)
        {
              var entity=_context.Kategoriler.FirstOrDefault(i=>i.Id==model.Id);
              if(entity!=null)
            {
            entity.Name=model.Name;
            entity.Description=model.Description;
            entity.IsActive=model.IsActive;

            _context.SaveChanges();
            
            TempData["kategoriMesaj"]= $"{entity.Name} kategorisi güncellendi.";
            return RedirectToAction("Index");
            }
        }

      
        return View(model);
    }
}