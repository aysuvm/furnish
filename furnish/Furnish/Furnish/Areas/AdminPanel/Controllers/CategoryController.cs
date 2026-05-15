using Furnish.Areas.AdminPanel.Models.Category;
using Furnish.Data;
using Furnish.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace Furnish.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Categories.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateVM vm)
        {
            if (!ModelState.IsValid) { return View(vm); }
            var category = new Category
            {
                Name = vm.NameVM
            };
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id is null)
            {
                return BadRequest();
            }
            var category = await _context.Categories.FindAsync(id);
            if (category is null)
            {
                return NotFound();
            }
            var vm = new CategoryCreateVM
            {
                NameVM = category.Name
            };
            return View(vm);

        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, CategoryUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var dbCategory = await _context.Categories.FindAsync(id);

            if (dbCategory == null)
                return NotFound();

            dbCategory.Name = vm.NameVM;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id < 1) return BadRequest();

            Category? existCategory = await _context.Categories.FirstOrDefaultAsync(c => c.ID == id);

            if (existCategory is null) return NotFound();

            _context.Categories.Remove(existCategory);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }
    }
    
}
