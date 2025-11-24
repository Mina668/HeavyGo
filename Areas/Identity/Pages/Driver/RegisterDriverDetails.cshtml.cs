using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HeavyGo_Project.Models;


public class RegisterDriverDetailsModel : PageModel
{
    private readonly UserManager<AspNetUser> _userManager;


    public RegisterDriverDetailsModel(UserManager<AspNetUser> userManager)
    {
        _userManager = userManager;
    }


    [BindProperty] public string VehicleType { get; set; }
    [BindProperty] public string LicenseID { get; set; }
    [BindProperty] public string PlateNumber { get; set; }


    public async Task<IActionResult> OnPostAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);


        user.VehicleType = VehicleType;
        user.LicenseId = LicenseID;
        user.VehicleNumberPlate = PlateNumber;


        await _userManager.UpdateAsync(user);


        return RedirectToPage("/Client/RegisterUserDetails", new { userId = user.Id });
    }
}