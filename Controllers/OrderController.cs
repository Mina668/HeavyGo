using HeavyGo_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

public class OrderController : Controller
{
    private readonly HeavyGoContext _context;
    private readonly UserManager<AspNetUser> _userManager;

    public OrderController(HeavyGoContext context, UserManager<AspNetUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(OrderViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var order = new Order
        {
            CustomerId = userId,
            PickupLocation = model.PickupLocation,
            PickupLat = model.PickupLat,
            PickupLng = model.PickupLng,
            Destination = model.Destination,
            DestLat = model.DestLat,
            DestLang = model.DestLng,
            TotalPrice = model.TotalPrice,
            OrderedAt = DateTime.Now,
            Status = "Pending"
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Home");
    }
    public IActionResult Success()
    {
        return View();
    }
}
