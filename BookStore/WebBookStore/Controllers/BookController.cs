using BookStore.Domain.Core.Contract.Service;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;

        public BookController(IBookService bookService, ICategoryService categoryService)
        {
            _bookService = bookService;
            _categoryService = categoryService;
        }

        public IActionResult List()
        {
            var books = _bookService.GetAll();
            return View(books);
        }

        public IActionResult ByCategory(int id)
        {
            var books = _bookService.GetByCategory(id);
            ViewBag.Category = _categoryService.GetById(id);
            return View("List", books);
        }

        public IActionResult Details(int id)
        {
            var book = _bookService.GetById(id);
            if (book == null) return NotFound();
            return View(book);
        }
    }
}