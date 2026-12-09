using CampusTech.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusTech.ViewComponents;

public class CategoryMenu : ViewComponent
{
    private readonly DataContext _context;

    public CategoryMenu(DataContext context)
    {
        _context=context;
    }

    public IViewComponentResult Invoke()
    {
        var Kategoriler=_context.Kategoriler.Where(i=>i.IsActive).ToList();
        return View(Kategoriler);
    }
}