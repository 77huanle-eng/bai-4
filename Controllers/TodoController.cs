using Microsoft.AspNetCore.Mvc;
using TodoListApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace TodoListApp.Controllers
{
    public class TodoController : Controller
    {
        private static List<TodoItem> _todoItems = new List<TodoItem>
        {
            new TodoItem { Id = 1, Name = "Đi chợ", IsCompleted = true },
            new TodoItem { Id = 2, Name = "Chơi thể thao", IsCompleted = false },
            new TodoItem { Id = 3, Name = "Chơi game", IsCompleted = false },
            new TodoItem { Id = 4, Name = "Học bài", IsCompleted = true }
        };

        // GET: Todo
        public IActionResult Index()
        {
            return View(_todoItems);
        }

        // GET: Todo/Details/5
        public IActionResult Details(int id)
        {
            var item = _todoItems.FirstOrDefault(t => t.Id == id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        // GET: Todo/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Todo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TodoItem item)
        {
            if (ModelState.IsValid)
            {
                item.Id = _todoItems.Count > 0 ? _todoItems.Max(t => t.Id) + 1 : 1;
                _todoItems.Add(item);
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        // GET: Todo/Edit/5
        public IActionResult Edit(int id)
        {
            var item = _todoItems.FirstOrDefault(t => t.Id == id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        // POST: Todo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TodoItem item)
        {
            if (id != item.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingItem = _todoItems.FirstOrDefault(t => t.Id == id);
                if (existingItem != null)
                {
                    existingItem.Name = item.Name;
                    existingItem.IsCompleted = item.IsCompleted;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        // GET: Todo/Delete/5
        public IActionResult Delete(int id)
        {
            var item = _todoItems.FirstOrDefault(t => t.Id == id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        // POST: Todo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _todoItems.FirstOrDefault(t => t.Id == id);
            if (item != null)
            {
                _todoItems.Remove(item);
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Todo/ToggleComplete/5
        [HttpPost]
        public IActionResult ToggleComplete(int id)
        {
            var item = _todoItems.FirstOrDefault(t => t.Id == id);
            if (item != null)
            {
                item.IsCompleted = !item.IsCompleted;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
