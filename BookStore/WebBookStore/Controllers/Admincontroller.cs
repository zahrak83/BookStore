using BookStore.Domain.Core.Contract.Service;
using BookStore.Domain.Core.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class AdminController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IUserService _userService;
        private readonly ICategoryService _categoryService;

        public AdminController(IBookService bookService, IUserService userService, ICategoryService categoryService)
        {
            _bookService = bookService;
            _userService = userService;
            _categoryService = categoryService;
        }

        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "Admin";
        }

        public IActionResult Index()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
           
            ViewBag.Latest = _bookService.GetLatest();
            return View();
        }


        public IActionResult ManageBooks()
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");

            var books = _bookService.GetAll();
            return View(books);
        }

        public IActionResult AddBook()
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            var categories = _categoryService.GetAll();
            ViewBag.Categories = categories;
            return View();
        }

        [HttpPost]
        public IActionResult AddBook(BookDto dto)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            _bookService.Add(dto);
            return RedirectToAction("ManageBooks");
        }

        public IActionResult EditBook(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var book = _bookService.GetById(id);
            ViewBag.Categories = _categoryService.GetAll();
            return View(book);
        }

        [HttpPost]
        public IActionResult EditBook(BookDto dto)
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            _bookService.Update(dto);
            return RedirectToAction("ManageBooks");
        }

        public IActionResult DeleteBook(int id)
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            _bookService.Delete(id);
            return RedirectToAction("ManageBooks");
        }

    
        public IActionResult ManageUsers()
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            var users = _userService.GetAll();
            return View(users);
        }

        public IActionResult AddUser()
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public IActionResult AddUser(UserDto dto)
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            _userService.Add(dto);
            return RedirectToAction("ManageUsers");
        }

        public IActionResult EditUser(int id)
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            var user = _userService.GetById(id);
            return View(user);
        }

        [HttpPost]
        public IActionResult EditUser(UserDto dto)
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            _userService.Update(dto);
            return RedirectToAction("ManageUsers");
        }

        public IActionResult DeleteUser(int id)
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            _userService.Delete(id);
            return RedirectToAction("ManageUsers");
        }

       
        public IActionResult ManageCategories()
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            var cats = _categoryService.GetAll();
            return View(cats);
        }

        public IActionResult AddCategory()
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public IActionResult AddCategory(CategoryDto dto)
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            _categoryService.Add(dto);
            return RedirectToAction("ManageCategories");
        }

        public IActionResult EditCategory(int id)
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            var c = _categoryService.GetById(id);
            return View(c);
        }

        [HttpPost]
        public IActionResult EditCategory(CategoryDto dto)
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            _categoryService.Update(dto);
            return RedirectToAction("ManageCategories");
        }

        public IActionResult DeleteCategory(int id)
        {
            if (!IsAdmin()) 
                return RedirectToAction("Login", "Account");
            _categoryService.Delete(id);
            return RedirectToAction("ManageCategories");
        }
    }
}