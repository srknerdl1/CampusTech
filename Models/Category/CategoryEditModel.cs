using System.ComponentModel.DataAnnotations;

namespace CampusTech.Models;

public class CategoryEditModel
{    
    [Display(Name="Kategori Id")]
    public int Id { get; set; }
    [Display(Name="Kategori Adı")]
    [Required(ErrorMessage ="Bu alan boş bırakılamaz.")]
    [StringLength(40,MinimumLength =3,ErrorMessage ="En az 3 en fazla 30 karekter uzunluğunda olmalı.")]
    public string Name { get; set; }=null!;
    
    [Display(Name="Açıklama")]
    [StringLength(250)]
    public string? Description { get; set; }
    [Display(Name="Yayında (Aktif)")]
    public bool IsActive { get; set; }=true;
}