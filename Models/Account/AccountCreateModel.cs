using System.ComponentModel.DataAnnotations;

namespace CampusTech.Models;

public class AccountCreateModel
{
    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Ad soyad alanı boş bırakılamaz.")]
    [StringLength(40, MinimumLength = 3, ErrorMessage = "Ad soyad en az 3, en fazla 40 karakter olmalıdır.")]
    public string FullName { get; set; } = null!;

    [Display(Name = "E-Posta Adresi")]
    [Required(ErrorMessage = "E-posta alanı boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = null!;

    [Display(Name = "Parola")]
    [Required(ErrorMessage = "Parola alanı boş bırakılamaz.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Display(Name = "Parola Tekrar")]
    [Required(ErrorMessage = "Parola tekrar alanı boş bırakılamaz.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Girilen parolalar birbiriyle eşleşmiyor.")]
    public string ConfirmPassword { get; set; } = null!;
}