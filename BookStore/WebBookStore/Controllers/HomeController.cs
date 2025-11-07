using BookStore.Domain.Core.Contract.Service;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;

        public HomeController(IBookService bookService, ICategoryService categoryService)
        {
            _bookService = bookService;
            _categoryService = categoryService;
        }

        public IActionResult Index()
        {
          
            var categories = _categoryService.GetAll();
            var latest = _bookService.GetLatest();
            ViewBag.Categories = categories;
            ViewBag.Latest = latest;
            return View();
        }
    }
}