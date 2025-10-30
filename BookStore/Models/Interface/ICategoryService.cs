using BookStore.Models.Dtos;

namespace BookStore.Models.Interface
{
    public interface ICategoryService
    {
        List<CategoryDto> GetAllCategories();
    }
}
