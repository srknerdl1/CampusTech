namespace CampusTech.Models;

public class Category()
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    public List<Device> Devices { get; set; } =null!;
}