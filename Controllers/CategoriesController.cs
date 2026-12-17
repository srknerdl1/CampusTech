using CampusTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTech.Controllers;

[Authorize]
public class CategoriesController : Controller
{
    private readonly DataContext _context;

    public CategoriesController(DataContext context)
    {
        _context = context;
    }

    public ActionResult Index()
    {
        var kategoriler = _context.Kategoriler.Select(i => new CategoryGetModel
        {
            Id = i.Id,
            Name = i.Name,
            IsActive = i.IsActive,
            DeviceCount = i.Devices.Count()
        }).ToList();
        return View(kategoriler);
    }

    [AllowAnonymous]
    public ActionResult List()
    {
        var kategoriler = _context.Kategoriler.ToList();
        return View(kategoriler);
    }

    [AllowAnonymous]
    public ActionResult Details(int id)
    {
        var kategori = _context.Kategoriler.Where(i => i.Id == id).FirstOrDefault();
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
            var entity = new Category
            {
                Name = model.Name,
                Description = model.Description,
                IsActive = model.IsActive
            };

            _context.Kategoriler.Add(entity);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(model);
    }

    public ActionResult Edit(int id)
    {
        var entity = _context.Kategoriler.Select(i => new CategoryEditModel
        {
            Id = i.Id,
            Name = i.Name!,
            Description = i.Description,
            IsActive = i.IsActive
        }).FirstOrDefault(i => i.Id == id);
        return View(entity);
    }

    [HttpPost]
    public ActionResult Edit(int id, CategoryEditModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }
        if (ModelState.IsValid)
        {
            var entity = _context.Kategoriler.FirstOrDefault(i => i.Id == model.Id);
            if (entity != null)
            {
                entity.Name = model.Name;
                entity.Description = model.Description;
                entity.IsActive = model.IsActive;

                _context.SaveChanges();

                TempData["kategoriMesaj"] = $"{entity.Name} kategorisi güncellendi.";
                return RedirectToAction("Index");
            }
        }

        return View(model);
    }

    public ActionResult Delete(int? id)
    {
        if (id == null)
        {
            return RedirectToAction("Index");
        }

        var entity = _context.Kategoriler.FirstOrDefault(i => i.Id == id);

        if (entity != null)
        {
            return View(entity);
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public ActionResult DeleteConfirm(int? id)
    {
        if (id == null)
        {
            return RedirectToAction("Index");
        }

        var entity = _context.Kategoriler.FirstOrDefault(i => i.Id == id);

        if (entity != null)
        {
            var urunVarMi = _context.Urunler.Any(i => i.CategoryId == id);
            if (urunVarMi)
            {
                TempData["kategoriMesaj"] = $"{entity.Name} kategorisine bağlı cihazlar olduğu için silinemez. Önce ilgili cihazları silin veya kategorilerini değiştirin.";
                return RedirectToAction("Index");
            }

            _context.Kategoriler.Remove(entity);
            _context.SaveChanges();

            TempData["kategoriMesaj"] = $"{entity.Name} kategorisi silindi.";
        }

        return RedirectToAction("Index");
    }
}