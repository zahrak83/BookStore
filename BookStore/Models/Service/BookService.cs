using BookStore.Models.Database.Repository;
using BookStore.Models.Dtos;
using BookStore.Models.Entities;
using BookStore.Models.Interface;

namespace BookStore.Models.Service 
{
    public class BookService : IBookService
    {
        private readonly BookRepository _bookRepo;
        private readonly IWebHostEnvironment _env;

        public BookService(BookRepository bookRepo, IWebHostEnvironment env)
        {
            _bookRepo = bookRepo;
            _env = env;
        }
        public List<BookDto> GetLatestBooks()
        {
            var books = _bookRepo.GetLatestBooks();
            var result = new List<BookDto>();

            foreach (var b in books)
            {
                result.Add(new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Price = b.Price,
                    ImageUrl = b.ImageUrl,
                    PublishDate = b.PublishDate,
                    Category = b.Category
                });
            }

            return result;
        }
        public void AddBook(CreateBookDto dto)
        {
            string imagePath = "";

            if (dto.ImageUrl != null)
            {
                string uploadFolder = Path.Combine(_env.WebRootPath, "images/Books");
                Directory.CreateDirectory(uploadFolder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.ImageUrl.FileName);
                string fullPath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    dto.ImageUrl.CopyTo(stream);
                }

                imagePath = "/images/Books/" + fileName;
            }
            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                Summary = dto.Summary,
                Price = dto.Price,
                PublishDate = dto.PublishDate,
                CategoryId = dto.CategoryId,
                ImageUrl = imagePath,
                CreatedAt = DateTime.Now
            };

            _bookRepo.Add(book);
        }
        public List<BookDto> ShowAllBook()
        {
            var books = _bookRepo.GetAll();
            var result = new List<BookDto>();

            foreach (var b in books)
            {
                result.Add(new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Price = b.Price,
                    ImageUrl = b.ImageUrl,
                    PublishDate = b.PublishDate,
                    Category = b.Category
                });
            }

            return result;
        }
    }
}

