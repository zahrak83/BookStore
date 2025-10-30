using BookStore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models.Interface
{
    public interface IBookRepository
    {
        List<Book> GetLatestBooks();
        void Add(Book book);
        List<Book> GetAll();
    }
}
