using BookStore.Domain.Core.Dtos;

namespace BookStore.Domain.Core.Contract.Service
{
    public interface IUserService
    {
        List<UserDto> GetAll();
        UserDto? GetById(int id);
        UserDto Add(UserDto dto);
        UserDto? Update(UserDto dto);
        bool Delete(int id);
        UservalidDto ValidateUser(LoginDto dto);
    }
}
