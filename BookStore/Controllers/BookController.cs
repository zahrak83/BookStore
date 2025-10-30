using BookStore.Models.Dtos;
using BookStore.Models.Service;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class BookController : Controller
    {
        private readonly BookService _bookService;
        private readonly CategoryService _categoryService;

        public BookController(BookService bookService, CategoryService categoryService)
        {
            _bookService = bookService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            var categories = _categoryService.GetAllCategories();
            ViewBag.Categories = categories;
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateBookDto dto)
        {
            try
            {
                if (dto == null)
                {
                    throw new ArgumentNullException(nameof(dto), "داده‌های کتاب خالی هستند.");
                }

                if (string.IsNullOrWhiteSpace(dto.Title))
                {
                    throw new ArgumentException("عنوان کتاب نمی‌تواند خالی باشد.");
                }

                if (string.IsNullOrWhiteSpace(dto.Author))
                {
                    throw new ArgumentException("نام نویسنده نمی‌تواند خالی باشد.");
                }

                if (dto.ImageUrl == null)
                {
                    throw new ArgumentException("لطفاً تصویر کتاب را انتخاب کنید.");
                }

                _bookService.AddBook(dto);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;

                ViewBag.Categories = _categoryService.GetAllCategories();

                return View(dto);
            }
        }
        [HttpGet]
        public IActionResult ShowListBook()
        {
            var books = _bookService.ShowAllBook();
            return View(books); 
        }

    }
}
