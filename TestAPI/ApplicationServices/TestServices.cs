using Test.Domain.Entities;
using Test.Domain.Repositories;
using Test.Domain.ValueObjects;
using TestAPI.Command;
using TestAPI.Queries;

namespace TestAPI.ApplicationServices
{
    public class TestServices
    {
        private readonly IUserRepository _userRepository;
        private readonly UserQueries _userQueries;

        public TestServices(IUserRepository userRepository, UserQueries userQueries)
        {
            _userRepository = userRepository;
            _userQueries = userQueries;
        }

        public async Task HandleCommand(CreateUserCommand createUser)
        {
            var user = new User(UserId.Create(createUser.Id));
            user.SetEmail(createUser.Email);
            user.SetName(UserName.Create(createUser.Name));
            user.SetPhoneNumber(createUser.PhoneNumber);
            user.SetAddress(createUser.Address);
            user.SetIdentificationNumber(createUser.IdentificationNumber);
            user.SetDocumentType(DocumentType.Create(createUser.DocumentType));


            await _userRepository.AddUserAsync(user);
        }

        public async Task<User> GetUser(Guid id)
        {
            return await _userQueries.GeUserIdAsync(id);   
        }

        public async Task<User[]> GetUsersAsync()
        {
            return await _userQueries.GetUsersAsync();
        }
    }
}
