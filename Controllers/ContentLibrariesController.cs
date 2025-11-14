using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Milestone3WebApp.Models;

namespace Milestone3WebApp.Controllers
{
    public class ContentLibrariesController : Controller
    {
        private readonly Milestone2DbContext _context;

        public ContentLibrariesController(Milestone2DbContext context)
        {
            _context = context;
        }

        // GET: ContentLibraries
        public async Task<IActionResult> Index()
        {
            var milestone2DbContext = _context.ContentLibraries.Include(c => c.Module);
            return View(await milestone2DbContext.ToListAsync());
        }

        // GET: ContentLibraries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentLibrary = await _context.ContentLibraries
                .Include(c => c.Module)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (contentLibrary == null)
            {
                return NotFound();
            }

            return View(contentLibrary);
        }

        // GET: ContentLibraries/Create
        public IActionResult Create()
        {
            ViewData["ModuleId"] = new SelectList(_context.Modules, "ModuleId", "ModuleId");
            return View();
        }

        // POST: ContentLibraries/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ModuleId,CourseId,Title,Description,Metadata,Type,ContentUrl")] ContentLibrary contentLibrary)
        {
            if (ModelState.IsValid)
            {
                _context.Add(contentLibrary);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ModuleId"] = new SelectList(_context.Modules, "ModuleId", "ModuleId", contentLibrary.ModuleId);
            return View(contentLibrary);
        }

        // GET: ContentLibraries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentLibrary = await _context.ContentLibraries.FindAsync(id);
            if (contentLibrary == null)
            {
                return NotFound();
            }
            ViewData["ModuleId"] = new SelectList(_context.Modules, "ModuleId", "ModuleId", contentLibrary.ModuleId);
            return View(contentLibrary);
        }

        // POST: ContentLibraries/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ModuleId,CourseId,Title,Description,Metadata,Type,ContentUrl")] ContentLibrary contentLibrary)
        {
            if (id != contentLibrary.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contentLibrary);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContentLibraryExists(contentLibrary.Id))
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
            ViewData["ModuleId"] = new SelectList(_context.Modules, "ModuleId", "ModuleId", contentLibrary.ModuleId);
            return View(contentLibrary);
        }

        // GET: ContentLibraries/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contentLibrary = await _context.ContentLibraries
                .Include(c => c.Module)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (contentLibrary == null)
            {
                return NotFound();
            }

            return View(contentLibrary);
        }

        // POST: ContentLibraries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contentLibrary = await _context.ContentLibraries.FindAsync(id);
            if (contentLibrary != null)
            {
                _context.ContentLibraries.Remove(contentLibrary);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContentLibraryExists(int id)
        {
            return _context.ContentLibraries.Any(e => e.Id == id);
        }
    }
}
