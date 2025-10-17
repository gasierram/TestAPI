using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Domain.Entities;
using Test.Domain.ValueObjects;

namespace Test.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetUserByIdAsync(UserId userId);
        Task AddUserAsync(User user);

        Task<User[]> GetUsersAsync();

    }
}
