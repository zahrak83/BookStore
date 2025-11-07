using BookStore.Domain.Core.Contract.Repository;
using BookStore.Domain.Core.Dtos;
using BookStore.Domain.Core.Entities;
using BookStore.Infrastructure.Database.Data;

namespace Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<BookDto> GetAll()
        {
            return _context.Books
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Summary = b.Summary,
                    Author = b.Author,
                    PublishDate = b.PublishDate,
                    Price = b.Price,
                    CreatedAt = b.CreatedAt,
                    CategoryId = b.CategoryId,
                    Image = b.Image
                }).ToList();
        }

        public BookDto? GetById(int id)
        {
            var b = _context.Books.FirstOrDefault(x => x.Id == id);
            if (b == null) 
                return null;

            return new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Summary = b.Summary,
                PublishDate = b.PublishDate,
                Author = b.Author,
                Price = b.Price,
                CreatedAt = b.CreatedAt,
                CategoryId = b.CategoryId,
                Image = b.Image
            };
        }

        public List<BookDto> GetLatest()
        {
            return _context.Books
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Price = b.Price,
                    Image = b.Image
                }).ToList();
        }

        public List<BookDto> GetByCategory(int categoryId)
        {
            return _context.Books
                .Where(x => x.CategoryId == categoryId)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Price = b.Price,
                    Image = b.Image
                }).ToList();
        }

        public int Add(BookDto dto)
        {
            var book = new Book
            {
                Title = dto.Title,
                Summary = dto.Summary,
                PublishDate = dto.PublishDate,
                Author = dto.Author,
                Price = dto.Price,
                CreatedAt = dto.CreatedAt,
                CategoryId = dto.CategoryId,
                Image = dto.Image
            };

            _context.Books.Add(book);
            _context.SaveChanges();
            return book.Id;
        }

        public bool Update(BookDto dto)
        {
            var entity = _context.Books.FirstOrDefault(x => x.Id == dto.Id);

            if (entity == null)
                return false;

            entity.Title = dto.Title;
            entity.Summary = dto.Summary;
            entity.PublishDate = dto.PublishDate;
            entity.Author = dto.Author;
            entity.Price = dto.Price;
            entity.CategoryId = dto.CategoryId;
            entity.Image = dto.Image;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var entity = _context.Books.FirstOrDefault(x => x.Id == id);

            if (entity == null)
                return false;

            _context.Books.Remove(entity);
            _context.SaveChanges();
            return true;
        }
    }
}
