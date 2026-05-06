using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Models;
namespace TaskFlow.Controllers
{
    public class TasksController : Controller
    {
        private readonly AppDbContext _db;
        public TasksController(AppDbContext db) => _db = db;
        public async Task<IActionResult> Index(string filter = "all")
        {
            var query = _db.Tasks.AsQueryable();
            var today = DateTime.Today;
            query = filter switch
            {
                "today" => query.Where(t => !t.IsCompleted && t.Deadline.HasValue
                                   && t.Deadline.Value.Date == today),
                "overdue" => query.Where(t => !t.IsCompleted && t.Deadline.HasValue
                                   && t.Deadline.Value.Date < today),
                "completed" => query.Where(t => t.IsCompleted),
                _ => query.Where(t => !t.IsCompleted)
            };
            var tasks = await query
                .OrderBy(t => t.SortOrder)
                .ThenBy(t => t.Priority)
                .ToListAsync();
            ViewBag.Filter = filter;
            return View("~/Views/Tasks/Index.cshtml", tasks);
        }
        [HttpPost]
        public async Task<IActionResult> Create(TaskItem task)
        {
            if (!ModelState.IsValid) return RedirectToAction("Index");
            task.SortOrder = await _db.Tasks.CountAsync();
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Toggle(int id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            task.IsCompleted = !task.IsCompleted;
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task != null) { _db.Tasks.Remove(task); await _db.SaveChangesAsync(); }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Reorder([FromBody] List<int> orderedIds)
        {
            for (int i = 0; i < orderedIds.Count; i++)
            {
                var task = await _db.Tasks.FindAsync(orderedIds[i]);
                if (task != null) task.SortOrder = i;
            }
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}