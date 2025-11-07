using BookStore.Domain.Core.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Domain.Core.Contract.Repository
{
    public interface IUserRepository
    {
        List<UserDto> GetAll();
        UserDto? GetById(int id);
        UserDto? GetByUsername(string username);
        int Add(UserDto dto);
        bool Update(UserDto dto);
        bool Delete(int id);
        UservalidDto ValidateUser(string username, string password);
    }
}
