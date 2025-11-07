using BookStore.Domain.Core.Dtos;

namespace BookStore.Domain.Core.Contract.Service
{
    public interface ICategoryService
    {
        List<CategoryDto> GetAll();
        CategoryDto? GetById(int id);
        CategoryDto Add(CategoryDto dto);
        CategoryDto? Update(CategoryDto dto);
        bool Delete(int id);
    }
}
