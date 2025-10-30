using BookStore.Models.Dtos;

namespace BookStore.Models.Interface
{
    public interface IBookService
    {
        List<BookDto> GetLatestBooks();
        void AddBook(CreateBookDto dto);
        List<BookDto> ShowAllBook();
    }
}
