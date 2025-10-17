using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Domain.Entities;
using Test.Domain.Repositories;
using Test.Domain.ValueObjects;

namespace Test.Infrastructure
{
    public class UserRepository : IUserRepository
    {
        private readonly DataBaseContext _context;
        public UserRepository(DataBaseContext context)
        {
            _context = context;
        }

        public async Task AddUserAsync(User user)
        {
            await _context.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User> GetUserByIdAsync(UserId userId)
        {
            return await _context.Users.FindAsync((Guid)userId);
        }

        public async Task<User[]> GetUsersAsync()
        {
            return await _context.Users.ToArrayAsync();
        }

    }
}
