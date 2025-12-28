using Application.DTOs;
using Application.DTOs.User;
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

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var identityUser = await userManager.GetUserAsync(User);
            if (identityUser == null) return RedirectToAction("Login");

            var userResult = await userService.GetByIdentityIdAsync(identityUser.Id);
            if (!userResult.Success) return RedirectToAction("Index", "Home");
            var userDto = userResult.Data;
            if (userDto == null) return RedirectToAction("Login");

            var addressResult = await userService.GetUserAddress(userDto.Id);

            var model = new UserProfileViewModel
            {
                Email = userDto.Email,
                Name = userDto.Name,
                Surname = userDto.Surname,
                Street = addressResult.Success ? addressResult.Data?.Street : "",
                City = addressResult.Success ? addressResult.Data?.City : "",
                ZipCode = addressResult.Success ? addressResult.Data?.ZipCode : "",
                Country = addressResult.Success ? addressResult.Data?.Country : ""
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(UserProfileViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var identityUser = await userManager.GetUserAsync(User);
            if (identityUser == null) return RedirectToAction("Login");

            var userResult = await userService.GetByIdentityIdAsync(identityUser.Id);
            if (!userResult.Success) return RedirectToAction("Index", "Home");
            var currentUser = userResult.Data;
            if (currentUser == null)
            {
                TempData["Error"] = "Failed to load the user.";
                return View(model);
            }

            var updateUserDto = new UserCreateUpdateDto
            {
                IdentityId = identityUser.Id,
                Email = currentUser.Email,
                Role = currentUser.Role,
                Name = model.Name,
                Surname = model.Surname
            };

            var updateInfoResult = await userService.UpdateUserAsync(currentUser.Id, updateUserDto);

            var addressDto = new AddressDto
            {
                Street = model.Street ?? "",
                City = model.City ?? "",
                ZipCode = model.ZipCode ?? "",
                Country = model.Country ?? ""
            };

            var updateAddressResult = await userService.UpdateUserAddress(currentUser.Id, addressDto);

            if (updateInfoResult.Success && updateAddressResult.Success)
            {
                TempData["Success"] = "Profile updated successfully!";
                await RefreshUserCookie(identityUser, model.Name);
            }
            else
            {
                var errors = new List<string>();
                if (!updateInfoResult.Success) errors.Add(updateInfoResult.ErrorMessage ?? "Failed to update profile info.");
                if (!updateAddressResult.Success) errors.Add(updateAddressResult.ErrorMessage ?? "Failed to update address.");
                TempData["Error"] = string.Join(" ", errors);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleAdminRole(string returnUrl = "/")
        {
            var identityUser = await userManager.GetUserAsync(User);
            if (identityUser == null) return RedirectToAction("Login");

            var userResult = await userService.GetByIdentityIdAsync(identityUser.Id);
            if (!userResult.Success || userResult.Data == null) return RedirectToAction("Index", "Home");

            var currentUser = userResult.Data;

            var newRole = currentUser.Role == UserRole.Admin
                ? UserRole.User
                : UserRole.Admin;

            var updateDto = new UserCreateUpdateDto
            {
                IdentityId = identityUser.Id,
                Email = currentUser.Email,
                Name = currentUser.Name,
                Surname = currentUser.Surname,
                Role = newRole
            };

            await userService.UpdateUserAsync(currentUser.Id, updateDto);

            await RefreshUserCookie(identityUser, currentUser.Name, newRole);

            return Redirect(returnUrl);
        }

        private async Task RefreshUserCookie(LocalIdentityUser user, string newFirstName, UserRole? role = null)
        {
            var claims = await userManager.GetClaimsAsync(user);
            var nameClaim = claims.FirstOrDefault(c => c.Type == "FirstName");
            if (nameClaim != null)
            {
                await userManager.RemoveClaimAsync(user, nameClaim);
            }
            await userManager.AddClaimAsync(user, new Claim("FirstName", newFirstName));

            if (role.HasValue)
            {
                var roleClaim = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
                if (roleClaim != null) await userManager.RemoveClaimAsync(user, roleClaim);

                await userManager.AddClaimAsync(user, new Claim(ClaimTypes.Role, role.Value.ToString()));
            }

            await signInManager.RefreshSignInAsync(user);
        }
    }
}
