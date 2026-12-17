using System.ComponentModel.DataAnnotations;

namespace CampusTech.Models;

public class AccountLoginModel
{
    [Display(Name = "E-Posta Adresi")]
    [Required(ErrorMessage = "E-posta alanı boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = null!;

    [Display(Name = "Parola")]
    [Required(ErrorMessage = "Parola alanı boş bırakılamaz.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Display(Name = "Beni Hatırla")]
    public bool RememberMe { get; set; }
}