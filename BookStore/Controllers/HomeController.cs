using BookStore.Models.Service;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly CategoryService _categoryService;
        private readonly BookService _bookService;

        public HomeController(CategoryService categoryService, BookService bookService)
        {
            _categoryService = categoryService;
            _bookService = bookService;
        }

        public IActionResult Index()
        {
            var categories = _categoryService.GetAllCategories();
            var latestBooks = _bookService.GetLatestBooks();

            var model = new HomeViewModel
            {
                Categories = categories,
                LatestBooks = latestBooks
            };

            return View(model);
        }
    }
}
