using HeavyGo_Project.Models;
using HeavyGo_Project.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HeavyGo_Project.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AspNetUser> _userManager;
        private readonly SignInManager<AspNetUser> _signInManager;

        public AccountController(UserManager<AspNetUser> userManager,
                                 SignInManager<AspNetUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ================= STEP 1 =====================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new AspNetUser
            {
                UserName = model.Username,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.Role);

                // Redirect to Step 2
                return RedirectToAction("RegisterDetails", new { userId = user.Id });
            }

            foreach (var err in result.Errors)
                ModelState.AddModelError("", err.Description);

            return View(model);
        }

        // ================= STEP 2 =====================
        [HttpGet]
        public async Task<IActionResult> RegisterDetails(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var role = (await _userManager.GetRolesAsync(user))[0];

            var vm = new RegisterDetailsViewModel
            {
                UserId = userId,
                Role = role
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterDetails(RegisterDetailsViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null) return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            // Handle client
            if (model.Role == "Client")
            {
                user.FullName = model.FullName;
                user.PhoneNumber = model.PhoneNumber;

                if (model.ProfileImage != null)
                {
                    var fileName = $"{Guid.NewGuid()}_{model.ProfileImage.FileName}";
                    var filePath = Path.Combine("wwwroot/uploads", fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await model.ProfileImage.CopyToAsync(stream);

                    user.ProfilePictureUrl = "/uploads/" + fileName;
                }
            }

            // Handle driver
            if (model.Role == "Driver")
            {
                user.VehicleType = model.VehicleType;
                user.VehicleNumberPlate = model.VehicleNumberPlate;
                user.LicenseId = model.LicenseId;
            }

            await _userManager.UpdateAsync(user);

            // Auto-login user
            await _signInManager.SignInAsync(user, false);

            // Redirect to user page
            return RedirectToAction("Index", "Home");
        }
    }
}
