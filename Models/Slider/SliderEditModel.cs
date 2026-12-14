using System.ComponentModel.DataAnnotations;

namespace CampusTech.Models;

public class SliderEditModel
{
    public int Id { get; set; }

    [Display(Name = "Slider Başlığı")]
    [Required(ErrorMessage = "Başlık alanı boş bırakılamaz.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "Minimum 3, maksimum 60 karakter girebilirsiniz.")]
    public string Title { get; set; } = null!;

    [Display(Name = "Açıklama")]
    [StringLength(250, ErrorMessage = "En fazla 250 karakter girebilirsiniz.")]
    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    [Display(Name = "Yeni Görsel Yükle")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Sıra Numarası")]
    [Required(ErrorMessage = "Sıra numarası boş bırakılamaz.")]
    [Range(0, 100, ErrorMessage = "Sıra numarası 0 ile 100 arasında olmalıdır.")]
    public int? Index { get; set; }

    [Display(Name = "Yayında (Aktif)")]
    public bool IsActive { get; set; }
}