using FinalProjectFiruz.Abstraction;
using FinalProjectFiruz.Contexts;
using FinalProjectFiruz.Models;
using FinalProjectFiruz.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace FinalProjectFiruz.Controllers;

public class OrderController(UserManager<AppUser> _userManager, IBasketService _basketService, AppDbContext _context) : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(OrderCreateVM vm)
    {
        if(!ModelState.IsValid)
        {
            return View();
        }

        var user = await _userManager.GetUserAsync(User);

        if (user is null)
            return Unauthorized();

        var basketItem = await _basketService.GetBasketItemsAsync();

        if(basketItem.Count == 0)
        {
            throw new Exception("Basket is empty");
        }

        Order order = new()
        { 
            City = vm.City,
            Country = vm.Country,
            Address = vm.Address,
            CreatedDate = DateTime.UtcNow,
            PhoneNumber = vm.PhoneNumber,
            PostCode = vm.PostCode,
            AppUserId = Guid.Parse(user.Id),
            OrderItems = []
        };

        foreach (var item in basketItem)
        {
            OrderItem orderItem = new()
            {
                ProductId = item.ProductId,
                Count = item.Count,
                Order = order,
                StaticPrice = item.Product.Price
            };

            order.OrderItems.Add(orderItem);
        }

        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();

        await _context.BasketItems.Where(x => x.AppUserId == user.Id).ExecuteDeleteAsync();


        return RedirectToAction("Index", "Home");
    }
}
