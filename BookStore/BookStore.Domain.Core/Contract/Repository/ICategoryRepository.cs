using BookStore.Domain.Core.Dtos;

namespace BookStore.Domain.Core.Contract.Repository
{
    public interface ICategoryRepository
    {
        List<CategoryDto> GetAll();
        CategoryDto? GetById(int id);
        int Add(CategoryDto dto);
        bool Update(CategoryDto dto);
        bool Delete(int id);
    }
}
