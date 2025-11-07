using BookStore.Domain.Core.Contract.Repository;
using BookStore.Domain.Core.Dtos;
using BookStore.Domain.Core.Entities;
using BookStore.Infrastructure.Database.Data;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<UserDto> GetAll()
        {
            return _context.Users
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Role = u.Role
                }).ToList();
        }

        public UserDto? GetById(int id)
        {
            var u = _context.Users.FirstOrDefault(x => x.Id == id);
            if (u == null)
                return null;

            return new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Role = u.Role
            };
        }

        public UserDto? GetByUsername(string username)
        {
            var u = _context.Users.FirstOrDefault(x => x.Username == username);
            if (u == null) 
                return null;

            return new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Role = u.Role
            };
        }

        public int Add(UserDto dto)
        {
            var entity = new User
            {
                FullName = dto.FullName,
                Username = dto.Username,
                Password = dto.Password,
                Role = dto.Role,
                CreatedDate = dto.CreatedDate
            };

            _context.Users.Add(entity);
            _context.SaveChanges();
            return entity.Id;
        }

        public bool Update(UserDto dto)
        {
            var entity = _context.Users.FirstOrDefault(x => x.Id == dto.Id);
            if (entity == null)
                return false;

            entity.FullName = dto.FullName;
            entity.Username = dto.Username;
            entity.Password = dto.Password;
            entity.Role = dto.Role;
            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var entity = _context.Users.FirstOrDefault(x => x.Id == id);
            if (entity == null) 
                return false;

            _context.Users.Remove(entity);
            _context.SaveChanges();
            return true;
        }

        public UservalidDto? ValidateUser(string username, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user == null)
                return null;

            return new UservalidDto
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role.ToString()
            };
        }
    }

}
