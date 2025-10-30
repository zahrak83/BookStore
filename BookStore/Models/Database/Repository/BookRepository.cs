using BookStore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models.Database.Repository
{
    public class BookRepository
    {

        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Book> GetLatestBooks()
        {
            return _context.Books
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToList();
        }
        public void Add(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }
        public List<Book> GetAll()
        {
            return _context.Books
                .Include(b => b.Category)
                .ToList();
        }

    }
}
