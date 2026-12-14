namespace CampusTech.Models;

public class SliderGetModel
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? ImageUrl { get; set; }
    public int Index { get; set; }
    public bool IsActive { get; set; }
}