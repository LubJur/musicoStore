using Application.Services.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models.User;

namespace WebMVC.Controllers.User;

[Authorize(Roles = "Admin")]
[Route("users")]
public class UserListController(UserManager<LocalIdentityUser> userManager, IUserService userService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var allUsers = await userService.GetAllAsync();
        if (!allUsers.Success || allUsers.Data == null)
            return View("Error");

        var model = new UserListViewModel()
        {
            Users = allUsers.Data.Items
        };

        return View("~/Views/User/List.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("{userId}/resetPassword")]
    public async Task<IActionResult> ResetPassword(string userId, string newPassword)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, newPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            var allUsers = await userService.GetAllAsync();
            if (!allUsers.Success || allUsers.Data == null)
                return View("Error");

            var model = new UserListViewModel()
            {
                Users = allUsers.Data.Items
            };

            return View("~/Views/User/List.cshtml", model);
        }

        await userManager.UpdateSecurityStampAsync(user);

        return RedirectToAction(nameof(Index));
    }
}