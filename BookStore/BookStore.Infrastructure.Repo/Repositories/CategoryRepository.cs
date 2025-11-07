using BookStore.Domain.Core.Contract.Repository;
using BookStore.Domain.Core.Dtos;
using BookStore.Domain.Core.Entities;
using BookStore.Infrastructure.Database.Data;

namespace Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<CategoryDto> GetAll()
        {
            return _context.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image
                }).ToList();
        }

        public CategoryDto? GetById(int id)
        {
            var c = _context.Categories.FirstOrDefault(x => x.Id == id);
            if (c == null) 
                return null;

            return new CategoryDto 
            { 
                Id = c.Id,
                Name = c.Name
            };
        }

        public int Add(CategoryDto dto)
        {
            var entity = new Category
            {
                Name = dto.Name,
                Image = dto.Image
            };

            _context.Categories.Add(entity);
            _context.SaveChanges();
            return entity.Id;
        }

        public bool Update(CategoryDto dto)
        {
            var entity = _context.Categories.FirstOrDefault(x => x.Id == dto.Id);
            if (entity == null)
                return false;

            entity.Name = dto.Name;
            entity.Image = dto.Image;
            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var entity = _context.Categories.FirstOrDefault(x => x.Id == id);
            if (entity == null) 
                return false;

            _context.Categories.Remove(entity);
            _context.SaveChanges();
            return true;
        }
    }
}
