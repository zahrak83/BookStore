using BookStore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models.Interface
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        void Add(Category category);
    }
}
