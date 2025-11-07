using BookStore.Domain.Core.Dtos;

namespace BookStore.Domain.Core.Contract.Repository
{
    public interface IBookRepository
    {
        List<BookDto> GetAll();
        BookDto? GetById(int id);
        List<BookDto> GetLatest();
        List<BookDto> GetByCategory(int categoryId);
        int Add(BookDto dto);
        bool Update(BookDto dto);
        bool Delete(int id);
    }
}
