using BookStore.Domain.Core.Contract.Repository;
using BookStore.Domain.Core.Contract.Service;
using BookStore.Domain.Core.Dtos;

namespace Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public List<UserDto> GetAll()
        {
            return _repo.GetAll();
        }

        public UserDto? GetById(int id)
        {
            return _repo.GetById(id);
        }

        public UserDto Add(UserDto dto)
        {
            _repo.Add(dto);
            return dto;
        }

        public UserDto? Update(UserDto dto)
        {
            _repo.Update(dto);
            return dto;
        }

        public bool Delete(int id)
        {
            _repo.Delete(id);
            return true;
        }

        public UservalidDto? ValidateUser(LoginDto dto)
        {
            return _repo.ValidateUser(dto.Username!, dto.Password!);
        }
    }
}
