namespace CampusTech.Models;

public class CategoryGetModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; }
    public int DeviceCount { get; set; }
}