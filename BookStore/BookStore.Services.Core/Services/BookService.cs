using BookStore.Domain.Core.Contract.Repository;
using BookStore.Domain.Core.Contract.Service;
using BookStore.Domain.Core.Dtos;

namespace Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;

        public BookService(IBookRepository repo)
        {
            _repo = repo;
        }

        public List<BookDto> GetAll()
        {
            return _repo.GetAll();
        }

        public BookDto? GetById(int id)
        {
            return _repo.GetById(id);
        }

        public List<BookDto> GetLatest()
        {
            return _repo.GetLatest();
        }

        public List<BookDto> GetByCategory(int categoryId)
        {
            return _repo.GetByCategory(categoryId);
        }

        public BookDto Add(BookDto dto)
        {
            _repo.Add(dto);
            return dto;
        }

        public BookDto? Update(BookDto dto)
        {
            _repo.Update(dto);
            return dto;
        }

        public bool Delete(int id)
        {
            _repo.Delete(id);
            return true;
        }
    }
}
