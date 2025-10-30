using BookStore.Models.Database.Repository;
using BookStore.Models.Dtos;
using BookStore.Models.Interface;

namespace BookStore.Models.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly CategoryRepository _categoryRepo;

        public CategoryService(CategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public List<CategoryDto> GetAllCategories()
        {
            var categories = _categoryRepo.GetAll();
            var result = new List<CategoryDto>();

            foreach (var c in categories)
            {
                result.Add(new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ImageUrl = c.ImageUrl
                });
            }

            return result;
        }
    }
}
