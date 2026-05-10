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
    public class UnternehmenController : Controller
    {
        private readonly BewerbungContext _context;

        public UnternehmenController(BewerbungContext context)
        {
            _context = context;
        }

        // GET: Unternehmen
        public async Task<IActionResult> Index()
        {
            return View(await _context.Unternehmen.ToListAsync());
        }

        // GET: Unternehmen/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var unternehmen = await _context.Unternehmen
                .FirstOrDefaultAsync(m => m.UnternehmenId == id);
            if (unternehmen == null)
            {
                return NotFound();
            }

            return View(unternehmen);
        }

        // GET: Unternehmen/Create
        public IActionResult Create(Ansprechpartner a)
        {
            ViewBag.Ansprechpartner = a;
            return View();
        }

        // POST: Unternehmen/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AnsprechpartnerId,Vorname,Nachname,EMail")] Ansprechpartner ansprechpartner, [Bind("UnternehmenId,Name,Straße,Hausnummer,PLZ,Ort,Homepage,Anzeige")] Unternehmen unternehmen)
        {
            if (ModelState.IsValid)
            {
                unternehmen.Ansprechpartner = new List<Ansprechpartner>() { ansprechpartner };
                unternehmen.AnsprechpartnerId = new List<int>() { ansprechpartner.AnsprechpartnerId };
                Bewerbung bewerbung = new Bewerbung() { Unternehmen = unternehmen };
                //_context.Add(ansprechpartner);
                _context.Add(bewerbung);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Bewerbungs");
            }
            return View(unternehmen);
        }

        // GET: Unternehmen/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var unternehmen = await _context.Unternehmen.FindAsync(id);
            if (unternehmen == null)
            {
                return NotFound();
            }
            return View(unternehmen);
        }

        // POST: Unternehmen/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UnternehmenId,Name,Straße,Hausnummer,PLZ,Ort,Homepage,Anzeige")] Unternehmen unternehmen)
        {
            if (id != unternehmen.UnternehmenId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(unternehmen);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UnternehmenExists(unternehmen.UnternehmenId))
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
            return View(unternehmen);
        }

        // GET: Unternehmen/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var unternehmen = await _context.Unternehmen
                .FirstOrDefaultAsync(m => m.UnternehmenId == id);
            if (unternehmen == null)
            {
                return NotFound();
            }

            return View(unternehmen);
        }

        // POST: Unternehmen/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var unternehmen = await _context.Unternehmen.FindAsync(id);
            if (unternehmen != null)
            {
                _context.Unternehmen.Remove(unternehmen);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UnternehmenExists(int id)
        {
            return _context.Unternehmen.Any(e => e.UnternehmenId == id);
        }
    }
}
