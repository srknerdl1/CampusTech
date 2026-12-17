using CampusTech.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CampusTech.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;

    public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Create(AccountCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new AppUser
            {
                FullName = model.FullName,
                UserName = model.Email,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {

                if (error.Code == "DuplicateUserName")
                {
                    continue;
                }
                string mesaj;

                switch (error.Code)
                {
                    case "DuplicateUserName":
                    case "DuplicateEmail":
                        mesaj = "Bu e-posta adresi sistemde zaten kayıtlı.";
                        break;
                    case "PasswordTooShort":
                        mesaj = "Parola en az 6 karakter olmalıdır.";
                        break;
                    case "PasswordRequiresDigit":
                        mesaj = "Parola en az bir rakam içermelidir.";
                        break;
                    case "PasswordRequiresLower":
                        mesaj = "Parola en az bir küçük harf içermelidir.";
                        break;
                    case "PasswordRequiresUpper":
                        mesaj = "Parola en az bir büyük harf içermelidir.";
                        break;
                    default:
                        mesaj = error.Description ?? "Kayıt sırasında bir hata oluştu.";
                        break;
                }

                ModelState.AddModelError("", mesaj);
            }
        }

        return View(model);
    }

    [HttpGet]
    public ActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Login(AccountLoginModel model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;

        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user != null)
            {
                await _signInManager.SignOutAsync();

                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);

                if (result.Succeeded)
                {
                    await _userManager.ResetAccessFailedCountAsync(user);
                    await _userManager.SetLockoutEndDateAsync(user, null);

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    return RedirectToAction("Index", "Home");
                }
                else if (result.IsLockedOut)
                {
                    var lockoutDate = await _userManager.GetLockoutEndDateAsync(user);
                    if (lockoutDate.HasValue)
                    {
                        var timeLeft = lockoutDate.Value - DateTimeOffset.UtcNow;
                        var kalanDakika = Math.Max(1, (int)Math.Ceiling(timeLeft.TotalMinutes));
                        ModelState.AddModelError("", $"Çok fazla hatalı giriş denemesi yaptınız. Hesabınız kilitlendi, lütfen {kalanDakika} dakika sonra tekrar deneyin.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Hesabınız geçici olarak kilitlenmiştir. Lütfen daha sonra tekrar deneyin.");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Hatalı parola girdiniz.");
                }
            }
            else
            {
                ModelState.AddModelError("", "Bu e-posta adresiyle kayıtlı bir hesap bulunamadı.");
            }
        }

        return View(model);
    }
    [Authorize]
    public async Task<ActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login", "Account");
    }
}