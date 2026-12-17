using CampusTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusTech.Controllers;

[Authorize]
public class DevicesController : Controller
{
    private readonly DataContext _context;

    public DevicesController(DataContext context)
    {
        _context = context;
    }

    public ActionResult Index(int? kategori)
    {
        var query = _context.Urunler.AsQueryable();

        if (kategori != null)
        {
            query = query.Where(i => i.CategoryId == kategori);
        }

        var urunler = query.OrderBy(i => i.Id).Select(i => new DeviceGetModel
        {
            Id = i.Id,
            Title = i.Title!,
            CategoryName = i.Category.Name!,
            Price = i.Price,
            Stock = i.Stock,
            ImageUrl = i.ImageUrl,
            IsActive = i.IsActive
        })
        .ToList();

        ViewBag.kategoriler = new SelectList(_context.Kategoriler.ToList(), "Id", "Name", kategori);

        return View(urunler);
    }

    [AllowAnonymous]
    public ActionResult List(int? id, string? q)
    {
        var urunler = _context.Urunler.Where(i => i.IsActive).ToList();

        if (id != null)
        {
            urunler = urunler.Where(i => i.CategoryId == id).ToList();
        }
        if (!string.IsNullOrEmpty(q))
        {
            urunler = urunler.Where(i =>
                (i.Title != null && i.Title.ToLower().Contains(q.ToLower())) ||
                (i.Description != null && i.Description.ToLower().Contains(q.ToLower()))
            ).ToList();
        }
        ViewData["q"] = q;
        return View(urunler);
    }

    [AllowAnonymous]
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
        ViewBag.kategoriler = _context.Kategoriler.ToList();
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Create(DeviceCreateModel model)
    {
        string? fileName = null;

        if (ModelState.IsValid)
        {
            if (model.ImageUrl != null)
            {
                fileName = Path.GetRandomFileName() + Path.GetExtension(model.ImageUrl.FileName);

                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await model.ImageUrl.CopyToAsync(stream);
                }
            }

            var entity = new Device
            {
                Title = model.Title,
                CategoryId = model.CategoryId.Value,
                Price = model.Price!.Value,
                Stock = model.Stock!.Value,
                ImageUrl = fileName,
                Description = model.Description,
                IsFeatured = model.IsFeatured,
                IsActive = model.IsActive
            };

            _context.Urunler.Add(entity);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        ViewBag.kategoriler = _context.Kategoriler.ToList();
        return View(model);
    }

    public ActionResult Edit(int id)
    {
        var entity = _context.Urunler.Select(i => new DeviceEditModel
        {
            Id = i.Id,
            Title = i.Title!,
            CategoryId = i.CategoryId,
            Price = i.Price,
            Stock = i.Stock,
            ImageUrl = i.ImageUrl,
            Description = i.Description,
            IsFeatured = i.IsFeatured,
            IsActive = i.IsActive
        }).FirstOrDefault(i => i.Id == id);

        ViewBag.kategoriler = _context.Kategoriler.ToList();
        return View(entity);
    }

    [HttpPost]
    public async Task<ActionResult> Edit(int id, DeviceEditModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }
        if (ModelState.IsValid)
        {
            var entity = _context.Urunler.FirstOrDefault(i => i.Id == model.Id);
            if (entity != null)
            {
                if (model.ImageFile != null)
                {
                    var fileName = Path.GetRandomFileName() + Path.GetExtension(model.ImageFile.FileName);
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(stream);
                    }

                    entity.ImageUrl = fileName;
                }

                entity.Title = model.Title;
                entity.CategoryId = model.CategoryId!.Value;
                entity.Price = model.Price!.Value;
                entity.Stock = model.Stock!.Value;
                entity.Description = model.Description;
                entity.IsFeatured = model.IsFeatured;
                entity.IsActive = model.IsActive;

                _context.SaveChanges();

                TempData["urunMesaj"] = $"{entity.Title} Ürünü güncellendi.";
                return RedirectToAction("Index");
            }
        }

        ViewBag.kategoriler = _context.Kategoriler.ToList();
        return View(model);
    }

    public ActionResult Delete(int? id)
    {
        if (id == null)
        {
            return RedirectToAction("Index");
        }

        var entity = _context.Urunler.FirstOrDefault(i => i.Id == id);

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

        var entity = _context.Urunler.FirstOrDefault(i => i.Id == id);

        if (entity != null)
        {
            _context.Urunler.Remove(entity);
            _context.SaveChanges();

            TempData["urunMesaj"] = $"{entity.Title} cihazı silindi.";
        }

        return RedirectToAction("Index");
    }
}