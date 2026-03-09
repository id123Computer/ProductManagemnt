using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Data;
using ProductManagement.Models;

namespace ProductManagement.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext db;
        public DepartmentController(ApplicationDbContext context)
        {
            this.db = context;
        }
        public async Task<IActionResult> Index()
        {
            var Departments = await db.Departments.ToListAsync();
            return View(Departments);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Department dept)
        {
            if (ModelState.IsValid)
            {
                await db.Departments.AddAsync(dept);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(dept);
        }
    }
}
