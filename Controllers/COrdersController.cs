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
    public class COrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public COrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.COrders.Include(c => c.CProduct).Include(c => c.Customer);
            return View(await applicationDbContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cOrder = await _context.COrders
                .Include(c => c.CProduct)
                .Include(c => c.Customer)
                .FirstOrDefaultAsync(m => m.OrderID == id);
            if (cOrder == null)
            {
                return NotFound();
            }

            return View(cOrder);
        }

        public IActionResult Create()
        {
            ViewData["ProductID"] = new SelectList(_context.CProducts, "ProductID", "ProductName");
            ViewData["CustomerID"] = new SelectList(_context.Customers, "CustomerID", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(COrder cOrder)
        {
            
            if (!ModelState.IsValid)
            {
                for (int i = 0; i < _context.CProducts.Count(); i++)
                {
                 //   if()
                    {
                        _context.Add(cOrder);
                        await _context.SaveChangesAsync();
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductID"] = new SelectList(_context.CProducts, "ProductID", "ProductName", cOrder.ProductID);
            ViewData["CustomerID"] = new SelectList(_context.Customers, "CustomerID", "Name", cOrder.CustomerID);
            return View(cOrder);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cOrder = await _context.COrders.FindAsync(id);
            if (cOrder == null)
            {
                return NotFound();
            }
            ViewData["ProductID"] = new SelectList(_context.CProducts, "ProductID", "ProductName", cOrder.ProductID);
            ViewData["CustomerID"] = new SelectList(_context.Customers, "CustomerID", "Name", cOrder.CustomerID);
            return View(cOrder);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, [Bind("OrderID,CustomerID,ProductID")] COrder cOrder)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cOrder);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!COrderExists(cOrder.OrderID))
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
            ViewData["ProductID"] = new SelectList(_context.CProducts, "ProductID", "ProductName", cOrder.ProductID);
            ViewData["CustomerID"] = new SelectList(_context.Customers, "CustomerID", "Name", cOrder.CustomerID);
            return View(cOrder);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cOrder = await _context.COrders
                .Include(c => c.CProduct)
                .Include(c => c.Customer)
                .FirstOrDefaultAsync(m => m.OrderID == id);
            if (cOrder == null)
            {
                return NotFound();
            }

            return View(cOrder);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cOrder = await _context.COrders.FindAsync(id);
            if (cOrder != null)
            {
                _context.COrders.Remove(cOrder);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool COrderExists(int id)
        {
            return _context.COrders.Any(e => e.OrderID == id);
        }
    }
}
