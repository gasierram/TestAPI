using Test.Domain.Entities;
using Test.Domain.Repositories;
using Test.Domain.ValueObjects;

namespace TestAPI.Queries
{
    public class UserQueries
    {
        private readonly IUserRepository _userRepository;

        public UserQueries(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> GeUserIdAsync(Guid id)
        {
            return await _userRepository.GetUserByIdAsync(UserId.Create(id));
        }

        public async Task<User[]>GetUsersAsync()
        {
            return await _userRepository.GetUsersAsync();
        }

    }
}
