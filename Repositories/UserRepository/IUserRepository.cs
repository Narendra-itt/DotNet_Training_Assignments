using Asset_Management_System_WebAPI.Models;

namespace Asset_Management_System_WebAPI.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);

        Task<List<User>> GetAllAsync();

        Task<User?> GetByEmailAsync(string email);
        Task AddAsync(User user);
    }
}