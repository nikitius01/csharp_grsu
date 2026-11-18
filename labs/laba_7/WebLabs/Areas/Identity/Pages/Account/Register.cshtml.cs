using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebLabs.DAL.Entities;

namespace WebLabs.Areas.Identity.Pages.Account;

[AllowAnonymous]
public sealed class RegisterModel(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : PageModel
{
    [BindProperty]
    public RegisterInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var email = Input.Email.Trim();
        var user = new ApplicationUser { Email = email, UserName = email, DisplayName = Input.DisplayName.Trim() };
        var result = await users.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Code is "DuplicateEmail" or "DuplicateUserName"
                    ? "Пользователь с таким адресом уже зарегистрирован." : error.Description);
            return Page();
        }

        await signIn.SignInAsync(user, isPersistent: false);
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl! : Url.Content("~/"));
    }

    public sealed class RegisterInput
    {
        [Required, StringLength(80), Display(Name = "Имя")]
        public string DisplayName { get; set; } = "";

        [Required, EmailAddress, StringLength(256), Display(Name = "Электронная почта")]
        public string Email { get; set; } = "";

        [Required, StringLength(128, MinimumLength = 6), DataType(DataType.Password), Display(Name = "Пароль")]
        public string Password { get; set; } = "";

        [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Пароли не совпадают."), Display(Name = "Повторите пароль")]
        public string ConfirmPassword { get; set; } = "";
    }
}
