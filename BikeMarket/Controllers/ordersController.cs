using BikeMarket.Data;
using BikeMarket.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BikeMarket.Controllers
{
    public class ordersController : Controller
    {
        private readonly BikeMarketDbContext _context;

        public ordersController(BikeMarketDbContext context)
        {
            _context = context;
        }

        // GET: orders
        public async Task<IActionResult> Index()
        {
            var bikeMarketDbContext = _context.orders.Include(o => o.pickup_point).Include(o => o.user);
            return View(await bikeMarketDbContext.ToListAsync());
        }

        // GET: orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.orders
                .Include(o => o.pickup_point)
                .Include(o => o.user)
                .FirstOrDefaultAsync(m => m.id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: orders/Create
        [Authorize(Roles = "admin")]
        public IActionResult Create()
        {
            ViewData["pickup_point_id"] = new SelectList(_context.pickup_points, "id", "address");
            ViewData["user_id"] = new SelectList(_context.users, "id", "user_name");
            return View();
        }

        // POST: orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Create([Bind("id,order_number,order_date,delivery_date,pickup_point_id,user_id,pickup_code,order_status")] order order)
        {
            if (ModelState.IsValid)
            {
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["pickup_point_id"] = new SelectList(_context.pickup_points, "id", "address", order.pickup_point_id);
            ViewData["user_id"] = new SelectList(_context.users, "id", "user_name", order.user_id);
            return View(order);
        }

        // GET: orders/Edit/5
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["pickup_point_id"] = new SelectList(_context.pickup_points, "id", "address", order.pickup_point_id);
            ViewData["user_id"] = new SelectList(_context.users, "id", "user_name", order.user_id);
            return View(order);
        }

        // POST: orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int id, [Bind("id,order_number,order_date,delivery_date,pickup_point_id,user_id,pickup_code,order_status")] order order)
        {
            if (id != order.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!orderExists(order.id))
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
            ViewData["pickup_point_id"] = new SelectList(_context.pickup_points, "id", "address", order.pickup_point_id);
            ViewData["user_id"] = new SelectList(_context.users, "id", "user_name", order.user_id);
            return View(order);
        }

        // GET: orders/Delete/5
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.orders
                .Include(o => o.pickup_point)
                .Include(o => o.user)
                .FirstOrDefaultAsync(m => m.id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: orders/Delete/5
        [Authorize(Roles = "admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.orders.FindAsync(id);
            if (order != null)
            {
                _context.orders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool orderExists(int id)
        {
            return _context.orders.Any(e => e.id == id);
        }
    }
}
