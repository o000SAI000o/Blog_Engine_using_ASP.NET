using Microsoft.AspNetCore.Mvc;
using ASP_Task_Manager.Data;
using ASP_Task_Manager.Models;
using System.Linq;
using System.Collections.Generic;

namespace ASP_Task_Manager.Controllers
{
    public class TaskController : Controller
    {
        private readonly AppDbContext _context;

        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        // Helper: Get Logged-in UserId
        private int? GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        // =========================
        // READ: Show all tasks
        // =========================
        public IActionResult Index()
        {
            int? userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var tasks = _context.Tasks
                                .Where(t => t.UserId == userId)
                                .OrderBy(t => t.OrderIndex)
                                .ToList();

            return View(tasks);
        }

        // =========================
        // GET: Create Task Form
        // =========================
        public IActionResult Create()
        {
            if (GetUserId() == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // =========================
        // POST: Create Task
        // =========================
        [HttpPost]
        public IActionResult Create(TaskItem task)
        {
            int? userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            task.UserId = userId.Value;

            // Set OrderIndex (last + 1)
            var lastOrder = _context.Tasks
                                    .Where(t => t.UserId == userId)
                                    .Max(t => (int?)t.OrderIndex) ?? 0;

            task.OrderIndex = lastOrder + 1;

            _context.Tasks.Add(task);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =========================
        // GET: Edit Task
        // =========================
        public IActionResult Edit(int id)
        {
            if (GetUserId() == null)
                return RedirectToAction("Login", "Account");

            var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
            return View(task);
        }

        // =========================
        // POST: Update Task (FK safe)
        // =========================
        [HttpPost]
        public IActionResult Edit(TaskItem task)
        {
            int? userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var existingTask = _context.Tasks
                                       .FirstOrDefault(t => t.Id == task.Id && t.UserId == userId);

            if (existingTask == null)
                return NotFound();

            // Update editable fields
            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.isCompleted = task.isCompleted;
            existingTask.Priority = task.Priority;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =========================
        // DELETE: Remove Task
        // =========================
        public IActionResult Delete(int id)
        {
            int? userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var task = _context.Tasks
                               .FirstOrDefault(t => t.Id == id && t.UserId == userId);

            if (task == null)
                return NotFound();

            _context.Tasks.Remove(task);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =========================
        // FILTER: Pending Tasks
        // =========================
        public IActionResult Pending()
        {
            int? userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var tasks = _context.Tasks
                                .Where(t => t.UserId == userId && !t.isCompleted)
                                .OrderBy(t => t.OrderIndex)
                                .ToList();

            return View("Index", tasks);
        }

        // =========================
        // FILTER: Completed Tasks
        // =========================
        public IActionResult Completed()
        {
            int? userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var tasks = _context.Tasks
                                .Where(t => t.UserId == userId && t.isCompleted)
                                .OrderBy(t => t.OrderIndex)
                                .ToList();

            return View("Index", tasks);
        }

        // =========================
        // DRAG & DROP: Update Order
        // =========================
        [HttpPost]
        public IActionResult UpdateOrder([FromBody] List<TaskOrderDto> orders)
        {
            int? userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            foreach (var item in orders)
            {
                var task = _context.Tasks
                                   .FirstOrDefault(t => t.Id == item.Id && t.UserId == userId);

                if (task != null)
                    task.OrderIndex = item.OrderIndex;
            }

            _context.SaveChanges();
            return Ok();
        }
    }

    // DTO for drag-drop ordering
    public class TaskOrderDto
    {
        public int Id { get; set; }
        public int OrderIndex { get; set; }
    }
}
