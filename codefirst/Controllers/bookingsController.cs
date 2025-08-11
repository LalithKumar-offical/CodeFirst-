using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using codefirst.Models;

namespace codefirst.Controllers
{
    public class bookingsController : Controller
    {
        private readonly bookingcontext _context;

        public bookingsController(bookingcontext context)
        {
            _context = context;
        }

        // GET: bookings
        public async Task<IActionResult> Index()
        {
            IEnumerable<booking> lst = await _context.bookings.Include(c => c.category).ToListAsync();
            return View(lst);

            //var bookingcontext = _context.bookings.Include(b => b.category);
            //return View(await bookingcontext.ToListAsync());
        }

        // GET: bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.bookings
                .Include(b => b.category)
                .FirstOrDefaultAsync(m => m.bookid == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: bookings/Create
        public IActionResult Create()
        {
            ViewData["categoryId"] = new SelectList(_context.categories, "categoryId", "categoryId");
            return View();
        }

        // POST: bookings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("bookid,bookname,bookprice,categoryId")] booking booking)
        {
           
                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
           
        }

        // GET: bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            ViewData["categoryId"] = new SelectList(_context.categories, "categoryId", "categoryId", booking.categoryId);
            return View(booking);
        }

        // POST: bookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("bookid,bookname,bookprice,categoryId")] booking booking)
        {
            if (id != booking.bookid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!bookingExists(booking.bookid))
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
            ViewData["categoryId"] = new SelectList(_context.categories, "categoryId", "categoryId", booking.categoryId);
            return View(booking);
        }

        // GET: bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.bookings
                .Include(b => b.category)
                .FirstOrDefaultAsync(m => m.bookid == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.bookings.FindAsync(id);
            if (booking != null)
            {
                _context.bookings.Remove(booking);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool bookingExists(int id)
        {
            return _context.bookings.Any(e => e.bookid == id);
        }
    }
}
