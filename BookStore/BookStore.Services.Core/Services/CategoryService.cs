using BookStore.Domain.Core.Contract.Repository;
using BookStore.Domain.Core.Contract.Service;
using BookStore.Domain.Core.Dtos;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public List<CategoryDto> GetAll()
        {
            return _repo.GetAll();
        }

        public CategoryDto? GetById(int id)
        {
            return _repo.GetById(id);
        }

        public CategoryDto Add(CategoryDto dto)
        {
            _repo.Add(dto);
            return dto;
        }

        public CategoryDto? Update(CategoryDto dto)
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
