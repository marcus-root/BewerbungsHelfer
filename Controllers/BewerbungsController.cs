using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BewerbungsHelfer.Models;

namespace BewerbungsHelfer.Controllers
{
    public class BewerbungsController : Controller
    {
        private readonly BewerbungContext _context;

        public BewerbungsController(BewerbungContext context)
        {
            _context = context;
        }

        // GET: Bewerbungs
        public async Task<IActionResult> Index()
        {
            return View(await _context.Bewerbungen.Include(b => b.Unternehmen).ThenInclude(u => u.Ansprechpartner).ToListAsync());
        }

        // GET: Bewerbungs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bewerbung = await _context.Bewerbungen
                .FirstOrDefaultAsync(m => m.BewerbungId == id);
            if (bewerbung == null)
            {
                return NotFound();
            }

            return View(bewerbung);
        }

        // GET: Bewerbungs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Bewerbungs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BewerbungId,Unternehmen,BeworbenAm,AntwortErhaltenAm")] Bewerbung bewerbung)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bewerbung);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(bewerbung);
        }

        // GET: Bewerbungs/Edit/5
        public async Task<IActionResult> EditNotes(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bewerbung = await _context.Bewerbungen.FindAsync(id);
            if (bewerbung == null)
            {
                return NotFound();
            }
            return View(bewerbung);
        }

        // POST: Bewerbungs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditNotes(int id, int BewerbungId, String Notizen)
        {
            if (id != BewerbungId)
            {
                return NotFound();
            }
            Bewerbung b = _context.Bewerbungen.Where(b => b.BewerbungId == id).Single();
            try
                {
                    
                    b.Notizen = Notizen;
                    _context.Bewerbungen.Update(b);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BewerbungExists(b.BewerbungId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Index", "Bewerbungs");

        }

        public async Task<IActionResult> EditDates(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bewerbung = await _context.Bewerbungen.FindAsync(id);
            if (bewerbung == null)
            {
                return NotFound();
            }
            return View(bewerbung);
        }

        // POST: Bewerbungs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDates(int id, int BewerbungId, DateOnly BeworbenAm, DateOnly AntwortErhaltenAm, bool Absage)
        {
            
            if (id != BewerbungId)
            {
                return NotFound();
            }
            Bewerbung b = _context.Bewerbungen.Where(b => b.BewerbungId == id).Single();
            try
            {
                b.BeworbenAm = BeworbenAm;
                b.AntwortErhaltenAm = AntwortErhaltenAm;
                b.Absage = Absage;
                _context.Update(b);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BewerbungExists(b.BewerbungId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction("Index", "Bewerbungs");
        }

        // GET: Bewerbungs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bewerbung = await _context.Bewerbungen
                .FirstOrDefaultAsync(m => m.BewerbungId == id);
            if (bewerbung == null)
            {
                return NotFound();
            }

            return View(bewerbung);
        }

        // POST: Bewerbungs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bewerbung = await _context.Bewerbungen.FindAsync(id);
            if (bewerbung != null)
            {
                _context.Bewerbungen.Remove(bewerbung);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BewerbungExists(int id)
        {
            return _context.Bewerbungen.Any(e => e.BewerbungId == id);
        }
    }
}
