

using Furnish.Data;
using Furnish.Web.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Diagnostics;

namespace Furnish.Controllers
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

            var HomeVM = new HomeVM
            {
                Categories = _context.Categories.ToList(),
                Products = _context.Products.ToList(),
                Sliders = _context.Sliders.ToList(),
            };

            return View(HomeVM);
        }



    }
}