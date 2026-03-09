using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Data;
using ProductManagement.Models;

namespace ProductManagement.Controllers
{
    public class CProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.CProducts.ToListAsync());
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cProduct = await _context.CProducts
                .FirstOrDefaultAsync(m => m.ProductID == id);
            if (cProduct == null)
            {
                return NotFound();
            }

            return View(cProduct);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("ProductID,ProductName,Price")] CProduct cProduct)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cProduct);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cProduct);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cProduct = await _context.CProducts.FindAsync(id);
            if (cProduct == null)
            {
                return NotFound();
            }
            return View(cProduct);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, [Bind("ProductID,ProductName,Price")] CProduct cProduct)
        {
            if (id != cProduct.ProductID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cProduct);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CProductExists(cProduct.ProductID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(cProduct);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cProduct = await _context.CProducts
                .FirstOrDefaultAsync(m => m.ProductID == id);
            if (cProduct == null)
            {
                return NotFound();
            }

            return View(cProduct);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cProduct = await _context.CProducts.FindAsync(id);
            if (cProduct != null)
            {
                _context.CProducts.Remove(cProduct);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CProductExists(int id)
        {
            return _context.CProducts.Any(e => e.ProductID == id);
        }
    }
}
