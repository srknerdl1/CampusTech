using CampusTech.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusTech.ViewComponents;

public class Slider : ViewComponent
{
    private readonly DataContext _context;
    public Slider(DataContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var sliders = _context.Sliders
            .Where(i => i.IsActive)
            .OrderBy(i => i.Index)
            .ToList();

        return View(sliders);
    }
}