using HeavyGo_Project.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


public class RegisterUserDetailsModel : PageModel
{
    private readonly UserManager<AspNetUser> _userManager;
    private readonly IWebHostEnvironment _environment;


    public RegisterUserDetailsModel(UserManager<AspNetUser> userManager, IWebHostEnvironment environment)
    {
        _userManager = userManager;
        _environment = environment;
    }


    [BindProperty] public string FullName { get; set; }
    [BindProperty] public string NationalId { get; set; }
    [BindProperty] public IFormFile ProfilePicture { get; set; }


    public string UserId { get; set; }


    public void OnGet(string userId)
    {
        UserId = userId;
    }


    public async Task<IActionResult> OnPostAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);


        user.FullName = FullName;
        user.NationalId = NationalId;
        user.ProfilePictureUrl = await SaveImage(ProfilePicture);


        await _userManager.UpdateAsync(user);


        return RedirectToPage("/Index");
    }
    private async Task<string> SaveImage(IFormFile file)
    {
        if (file == null) return null;


        var folder = Path.Combine(_environment.WebRootPath, "uploads");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);


        var filePath = Path.Combine(folder, file.FileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }


        return "/uploads/" + file.FileName;
    }
}