using BookStore.Domain.Core.Dtos;

namespace BookStore.Domain.Core.Contract.Service
{
    public interface IBookService
    {
        List<BookDto> GetAll();
        BookDto? GetById(int id);
        List<BookDto> GetLatest();
        List<BookDto> GetByCategory(int categoryId);
        BookDto Add(BookDto dto);
        BookDto? Update(BookDto dto);
        bool Delete(int id);
    }
}
