using Asset_Management_System_WebAPI.Data;
using Asset_Management_System_WebAPI.Models;
using Asset_Management_System_WebAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Asset_Management_System_WebAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AssetDbContext _context;

        public UserRepository(AssetDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}