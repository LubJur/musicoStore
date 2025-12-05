using Application.DTOs.User;
using Application.Services;
using Application.Services.Interfaces;
using Domain.Enums;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebMVC.Models.Account;

namespace WebMVC.Controllers
{
    public class AccountController(UserManager<LocalIdentityUser> userManager, SignInManager<LocalIdentityUser> signInManager,
        IUserService userService) : Controller
    {
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var identityUser = new LocalIdentityUser { UserName = model.Email, Email = model.Email };
                var result = await userManager.CreateAsync(identityUser, model.Password);

                if (result.Succeeded)
                {
                    await userManager.AddClaimAsync(identityUser, new Claim("FirstName", model.Name));

                    var userDto = new UserCreateUpdateDto
                    {
                        IdentityId = identityUser.Id,
                        Email = model.Email,
                        Name = model.Name,
                        Surname = model.Surname,
                        Role = Domain.Enums.UserRole.User
                    };

                    var createResult = await userService.CreateUserAsync(userDto);

                    if (createResult.Success)
                    {
                        await signInManager.SignInAsync(identityUser, isPersistent: false);
                        return RedirectToAction(nameof(HomeController.Index), "Home");
                    }
                    else
                    {
                        await userManager.DeleteAsync(identityUser);
                        ModelState.AddModelError(string.Empty, "Failed to create user profile.");
                    }
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(HomeController.Index), nameof(HomeController).Replace("Controller", ""));
        }

        public IActionResult LoginSuccess()
        {
            return View();
        }
    }

}
