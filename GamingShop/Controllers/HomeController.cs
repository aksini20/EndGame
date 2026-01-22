using System.Diagnostics;
using GamingShop.Data;
using GamingShop.Models;
using GamingShop.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamingShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }



        public IActionResult Index()
        {
            HomeVm homevm = new()
            {
                Products = _context.Products.Include(p => p.Category).ToList()
            };
            return View(homevm);
            
        }

  
    }
}
