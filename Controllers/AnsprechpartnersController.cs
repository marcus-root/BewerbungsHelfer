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
    public class AnsprechpartnersController : Controller
    {
        private readonly BewerbungContext _context;

        public AnsprechpartnersController(BewerbungContext context)
        {
            _context = context;
        }

        // GET: Ansprechpartners
        public async Task<IActionResult> Index()
        {
            return View(await _context.Ansprechpartner.ToListAsync());
        }

        // GET: Ansprechpartners/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ansprechpartner = await _context.Ansprechpartner
                .FirstOrDefaultAsync(m => m.AnsprechpartnerId == id);
            if (ansprechpartner == null)
            {
                return NotFound();
            }

            return View(ansprechpartner);
        }

        // GET: Ansprechpartners/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ansprechpartners/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AnsprechpartnerId,Vorname,Nachname,EMail")] Ansprechpartner ansprechpartner)
        {
            if (ModelState.IsValid)
            {
                //_context.Add(ansprechpartner);
                //await _context.SaveChangesAsync();
                return RedirectToAction("Create", "Unternehmen", ansprechpartner);
            }
            return View(ansprechpartner);
        }

        // GET: Ansprechpartners/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ansprechpartner = await _context.Ansprechpartner.FindAsync(id);
            if (ansprechpartner == null)
            {
                return NotFound();
            }
            return View(ansprechpartner);
        }

        // POST: Ansprechpartners/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AnsprechpartnerId,Vorname,Nachname,EMail")] Ansprechpartner ansprechpartner)
        {
            if (id != ansprechpartner.AnsprechpartnerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ansprechpartner);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AnsprechpartnerExists(ansprechpartner.AnsprechpartnerId))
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
            return View(ansprechpartner);
        }

        // GET: Ansprechpartners/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ansprechpartner = await _context.Ansprechpartner
                .FirstOrDefaultAsync(m => m.AnsprechpartnerId == id);
            if (ansprechpartner == null)
            {
                return NotFound();
            }

            return View(ansprechpartner);
        }

        // POST: Ansprechpartners/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ansprechpartner = await _context.Ansprechpartner.FindAsync(id);
            if (ansprechpartner != null)
            {
                _context.Ansprechpartner.Remove(ansprechpartner);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AnsprechpartnerExists(int id)
        {
            return _context.Ansprechpartner.Any(e => e.AnsprechpartnerId == id);
        }
    }
}
