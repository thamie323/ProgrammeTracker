using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgrammeTracker.Data;
using ProgrammeTracker.Models;
using ProgrammeTracker.ViewModels.NotificationLogs;

namespace ProgrammeTracker.Controllers
{
    [Authorize]
    public class NotificationLogsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NotificationLogsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // /NotificationLogs?deliverableId=10
        public async Task<IActionResult> Index(int? deliverableId)
        {
            var query = _context.NotificationLogs
                .AsNoTracking()
                .Include(n => n.Deliverables)
                .Include(n => n.Staff)
                .AsQueryable();

            if (deliverableId.HasValue && deliverableId.Value > 0)
                query = query.Where(x => x.DeliverablesId == deliverableId.Value);

            var list = await query
                .OrderByDescending(x => x.SentAt)
                .Select(x => new NotificationLogListItemVM
                {
                    Id = x.Id,
                    DeliverableId = x.DeliverablesId,
                    DeliverableTitle = x.Deliverables != null ? x.Deliverables.Title : "",
                    StaffName = x.Staff != null ? x.Staff.Name : null,
                    SentAt = x.SentAt,
                    Status = x.Status,
                    Message = x.Message
                })
                .ToListAsync();

            ViewBag.DeliverableId = deliverableId;
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var vm = await _context.NotificationLogs
                .AsNoTracking()
                .Include(n => n.Deliverables)
                .Include(n => n.Staff)
                .Where(n => n.Id == id)
                .Select(n => new NotificationLogDetailsVM
                {
                    Id = n.Id,
                    DeliverableId = n.DeliverablesId,
                    DeliverableTitle = n.Deliverables!= null ? n.Deliverables.Title : "",
                    StaffName = n.Staff != null ? n.Staff.Name : null,
                    SentAt = n.SentAt,
                    Status = n.Status,
                    Message = n.Message
                })
                .FirstOrDefaultAsync();

            if (vm == null) return NotFound();
            return View(vm);
        }

        // Delete is useful if you want cleanup in dev/testing
        public async Task<IActionResult> Delete(int id)
        {
            var vm = await _context.NotificationLogs
                .AsNoTracking()
                .Include(n => n.Deliverables)
                .Include(n => n.Staff)
                .Where(n => n.Id == id)
                .Select(n => new NotificationLogDetailsVM
                {
                    Id = n.Id,
                    DeliverableId = n.DeliverablesId,
                    DeliverableTitle = n.Deliverables != null ? n.Deliverables.Title : "",
                    StaffName = n.Staff != null ? n.Staff.Name : null,
                    SentAt = n.SentAt,
                    Status = n.Status,
                    Message = n.Message
                })
                .FirstOrDefaultAsync();

            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _context.NotificationLogs.FindAsync(id);
            if (entity == null) return RedirectToAction(nameof(Index));

            _context.NotificationLogs.Remove(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Notification log deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}