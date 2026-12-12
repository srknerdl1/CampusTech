using System.ComponentModel.DataAnnotations;

namespace CampusTech.Models;

public class DeviceEditModel
{
    [Display(Name = "Cihaz Id")]
    public int Id { get; set; }
    [Display(Name = "Cihaz Adı")]
    [Required(ErrorMessage ="Bu alan boş bırakılamaz.")]
    [StringLength(60,MinimumLength =3,ErrorMessage ="Minimum 3 maksimum 60 karekter girebilirsiniz!")]
    public string Title { get; set; } = null!;

    [Display(Name = "Kategori")]
    [Required(ErrorMessage = "Lütfen bir kategori seçiniz.")]
    public int? CategoryId { get; set; }

    [Display(Name = "Fiyat (₺)")]
    [Required(ErrorMessage = "Fiyat alanı boş bırakılamaz.")]
    [Range(1, 500000, ErrorMessage = "Fiyat 1 ile 500.000 arasında olmalıdır.")]
    public double? Price { get; set; }

    [Display(Name = "Stok Adedi")]
    [Required(ErrorMessage = "Stok bilgisi boş bırakılamaz.")]
    [Range(0, 10000, ErrorMessage = "Stok 0 ile 10.000 arasında olmalıdır.")]
    public int? Stock { get; set; }

    [Display(Name = "Görsel Dosya Adı")]
    public string? ImageUrl { get; set; }

    [Display(Name ="Resim yolu")]
    public IFormFile? ImageFile { get; set; }
    [Display(Name = "Açıklama")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [Display(Name = "Öne Çıkan Cihaz")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Yayında (Aktif)")]
    public bool IsActive { get; set; } = true;
}