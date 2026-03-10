using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgrammeTracker.Data;
using ProgrammeTracker.Models;
using ProgrammeTracker.ViewModels.Lookups;

namespace ProgrammeTracker.Controllers
{
    public class ProgrammesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProgrammesController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var list = await _context.Programmes
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new ProgrammeVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Period = x.Period ?? ""
                })
                .ToListAsync();

            return View(list);
        }

        public IActionResult Create() => View(new ProgrammeVM());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProgrammeVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            _context.Programmes.Add(new Programme
            {
                Name = vm.Name.Trim(),
                Period = vm.Period.Trim()
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Programme added.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var vm = await _context.Programmes
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new ProgrammeVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Period = x.Period ?? ""
                })
                .FirstOrDefaultAsync();

            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProgrammeVM vm)
        {
            if (id != vm.Id) return NotFound();
            if (!ModelState.IsValid) return View(vm);

            var entity = await _context.Programmes.FindAsync(id);
            if (entity == null) return NotFound();

            entity.Name = vm.Name.Trim();
            entity.Period = vm.Period.Trim();

            await _context.SaveChangesAsync();
            TempData["Success"] = "Programme updated.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var vm = await _context.Programmes
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new ProgrammeVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Period = x.Period ?? ""
                })
                .FirstOrDefaultAsync();

            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _context.Programmes.FindAsync(id);
            if (entity == null) return NotFound();

            _context.Programmes.Remove(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Programme deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}