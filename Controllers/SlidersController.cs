using CampusTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTech.Controllers;

[Authorize]
public class SlidersController : Controller
{
    private readonly DataContext _context;

    public SlidersController(DataContext context)
    {
        _context = context;
    }

    public ActionResult Index()
    {
        var sliderlar = _context.Sliders
            .OrderBy(i => i.Index)
            .Select(i => new SliderGetModel
            {
                Id = i.Id,
                Title = i.Title,
                ImageUrl = i.ImageUrl,
                Index = i.Index,
                IsActive = i.IsActive
            })
            .ToList();

        return View(sliderlar);
    }

    public ActionResult Create()
{
    var sonrakiSira = (_context.Sliders.Max(i => (int?)i.Index) ?? 0) + 1;
    var model = new SliderCreateModel
    {
        Index = sonrakiSira,
        IsActive = true
    };
    return View(model);
}

[HttpPost]
public async Task<ActionResult> Create(SliderCreateModel model)
{
    if (model.Index != null && _context.Sliders.Any(i => i.Index == model.Index))
    {
        ModelState.AddModelError("Index", "Bu sıra numarası başka bir slider tarafından kullanılıyor.");
    }

    if (ModelState.IsValid)
    {
        string? fileName = null;

        if (model.ImageFile != null)
        {
            fileName = Path.GetRandomFileName() + Path.GetExtension(model.ImageFile.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await model.ImageFile.CopyToAsync(stream);
            }
        }

        var entity = new Slider
        {
            Title = model.Title,
            Description = model.Description,
            ImageUrl = fileName,
            Index = model.Index!.Value,
            IsActive = model.IsActive
        };

        _context.Sliders.Add(entity);
        _context.SaveChanges();

        TempData["sliderMesaj"] = $"{entity.Title} sliderı eklendi.";
        return RedirectToAction("Index");
    }

    return View(model);
}

    public ActionResult Edit(int id)
    {
        var entity = _context.Sliders
            .Select(i => new SliderEditModel
            {
                Id = i.Id,
                Title = i.Title!,
                Description = i.Description,
                ImageUrl = i.ImageUrl,
                Index = i.Index,
                IsActive = i.IsActive
            })
            .FirstOrDefault(i => i.Id == id);

        if (entity == null)
        {
            return RedirectToAction("Index");
        }

        return View(entity);
    }

    [HttpPost]
public async Task<ActionResult> Edit(int id, SliderEditModel model)
{
    if (id != model.Id)
    {
        return NotFound();
    }

    if (model.Index != null && _context.Sliders.Any(i => i.Index == model.Index && i.Id != model.Id))
    {
        ModelState.AddModelError("Index", "Bu sıra numarası başka bir slider tarafından kullanılıyor.");
    }

    if (ModelState.IsValid)
    {
        var entity = _context.Sliders.FirstOrDefault(i => i.Id == model.Id);

        if (entity != null)
        {
            if (model.ImageFile != null)
            {
                if (!string.IsNullOrEmpty(entity.ImageUrl))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", entity.ImageUrl);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                var fileName = Path.GetRandomFileName() + Path.GetExtension(model.ImageFile.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                entity.ImageUrl = fileName;
            }

            entity.Title = model.Title;
            entity.Description = model.Description;
            entity.Index = model.Index!.Value;
            entity.IsActive = model.IsActive;

            _context.SaveChanges();

            TempData["sliderMesaj"] = $"{entity.Title} sliderı güncellendi.";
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

        var entity = _context.Sliders.FirstOrDefault(i => i.Id == id);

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

        var entity = _context.Sliders.FirstOrDefault(i => i.Id == id);

        if (entity != null)
        {
            if (!string.IsNullOrEmpty(entity.ImageUrl))
            {
                var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", entity.ImageUrl);
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _context.Sliders.Remove(entity);
            _context.SaveChanges();

            TempData["sliderMesaj"] = $"{entity.Title} sliderı silindi.";
        }

        return RedirectToAction("Index");
    }
}