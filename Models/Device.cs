namespace CampusTech.Models;
public class Device()
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public double Price { get; set; }
    public string? ImageUrl { get; set; }

    public int Stock { get; set; }

    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
