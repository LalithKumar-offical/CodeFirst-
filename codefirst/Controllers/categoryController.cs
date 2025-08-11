using codefirst.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace codefirst.Controllers
{
    public class categoryController : Controller
    {
        private readonly bookingcontext _context;
        public categoryController(bookingcontext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            IEnumerable<category> lstcategories = _context.categories.ToList();
            return View(lstcategories);
        }
        public IActionResult Details(int id)
        {
            category categoryDetails = _context.categories.FirstOrDefault(c=>c.categoryId == id);
            return View(categoryDetails);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(category cat)
        {
            _context.categories.Add(cat);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            category categoryDetails = _context.categories.FirstOrDefault(c => c.categoryId == id);
            return View(categoryDetails);
        }
        [HttpPost]
        public IActionResult Edit(int id, category category)
        {
            category categoryexisting = _context.categories.FirstOrDefault(c => c.categoryId == id);
            categoryexisting.categoryName = category.categoryName;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            category categoryDetails = _context.categories.FirstOrDefault(c => c.categoryId == id);
            return View(categoryDetails);

        }
        [HttpPost]
        public IActionResult Delete(int id,category category)
        {
            category categoryDetails = _context.categories.FirstOrDefault(c => c.categoryId == id);
            _context.categories.Remove(categoryDetails);
            _context.SaveChanges();
            return View("Index");
        }
    }
}
